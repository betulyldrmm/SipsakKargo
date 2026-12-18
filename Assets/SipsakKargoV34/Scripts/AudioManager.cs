using UnityEngine;
namespace SipsakKargo.V34
{
    public class AudioManager:MonoBehaviour
    {
        public static AudioManager Instance;
        public AudioClip pickup,delivery,crash,music,engine;
        public PlayerCarController player;
        AudioSource effects,background,motor;
        bool musicStarted, motorStarted, wasPlaying;
        void Awake(){
            Instance=this;
            effects=Make(null,false,.65f);
            background=Make(music,true,.18f);
            motor=Make(engine,true,.09f);
        }
        AudioSource Make(AudioClip clip,bool loop,float volume){var s=gameObject.AddComponent<AudioSource>();s.clip=clip;s.loop=loop;s.volume=volume;s.playOnAwake=false;return s;}
        void OnDestroy(){if(Instance==this)Instance=null;}
        void Update(){
            var gm=GameManager.Instance;
            bool playing=gm&&gm.State==GameManager.GameState.Playing;
            if(gm&&gm.State==GameManager.GameState.MainMenu){
                background.Stop();motor.Stop();musicStarted=motorStarted=wasPlaying=false;return;
            }
            if(playing){
                if(!wasPlaying){
                    if(music){if(musicStarted)background.UnPause();else{background.Play();musicStarted=true;}}
                    if(engine){if(motorStarted)motor.UnPause();else{motor.Play();motorStarted=true;}}
                }
                float speed=player?Mathf.Clamp01(player.CurrentSpeed/6):0;
                motor.pitch=.75f+speed*1.05f;motor.volume=.065f+speed*.26f;
            }else if(wasPlaying){
                background.Pause();motor.Pause();
            }
            wasPlaying=playing;
        }
        public void PlayPickup(){if(pickup)effects.PlayOneShot(pickup);}
        public void PlayDelivery(){if(delivery)effects.PlayOneShot(delivery);}
        public void PlayCrash(){if(crash)effects.PlayOneShot(crash);}
    }
}
