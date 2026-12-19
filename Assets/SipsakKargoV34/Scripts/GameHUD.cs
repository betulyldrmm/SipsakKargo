using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
namespace SipsakKargo.V34
{
    public class GameHUD:MonoBehaviour
    {
        public GameManager game;
        public DeliveryManager delivery;
        public Sprite logo,healthIcon,coinIcon,clockIcon,homeIcon,pauseIcon;
        Image cardIcon,secondaryIcon;
        Font font;
        RectTransform hud,menu,map,playerDot,targetDot;
        Text stats,income,health,goal,clock,stage,status,heading,eyebrow,details,primaryText,secondaryText;
        Image[] regionShades=new Image[3];
        Image[] gateDots=new Image[2];
        Image[] stopDots;
        Image healthFill;
        Button primary,secondary;
        readonly Color ink=new Color32(12,27,36,255),panel=new Color32(24,43,54,255),white=new Color32(238,245,239,255),muted=new Color32(167,193,195,255),mint=new Color32(74,220,180,255),gold=new Color32(255,206,100,255),gatePurple=new Color32(196,126,255,255);
        void Start(){
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var obj=new GameObject("V3 Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            obj.transform.SetParent(transform,false);
            obj.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=obj.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=0;
            var es=new GameObject("V3 EventSystem",typeof(EventSystem));es.transform.SetParent(transform,false);
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#elif ENABLE_LEGACY_INPUT_MANAGER
            es.AddComponent<StandaloneInputModule>();
#endif
            var root=(RectTransform)obj.transform;
            hud=Rect("HUD",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            var bar=Rect("Top",hud,new Vector2(0,1),Vector2.one,new Vector2(0,-164),Vector2.zero);
            Fill(bar,ink);
            var left=Rect("Paket",bar,new Vector2(0,0),new Vector2(0,1),new Vector2(12,10),new Vector2(330,-10));Fill(left,panel);
            Icon(left,"Paket ikonu",healthIcon,new Vector2(12,112),new Vector2(36,136));
            health=TextAt(left,"Health",18,TextAnchor.MiddleLeft,new Vector2(42,110),new Vector2(306,138));health.color=white;
            var track=Rect("Health track",left,Vector2.zero,Vector2.zero,new Vector2(14,93),new Vector2(304,106));Fill(track,ink);
            var fill=Rect("Health fill",track,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);healthFill=Fill(fill,mint);
            Icon(left,"Coin",coinIcon,new Vector2(13,61),new Vector2(36,85));
            stats=TextAt(left,"Toplam değerler",17,TextAnchor.MiddleLeft,new Vector2(44,54),new Vector2(306,91));
            var incomeBox=Rect("Aktif sipariş kazancı",left,Vector2.zero,Vector2.zero,new Vector2(10,8),new Vector2(308,48));Fill(incomeBox,new Color32(34,67,73,255));
            income=Label(incomeBox,"Anlık tahmin",17,TextAnchor.MiddleLeft,Vector2.zero,Vector2.one,new Vector2(10,2),new Vector2(-8,-2));income.color=mint;
            var center=Rect("Aktif görev",bar,new Vector2(0,0),new Vector2(1,1),new Vector2(342,10),new Vector2(-300,-10));Fill(center,panel);
            stage=Label(center,"Bölge",15,TextAnchor.MiddleCenter,new Vector2(0,1),Vector2.one,new Vector2(8,-27),new Vector2(-8,-2));stage.color=mint;
            clock=Label(center,"Süre",32,TextAnchor.MiddleCenter,new Vector2(0,1),Vector2.one,new Vector2(10,-68),new Vector2(-10,-27));clock.fontStyle=FontStyle.Bold;
            var timeIcon=Fill(Rect("Saat ikonu",center,new Vector2(0,1),new Vector2(0,1),new Vector2(14,-61),new Vector2(40,-35)),Color.white);timeIcon.sprite=clockIcon;timeIcon.preserveAspect=true;
            goal=Label(center,"Hedef",17,TextAnchor.MiddleCenter,Vector2.zero,Vector2.one,new Vector2(10,2),new Vector2(-10,-69));
            var right=Rect("Mini harita kartı",bar,new Vector2(1,0),Vector2.one,new Vector2(-288,8),new Vector2(-12,-8));Fill(right,panel);
            Label(right,"Mini harita",13,TextAnchor.MiddleLeft,new Vector2(0,1),Vector2.one,new Vector2(12,-23),new Vector2(-6,0)).text="Sarı: hedef · Mavi: depo · Gri: kilitli bölge";
            map=Rect("Şehir planı",right,Vector2.zero,Vector2.one,new Vector2(12,8),new Vector2(-12,-25));
            DrawMap();
            var bottom=Rect("Alt bilgi",hud,Vector2.zero,new Vector2(1,0),Vector2.zero,new Vector2(0,72));Fill(bottom,ink);
            status=Label(bottom,"Durum",19,TextAnchor.MiddleLeft,new Vector2(0,.5f),Vector2.one,new Vector2(18,0),new Vector2(-18,0));status.color=mint;
            Label(bottom,"Kontrol",15,TextAnchor.MiddleLeft,Vector2.zero,new Vector2(1,.5f),new Vector2(18,0),new Vector2(-18,0)).text="WASD / oklar: Sürüş    SPACE: Fren    E: Etkileşim    ESC: Duraklat";
            menu=Rect("Menü",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);Fill(menu,new Color32(8,20,29,235));
            var card=Rect("Menü paneli",menu,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-330,-270),new Vector2(330,270));Fill(card,panel);
            var accent=Rect("Accent",card,new Vector2(0,1),Vector2.one,new Vector2(0,-6),Vector2.zero);Fill(accent,mint);
            var icon=Rect("Kargo amblemi",card,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(-38,-96),new Vector2(38,-20));var img=Fill(icon,Color.white);img.sprite=logo;img.preserveAspect=true;cardIcon=img;
            eyebrow=Label(card,"Üst başlık",15,TextAnchor.MiddleCenter,new Vector2(0,1),Vector2.one,new Vector2(10,-122),new Vector2(-10,-98));eyebrow.color=mint;
            heading=Label(card,"Başlık",34,TextAnchor.MiddleCenter,new Vector2(0,1),Vector2.one,new Vector2(15,-175),new Vector2(-15,-123));heading.fontStyle=FontStyle.Bold;
            details=Label(card,"Açıklama",22,TextAnchor.MiddleCenter,new Vector2(0,1),Vector2.one,new Vector2(30,-378),new Vector2(-30,-178));
            primary=MakeButton(card,"Birincil",new Vector2(-190,82),new Vector2(190,137),mint,out primaryText);
            secondary=MakeButton(card,"İkincil",new Vector2(-190,20),new Vector2(190,73),new Color32(57,78,91,255),out secondaryText);
            secondaryIcon=Fill(Rect("Ana menü ikonu",(RectTransform)secondary.transform,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(16,-13),new Vector2(42,13)),Color.white);secondaryIcon.sprite=homeIcon;secondaryIcon.preserveAspect=true;secondaryIcon.raycastTarget=false;
            primary.onClick.AddListener(Primary);secondary.onClick.AddListener(Secondary);Refresh();
        }
        void Update(){if(hud)Refresh();}
        void Refresh(){
            bool playing=game.State==GameManager.GameState.Playing;
            hud.gameObject.SetActive(playing);menu.gameObject.SetActive(!playing);
            if(playing){
                float h=delivery.carryingPackage?delivery.packageHealth:100;
                health.text=delivery.carryingPackage?"Paket dayanıklılığı  %"+Mathf.RoundToInt(h):"Paket yüklenmedi";
                healthFill.rectTransform.anchorMax=new Vector2(delivery.carryingPackage?h/100:0,1);healthFill.color=Color.Lerp(new Color32(232,91,78,255),mint,h/100);
                stats.text=$"Puan {game.score}  •  Para ₺{game.money}\nTeslimat {game.completedDeliveries}/{delivery.totalMissions}  •  Süre hakkı {game.RemainingChances}  •  Hasar hakkı {game.RemainingDamage}";
                income.text=delivery.carryingPackage?$"Bu sipariş: ₺{delivery.CurrentCash} (tahmini)\nAzami ₺{delivery.MaxCash}  •  Kayıp ₺{delivery.CurrentLostCash}":"Aktif görev yok";
                income.color=delivery.carryingPackage&&delivery.CurrentLostCash>0?gold:mint;
                stage.text=$"{delivery.Region.ToUpper()}  •  GÖREV {Mathf.Min(delivery.missionIndex+1,delivery.totalMissions)}/{delivery.totalMissions}";
                clock.text=delivery.carryingPackage?FormatTime(delivery.timeLeft):"PAKET BEKLİYOR";
                clock.color=delivery.carryingPackage&&delivery.timeLeft<20?new Color32(255,112,96,255):white;
                goal.text=delivery.carryingPackage?$"Hedef: {delivery.Address}  •  {delivery.TargetDistance:0} m":$"Sıradaki: {delivery.Address}  •  {delivery.Distance:0} m\nSüre {delivery.TimeLimit:0} sn  •  Azami ödül ₺{delivery.MaxCash}";
                if(delivery.carryingPackage)status.text=delivery.NearTarget?(delivery.player.CurrentSpeed>1.2f?"SPACE ile dur, sonra E tuşuna bas.":"Teslimat için E tuşuna bas."):game.statusMessage;
                else if(delivery.NearDepot)status.text=delivery.player.CurrentSpeed>1.2f?"Kargo merkezinde SPACE ile dur.":"Görev panosunu aç: E";
                else status.text=game.statusMessage;
                for(int i=0;i<regionShades.Length;i++)regionShades[i].enabled=!delivery.IsRegionUnlocked(i);
                for(int i=0;i<gateDots.Length;i++)gateDots[i].enabled=!delivery.IsRegionUnlocked(i+1);
                for(int i=0;i<stopDots.Length;i++)stopDots[i].color=delivery.IsRegionUnlocked(CityLayout.Stage(i))?(i<delivery.missionIndex?new Color32(89,196,142,255):new Color32(180,210,183,255)):new Color32(99,108,111,255);
                MoveDot(playerDot,delivery.player.transform.position);
                MoveDot(targetDot,delivery.ActiveTarget.position);
                targetDot.GetComponent<Image>().color=delivery.carryingPackage?gold:new Color32(54,172,255,255);
            }else{
                var state=game.State;
                bool main=state==GameManager.GameState.MainMenu, paused=state==GameManager.GameState.Paused, offer=state==GameManager.GameState.MissionOffer, summary=state==GameManager.GameState.DeliverySummary, failed=state==GameManager.GameState.MissionFailed, lost=state==GameManager.GameState.GameOver;
                eyebrow.text=main?"ŞEHİR İÇİ KARGO":paused?"SÜRÜŞ MOLASI":offer?"ŞİPŞAK KARGO DAĞITIM MERKEZİ":summary?"GÖREV SONU":failed?"GÖREV SONU":lost?"OYUN BİTTİ":"TÜM GÖREVLER TAMAMLANDI";
                heading.text=main?"ŞİPŞAK KARGO":paused?"DURAKLATILDI":offer?"GÖREV PANOSU":summary?"TESLİMAT BAŞARILI":failed?"GÖREV BAŞARISIZ":lost?"KOVULDUN!":"TEBRİKLER!";
                if(main)details.text="Kargo merkezinden paketi al, trafikten kaçın,\nzamanında ve hasarsız teslim et.\nSüre biterse ya da paket ağır hasar görürse görev\nbaşarısız olur. 3 süre veya 3 hasar hakkı biterse\noyun biter. 16 teslimatı yaparsan kazanırsın.\nW A S D / Oklar • SPACE • E • ESC\nEn yüksek puan: "+GameManager.BestScore;
                else if(paused)details.text="Görev süresi ve trafik durduruldu.\nHazır olduğunda sürüşe geri dön.";
                else if(offer)details.text=$"Görev {delivery.missionIndex+1}/{delivery.totalMissions}: {delivery.Address}\nBölge: {delivery.Region}\nHedef mesafe: {delivery.Distance:0} m   •   Süre sınırı: {delivery.TimeLimit:0} sn\nÖdül: en fazla {delivery.MaxPoints} puan / ₺{delivery.MaxCash}\nÖdül; süre, paket hasarı ve çarpışmaya göre azalır.";
                else if(summary)details.text=$"{delivery.LastAddress}\nTeslimat süresi: {FormatTime(delivery.LastTime)}\nPaket durumu: %{delivery.LastHealth:0}  •  Çarpışma: {delivery.LastCollisions}\nKazanılan ödül: +{delivery.LastPoints} puan  •  +₺{delivery.LastCash}\n{(delivery.JustUnlocked?"YENİ BÖLGE AÇILDI: "+CityLayout.Regions[delivery.unlockedStage]:"Sonraki görev için kargo merkezine dön.")}";
                else if(failed)details.text=$"{delivery.LastAddress}\n{(delivery.LastFailWasDamage?"Paket ağır hasar gördü, teslim edilemedi.":"Süre doldu, paket teslim edilemedi.")}\nPaket durumu: %{delivery.LastHealth:0}  •  Çarpışma: {delivery.LastCollisions}\nKazanılan ödül: yok\nKalan süre hakkı: {game.RemainingChances}/{GameManager.MaxFailures}  •  Kalan hasar hakkı: {game.RemainingDamage}/{GameManager.MaxDamaged}\nGörevi tekrar almak için kargo merkezine dön.";
                else if(lost)details.text=$"{(game.LostByDamage?"Üç paket ağır hasar gördü;":"Üç teslimat süresinde yapılamadı;")}\nŞipşak Kargo seni işten çıkardı.\nTeslimat: {game.completedDeliveries}/{delivery.totalMissions}  •  Süresi dolan: {game.failedDeliveries}  •  Hasarlı paket: {game.damagedPackages}\nToplam puan: {game.score}  •  Toplam para: ₺{game.money}\nOynanış süresi: {FormatTime(game.elapsed)}\n{RecordLine()}";
                else details.text=$"Teslimat: {game.completedDeliveries}/{delivery.totalMissions}  •  Başarısız görev: {game.failedDeliveries}\nToplam puan: {game.score}  •  Toplam para: ₺{game.money}\nOynanış süresi: {FormatTime(game.elapsed)}\nSon teslimat: %{delivery.LastHealth:0} paket  •  {FormatTime(delivery.LastTime)}\n{RecordLine()}";
                primaryText.text=main?"OYUNA BAŞLA":paused?"DEVAM ET":offer?"KABUL ET / PAKETİ YÜKLE (E)":summary||failed?"SÜRÜŞE DÖN":"TEKRAR OYNA";
                primary.interactable=true;
                secondary.gameObject.SetActive(!main);secondaryText.text=offer?"VAZGEÇ (ESC)":"ANA MENÜ";
                cardIcon.sprite=paused&&pauseIcon!=null?pauseIcon:logo;
                secondaryIcon.enabled=!offer&&homeIcon!=null;
            }
        }
        void Primary(){var s=game.State;if(s==GameManager.GameState.MissionOffer)game.AcceptMissionOffer();else if(s==GameManager.GameState.Paused||s==GameManager.GameState.DeliverySummary||s==GameManager.GameState.MissionFailed)game.Resume();else game.StartGame();Refresh();}
        void Secondary(){if(game.State==GameManager.GameState.MissionOffer)game.CancelMissionOffer();else game.ReturnToMenu();Refresh();}
        string RecordLine()=>game.NewRecord?"YENİ REKOR!  "+game.score+" puan":"En yüksek puan: "+GameManager.BestScore;
        string FormatTime(float seconds){int s=Mathf.Max(0,Mathf.CeilToInt(seconds));return $"{s/60:00}:{s%60:00}";}
        Vector2 MapUV(Vector2 p)=>new Vector2(Mathf.InverseLerp(-CityLayout.HalfWidth,CityLayout.HalfWidth,p.x),Mathf.InverseLerp(-CityLayout.HalfHeight,CityLayout.HalfHeight,p.y));
        void DrawMap(){
            Fill(map,new Color32(42,82,67,255));
            foreach(float y in CityLayout.Horizontal){float v=MapUV(new Vector2(0,y)).y;Fill(Rect("Horizontal",map,new Vector2(0,v-.055f),new Vector2(1,v+.055f),Vector2.zero,Vector2.zero),new Color32(73,87,96,255));}
            foreach(float x in CityLayout.Vertical){float u=MapUV(new Vector2(x,0)).x;Fill(Rect("Vertical",map,new Vector2(u-.035f,0),new Vector2(u+.035f,1),Vector2.zero,Vector2.zero),new Color32(73,87,96,255));}
            float[] boundaries={0,MapUV(new Vector2(-12,0)).x,MapUV(new Vector2(12,0)).x,1};
            for(int i=0;i<3;i++){
                regionShades[i]=Fill(Rect("Kilitli bölge "+i,map,new Vector2(boundaries[i],0),new Vector2(boundaries[i+1],1),Vector2.zero,Vector2.zero),new Color32(40,43,48,205));
                regionShades[i].enabled=i>0;
            }
            stopDots=new Image[CityLayout.Stops.Length];
            for(int i=0;i<stopDots.Length;i++)stopDots[i]=Dot("Teslimat",CityLayout.Stops[i],4,new Color32(163,172,162,255)).GetComponent<Image>();
            for(int i=0;i<gateDots.Length;i++)gateDots[i]=Dot("Bölge kapısı",CityLayout.GatePoints[i],8,gatePurple).GetComponent<Image>();
            Dot("Depo",CityLayout.Depot,7,new Color32(54,172,255,255));
            targetDot=Dot("Aktif hedef",CityLayout.Depot,10,gold);
            playerDot=Dot("Oyuncu",CityLayout.Depot,6,new Color32(95,233,255,255));
        }
        RectTransform Dot(string name,Vector2 p,float size,Color color){Vector2 a=MapUV(p);var r=Rect(name,map,a,a,new Vector2(-size/2,-size/2),new Vector2(size/2,size/2));Fill(r,color);return r;}
        void MoveDot(RectTransform r,Vector2 position){Vector2 a=MapUV(position);r.anchorMin=r.anchorMax=a;r.anchoredPosition=Vector2.zero;}
        RectTransform Rect(string name,RectTransform parent,Vector2 a,Vector2 b,Vector2 lo,Vector2 hi){
            var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=a;r.anchorMax=b;r.offsetMin=lo;r.offsetMax=hi;return r;
        }
        Image Fill(RectTransform r,Color c){var img=r.gameObject.AddComponent<Image>();img.color=c;return img;}
        Text Label(RectTransform p,string name,int size,TextAnchor anchor,Vector2 a,Vector2 b,Vector2 lo,Vector2 hi){
            var t=Rect(name,p,a,b,lo,hi).gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.color=white;t.alignment=anchor;t.raycastTarget=false;t.resizeTextForBestFit=true;t.resizeTextMinSize=13;t.resizeTextMaxSize=size;return t;
        }
        Text TextAt(RectTransform p,string name,int size,TextAnchor anchor,Vector2 lo,Vector2 hi)=>Label(p,name,size,anchor,Vector2.zero,Vector2.zero,lo,hi);
        void Icon(RectTransform p,string name,Sprite sprite,Vector2 lo,Vector2 hi){var img=Fill(Rect(name,p,Vector2.zero,Vector2.zero,lo,hi),Color.white);img.sprite=sprite;img.preserveAspect=true;}
        Button MakeButton(RectTransform p,string name,Vector2 lo,Vector2 hi,Color color,out Text label){
            var r=Rect(name,p,new Vector2(.5f,0),new Vector2(.5f,0),lo,hi);var img=Fill(r,color);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=img;
            label=Label(r,"Etiket",22,TextAnchor.MiddleCenter,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);label.fontStyle=FontStyle.Bold;label.color=color==mint?ink:white;return b;
        }
    }
}
