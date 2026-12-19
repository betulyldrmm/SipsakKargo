using UnityEngine;
using System.Collections.Generic;
namespace SipsakKargo.V34
{
    [RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D))]
    public class TrafficCar:MonoBehaviour
    {
        public Vector2 direction=Vector2.right;
        public float speed=3,lifeTime=60;
        const float Lane=.95f;
        const float Box=2.45f;
        const float StopGap=.55f;
        static readonly List<TrafficCar> All=new List<TrafficCar>();
        Rigidbody2D rb;
        int decidedX=int.MinValue,decidedY=int.MinValue;
        bool turnPending;
        Vector2 turnDir;
        float turnAt;
        public bool Waiting {get;private set;}
        static int nextUid;
        int uid;
        void Awake(){rb=GetComponent<Rigidbody2D>();uid=++nextUid;}
        void OnEnable(){All.Add(this);}
        void OnDisable(){All.Remove(this);}
        Vector2 Dir=>direction.normalized;
        bool Horizontal=>Mathf.Abs(Dir.x)>Mathf.Abs(Dir.y);

        static int Nearest(float[] roads,float v){
            int best=0;for(int i=1;i<roads.Length;i++)if(Mathf.Abs(roads[i]-v)<Mathf.Abs(roads[best]-v))best=i;return best;
        }
        bool NextNode(Vector2 p,out int ix,out int iy,out float along){
            var d=Dir;ix=iy=-1;along=float.MaxValue;
            if(Horizontal){
                iy=Nearest(CityLayout.Horizontal,p.y);
                for(int i=0;i<CityLayout.Vertical.Length;i++){
                    float a=(CityLayout.Vertical[i]-p.x)*Mathf.Sign(d.x);
                    if(a>-Box&&a<along){along=a;ix=i;}
                }
            } else {
                ix=Nearest(CityLayout.Vertical,p.x);
                for(int i=0;i<CityLayout.Horizontal.Length;i++){
                    float a=(CityLayout.Horizontal[i]-p.y)*Mathf.Sign(d.y);
                    if(a>-Box&&a<along){along=a;iy=i;}
                }
            }
            return ix>=0&&iy>=0&&along<float.MaxValue;
        }
        static bool InBox(Vector2 p,int ix,int iy)=>Mathf.Abs(p.x-CityLayout.Vertical[ix])<Box&&Mathf.Abs(p.y-CityLayout.Horizontal[iy])<Box;

        void Decide(int ix,int iy,float rightEdge){
            decidedX=ix;decidedY=iy;turnPending=false;
            float r=Random.value;
            if(r<.56f)return;
            var d=Dir;
            Vector2 right=new Vector2(d.y,-d.x),left=new Vector2(-d.y,d.x);
            Vector2 nd=r<.78f?right:left;
            float vx=CityLayout.Vertical[ix],hy=CityLayout.Horizontal[iy];
            if(Mathf.Abs(nd.y)>.5f){
                if(vx>=rightEdge-2f)return;
                turnAt=vx+Mathf.Sign(nd.y)*Lane;
            } else {
                if(nd.x>0&&vx+3f>=rightEdge-1.2f)return;
                turnAt=hy-Mathf.Sign(nd.x)*Lane;
            }
            turnDir=nd;turnPending=true;
        }

        bool ConflictAt(int ix,int iy){
            var d=Dir;
            foreach(var o in All){
                if(o==this||!o||!o.rb)continue;
                bool perpendicular=Mathf.Abs(Vector2.Dot(d,o.Dir))<.5f;
                if(!perpendicular)continue;
                if(InBox(o.rb.position,ix,iy))return true;
                if(o.NextNode(o.rb.position,out int ox,out int oy,out float oa)&&ox==ix&&oy==iy&&
                   oa-Box<StopGap&&!InBox(o.rb.position,ix,iy)&&!o.Waiting&&o.uid<uid)return true;
            }
            return false;
        }

        void FixedUpdate(){
            lifeTime-=Time.fixedDeltaTime;
            float rightEdge=CityLayout.OpenRightEdge(DeliveryManager.Instance?DeliveryManager.Instance.unlockedStage:0);
            Vector2 p=rb.position,d=Dir;
            float nextSpeed=speed;Waiting=false;

            foreach(var hit in Physics2D.RaycastAll(p+d*.86f,d,1.3f)){
                if(hit.collider&&hit.collider.attachedRigidbody!=rb&&
                  (hit.collider.GetComponent<PlayerCarController>()||hit.collider.GetComponent<TrafficCar>())){
                    nextSpeed=0;break;
                }
            }
            if(NextNode(p,out int ix,out int iy,out float along)){
                if((ix!=decidedX||iy!=decidedY)&&along<4.5f)Decide(ix,iy,rightEdge);
                bool inside=InBox(p,ix,iy);
                float toEntry=along-Box;
                if(!inside&&toEntry>0&&toEntry<StopGap+.35f&&ConflictAt(ix,iy)){nextSpeed=0;Waiting=true;}
            }
            Vector2 next=p+d*nextSpeed*Time.fixedDeltaTime;
            if(turnPending){
                float before=(Horizontal?p.x:p.y)-turnAt,after=(Horizontal?next.x:next.y)-turnAt;
                if(Mathf.Sign(before)!=Mathf.Sign(after)||Mathf.Approximately(after,0)){
                    if(Horizontal)next.x=turnAt;else next.y=turnAt;
                    direction=turnDir;turnPending=false;
                    rb.MoveRotation(Mathf.Atan2(turnDir.y,turnDir.x)*Mathf.Rad2Deg-90);
                }
            }
            rb.MovePosition(next);

            d=Dir;
            if(lifeTime<=0||next.x>=rightEdge-1.2f||(d.x<0&&next.x< -30.5f)||
               (d.y>0&&next.y>16.5f)||(d.y<0&&next.y< -16.5f))Destroy(gameObject);
        }
    }
}
