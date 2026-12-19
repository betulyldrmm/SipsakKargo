using UnityEngine;
using UnityEngine.SceneManagement;
namespace SipsakKargo.V34
{
    public class GameManager : MonoBehaviour
    {
        public const string MenuScene="MainMenu";
        public const string GameScene="SipsakKargo_Game";
        const string BestScoreKey="SipsakKargo_BestScore";
        public static bool StartImmediately;
        public static GameManager Instance;
        public enum GameState { MainMenu, Playing, Paused, MissionOffer, DeliverySummary, MissionFailed, Results, GameOver }
        public const int MaxFailures=3;
        public int RemainingChances=>Mathf.Max(0,MaxFailures-failedDeliveries);
        public const int MaxDamaged=3;
        public int RemainingDamage=>Mathf.Max(0,MaxDamaged-damagedPackages);
        public bool LostByDamage {get;private set;}
        public GameState State { get; private set; }=GameState.MainMenu;
        public PlayerCarController player;
        public DeliveryManager delivery;
        public TrafficSpawner traffic;
        public int score,money,completedDeliveries,failedDeliveries,damagedPackages;
        public float elapsed;
        public string statusMessage;
        public static int BestScore=>PlayerPrefs.GetInt(BestScoreKey,0);
        public bool NewRecord {get;private set;}
        int offerFrame;
        void Awake(){Instance=this;Time.timeScale=0;}
        void Start(){if(StartImmediately){StartImmediately=false;StartGame();}}
        void OnDestroy(){if(Instance==this){Instance=null;Time.timeScale=1;}}
        void Update(){
            if(KargoInput.Pause){
                if(State==GameState.Playing)Pause();
                else if(State==GameState.Paused)Resume();
                else if(State==GameState.MissionOffer)CancelMissionOffer();
            }
            if(State==GameState.MissionOffer&&Time.frameCount>offerFrame&&KargoInput.Interact)AcceptMissionOffer();
            if(State==GameState.Playing)elapsed+=Time.deltaTime;
        }
        void SetState(GameState next){State=next;Time.timeScale=next==GameState.Playing?1:0;}
        public void StartGame(){
            score=money=completedDeliveries=failedDeliveries=damagedPackages=0;elapsed=0;NewRecord=false;LostByDamage=false;
            player.ResetCar();traffic.ResetTraffic();delivery.ResetRun();
            statusMessage="Mavi kargo merkezinde dur ve E ile görev panosunu aç.";
            SetState(GameState.Playing);
        }
        public void Pause(){if(State==GameState.Playing)SetState(GameState.Paused);}
        public void Resume(){if(State==GameState.Paused||State==GameState.DeliverySummary||State==GameState.MissionFailed)SetState(GameState.Playing);}
        public void ShowMissionOffer(){
            if(State!=GameState.Playing||!delivery.NearDepot||delivery.carryingPackage)return;
            offerFrame=Time.frameCount;SetState(GameState.MissionOffer);
        }
        public void AcceptMissionOffer(){
            if(State!=GameState.MissionOffer||!delivery.AcceptMission())return;
            delivery.BlockInteractionThisFrame();SetState(GameState.Playing);
        }
        public void CancelMissionOffer(){
            if(State!=GameState.MissionOffer)return;
            statusMessage="Hazır olduğunda depoda E ile görevi kabul et.";
            delivery.BlockInteractionThisFrame();SetState(GameState.Playing);
        }
        public void AddReward(int points,int cash){score+=points;money+=cash;completedDeliveries++;}
        public void ShowDeliverySummary(){SetState(GameState.DeliverySummary);}
        public void MissionFailed(bool packageDestroyed){
            if(packageDestroyed)damagedPackages++;else failedDeliveries++;
            if(damagedPackages>=MaxDamaged){LostByDamage=true;statusMessage="Üç paket ağır hasar gördü.";SaveRecord();SetState(GameState.GameOver);}
            else if(failedDeliveries>=MaxFailures){LostByDamage=false;statusMessage="Üç teslimat süresinde yapılamadı.";SaveRecord();SetState(GameState.GameOver);}
            else SetState(GameState.MissionFailed);
        }
        public void Finish(){
            if(State==GameState.Results||State==GameState.GameOver)return;
            SaveRecord();SetState(GameState.Results);
        }
        void SaveRecord(){
            NewRecord=score>0&&score>BestScore;
            if(NewRecord){PlayerPrefs.SetInt(BestScoreKey,score);PlayerPrefs.Save();}
        }
        public void ReturnToMenu(){
            if(State!=GameState.Results&&State!=GameState.GameOver&&State!=GameState.MainMenu)SaveRecord();
            if(Application.CanStreamedLevelBeLoaded(MenuScene)){Time.timeScale=1;SceneManager.LoadScene(MenuScene);}
            else SetState(GameState.MainMenu);
        }
    }
}
