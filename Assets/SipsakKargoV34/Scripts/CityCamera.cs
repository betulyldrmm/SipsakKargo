using UnityEngine;
namespace SipsakKargo.V34
{
    public class CityCamera:MonoBehaviour
    {
        public Camera cam;
        public PlayerCarController player;
        public DeliveryManager delivery;
        public SpriteRenderer arrow;
        void LateUpdate(){
            if(!cam||!player||!delivery||!arrow)return;
            // UI reference resolution matches screen width. Reserve the actual HUD space.
            float scale=Screen.width/1280f;
            float bottom=Mathf.Min(.22f,72f*scale/Mathf.Max(1,Screen.height));
            float top=Mathf.Min(.35f,164f*scale/Mathf.Max(1,Screen.height));
            cam.rect=new Rect(0,bottom,1,Mathf.Max(.35f,1-bottom-top));
            cam.orthographicSize=10.5f;
            float halfW=cam.orthographicSize*cam.aspect;
            float x=halfW>=CityLayout.HalfWidth?0:Mathf.Clamp(player.transform.position.x,-CityLayout.HalfWidth+halfW,CityLayout.HalfWidth-halfW);
            float y=Mathf.Clamp(player.transform.position.y,-CityLayout.HalfHeight+cam.orthographicSize,CityLayout.HalfHeight-cam.orthographicSize);
            cam.transform.position=new Vector3(x,y,-10);
            bool playing=GameManager.Instance&&GameManager.Instance.State==GameManager.GameState.Playing;
            arrow.enabled=playing;
            if(!playing||!delivery.ActiveTarget)return;
            Vector2 d=(Vector2)(delivery.ActiveTarget.position-player.transform.position);
            if(d.sqrMagnitude<.25f){arrow.enabled=false;return;}
            arrow.transform.position=(Vector2)player.transform.position+d.normalized*1.65f;
            arrow.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg-90);
            arrow.color=delivery.carryingPackage?new Color(1,.85f,.2f):new Color(.2f,.8f,1);
        }
    }
}
