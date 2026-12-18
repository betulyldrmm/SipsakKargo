using UnityEngine;
namespace SipsakKargo.V34
{
    // GDD'ye göre teslimat döngüsü:
    // depoda görev panosu -> paket yüklenir -> süre/hasar başlar -> hedefte durup E ile teslim -> ödül.
    // Süre biterse yalnızca o görev başarısız olur. Görevler tamamlandıkça yeni mahalleler otomatik açılır.
    public class DeliveryManager : MonoBehaviour
    {
        public static DeliveryManager Instance;
        public Transform depot;
        public Transform[] destinations;
        public Transform[] gatePoints;
        public GameObject[] gateBarriers;
        public PlayerCarController player;
        public Sprite packageSprite;
        public Material worldMaterial;
        GameObject loadedPackage;
        int blockedFrame=-1;
        public bool carryingPackage;
        public int missionIndex;
        public int unlockedStage {get;private set;}
        public float timeLeft,packageHealth=100;
        public int totalMissions=>CityLayout.Stops.Length;
        public int TargetIndex=>Mathf.Clamp(missionIndex,0,totalMissions-1);
        public int Stage=>CityLayout.Stage(TargetIndex);
        public string Region=>CityLayout.Regions[Stage];
        public string Address=>CityLayout.Addresses[TargetIndex];
        public float TimeLimit=>Stage==0?90:Stage==1?100:115;
        public int BaseReward=>80+Stage*35;
        public int MaxPoints=>CalculatePoints(TimeLimit,100,0,BaseReward);
        public int MaxCash=>CalculateCash(MaxPoints);
        public int CurrentPoints=>carryingPackage?CalculatePoints(timeLeft,packageHealth,Collisions,BaseReward):0;
        public int CurrentCash=>carryingPackage?CalculateCash(CurrentPoints):0;
        public int CurrentLostCash=>carryingPackage?Mathf.Max(0,MaxCash-CurrentCash):0;
        // Ödül: kalan süre + kalan paket sağlığı + bölge bonusu - çarpışma cezası.
        public static int CalculatePoints(float seconds,float health,int collisions,int bonus)
          =>Mathf.Max(10,Mathf.RoundToInt(Mathf.Max(0,seconds)*2+Mathf.Clamp(health,0,100)*3+bonus-Mathf.Max(0,collisions)*8));
        public static int CalculateCash(int points)=>Mathf.Max(10,points/5);
        public Transform CurrentDestination=>destinations[TargetIndex];
        public Transform ActiveTarget=>carryingPackage?CurrentDestination:depot;
        public bool NearDepot=>player&&depot&&Vector2.Distance(player.transform.position,depot.position)<=1.9f;
        public bool NearTarget=>player&&ActiveTarget&&Vector2.Distance(player.transform.position,ActiveTarget.position)<=1.9f;
        public float Distance=>Vector2.Distance(depot.position,CurrentDestination.position);
        public float TargetDistance=>Vector2.Distance(player.transform.position,ActiveTarget.position);
        public bool JustUnlocked {get;private set;}
        public string LastAddress,LastRegion;
        public float LastTime,LastHealth;
        public int LastPoints,LastCash,LastCollisions,Collisions;
        float acceptedLimit;
        void Awake(){Instance=this;}
        void OnDestroy(){if(Instance==this)Instance=null;}
        void Start(){ResetRun();}
        public void ResetRun(){
            RemovePackage();blockedFrame=-1;missionIndex=0;unlockedStage=0;JustUnlocked=false;
            carryingPackage=false;packageHealth=100;timeLeft=TimeLimit;Collisions=0;
            LastAddress=LastRegion="";LastTime=LastHealth=0;LastCash=LastPoints=LastCollisions=0;
            RefreshMarkers();
        }
        public void BlockInteractionThisFrame(){blockedFrame=Time.frameCount;}
        void Update(){
            if(!GameManager.Instance||GameManager.Instance.State!=GameManager.GameState.Playing)return;
            if(carryingPackage){
                timeLeft=Mathf.Max(0,timeLeft-Time.deltaTime);
                if(timeLeft<=0){FailMission();return;}
            }
            if(Time.frameCount!=blockedFrame&&KargoInput.Interact)TryInteract();
        }
        void FailMission(){
            // GDD: sürenin bitmesi görev başarısızlığına yol açar. Paket depoya iade edilir, görev tekrar alınabilir.
            var gm=GameManager.Instance;
            LastAddress=Address;LastRegion=Region;LastHealth=packageHealth;LastCollisions=Collisions;LastTime=acceptedLimit;
            carryingPackage=false;RemovePackage();RefreshMarkers();
            gm.statusMessage="Süre doldu! Görevi yeniden almak için depoya dön.";
            gm.MissionFailed();
        }
        void TryInteract(){
            var gm=GameManager.Instance;
            if(!carryingPackage){
                if(!NearDepot){gm.statusMessage="Görev almak için mavi kargo merkezine git.";return;}
                if(player.CurrentSpeed>1.2f){gm.statusMessage="Önce Space ile aracı durdur.";return;}
                gm.ShowMissionOffer();return;
            }
            if(!NearTarget){gm.statusMessage="Sarı teslimat noktasına yaklaş.";return;}
            if(player.CurrentSpeed>1.2f){gm.statusMessage="Önce Space ile aracı durdur.";return;}
            LastAddress=Address;LastRegion=Region;LastTime=acceptedLimit-timeLeft;LastHealth=packageHealth;
            LastCollisions=Collisions;LastPoints=CurrentPoints;LastCash=CurrentCash;
            gm.AddReward(LastPoints,LastCash);
            carryingPackage=false;RemovePackage();missionIndex++;
            if(AudioManager.Instance)AudioManager.Instance.PlayDelivery();
            // GDD: görevler tamamlandıkça daha uzak mahallelerde yeni görevler açılır.
            int stageNow=CityLayout.Stage(Mathf.Min(missionIndex,totalMissions-1));
            JustUnlocked=missionIndex<totalMissions&&stageNow>unlockedStage;
            if(JustUnlocked)unlockedStage=stageNow;
            if(missionIndex>=totalMissions){gm.statusMessage="Tüm teslimatlar tamamlandı!";RefreshMarkers();gm.Finish();return;}
            gm.statusMessage=JustUnlocked?CityLayout.Regions[unlockedStage]+" açıldı! Yeni görev için depoya dön.":"Teslimat başarılı! Yeni görev için depoya dön.";
            gm.ShowDeliverySummary();
            RefreshMarkers();
        }
        public bool AcceptMission(){
            if(carryingPackage||missionIndex>=totalMissions)return false;
            carryingPackage=true;packageHealth=100;timeLeft=acceptedLimit=TimeLimit;Collisions=0;JustUnlocked=false;
            GameManager.Instance.statusMessage="Paket yüklendi. Sarı teslimat alanına git!";
            CreatePackage();RefreshMarkers();
            if(AudioManager.Instance)AudioManager.Instance.PlayPickup();return true;
        }
        void CreatePackage(){
            RemovePackage();if(!packageSprite||!player)return;
            loadedPackage=new GameObject("Yüklenmiş kargo paketi");
            loadedPackage.transform.SetParent(player.transform,false);
            loadedPackage.transform.localPosition=new Vector3(0,-.28f,0);
            loadedPackage.transform.localScale=new Vector3(.46f,.46f,1);
            var view=loadedPackage.AddComponent<SpriteRenderer>();view.sprite=packageSprite;view.sharedMaterial=worldMaterial;view.sortingOrder=11;
        }
        void RemovePackage(){
            if(loadedPackage){loadedPackage.SetActive(false);Destroy(loadedPackage);}
            loadedPackage=null;
        }
        // GDD: çarpma şiddetine göre dayanıklılık düşer ve görev sonu ödülünü etkiler.
        public void ApplyDamage(float amount){
            if(!carryingPackage)return;
            Collisions++;packageHealth=Mathf.Clamp(packageHealth-amount,0,100);
            GameManager.Instance.statusMessage=packageHealth<=0?"Paket ağır hasarlı! Ödül en düşük seviyeye indi.":"Çarpışma! Paket hasar aldı, ödül azaldı.";
        }
        public bool IsRegionUnlocked(int region)=>region<=unlockedStage;
        void RefreshMarkers(){
            SetMarker(depot,!carryingPackage&&missionIndex<totalMissions,new Color(.16f,.74f,1));
            if(gateBarriers!=null)for(int i=0;i<gateBarriers.Length;i++)if(gateBarriers[i])gateBarriers[i].SetActive(i>=unlockedStage);
            // Bölge kapıları satın alınmaz; yalnızca kilitli sınırı gösteren işaret olarak kalır.
            if(gatePoints!=null)for(int i=0;i<gatePoints.Length;i++){
                if(!gatePoints[i])continue;
                gatePoints[i].gameObject.SetActive(i>=unlockedStage);
                var marker=gatePoints[i].GetComponent<SpriteRenderer>();
                if(marker)marker.color=new Color32(155,116,190,200);
            }
            for(int i=0;i<destinations.Length;i++){
                var s=destinations[i].GetComponent<SpriteRenderer>();
                if(!s)continue;
                if(carryingPackage&&i==TargetIndex)s.color=new Color(1,.85f,.16f);
                else if(!IsRegionUnlocked(CityLayout.Stage(i)))s.color=new Color(.24f,.28f,.30f,.30f);
                else if(i<missionIndex)s.color=new Color(.3f,.8f,.55f,.5f);
                else s.color=new Color(.48f,.58f,.60f,.55f);
            }
        }
        void SetMarker(Transform t,bool active,Color c){var sr=t.GetComponent<SpriteRenderer>();if(sr)sr.color=active?c:new Color(.4f,.5f,.55f,.55f);}
    }
}
