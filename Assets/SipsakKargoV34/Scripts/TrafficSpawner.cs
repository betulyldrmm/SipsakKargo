using UnityEngine;
using System.Collections.Generic;
namespace SipsakKargo.V34
{
    public class TrafficSpawner:MonoBehaviour
    {
        public GameObject trafficPrefab;
        public Sprite[] models;
        public DeliveryManager delivery;
        readonly List<GameObject> cars=new List<GameObject>();
        float timer;
        public void ResetTraffic(){foreach(var c in cars)if(c){c.SetActive(false);Destroy(c);}cars.Clear();timer=0;}
        void Update(){
            if(!GameManager.Instance||GameManager.Instance.State!=GameManager.GameState.Playing||!trafficPrefab)return;
            int level=delivery.Stage;
            float rightEdge=CityLayout.OpenRightEdge(delivery.unlockedStage);
            timer+=Time.deltaTime;
            float interval=level==0?3.2f:level==1?2.1f:1.35f;
            if(timer<interval)return;timer=0;
            cars.RemoveAll(c=>!c);
            if(cars.Count>=9+level*5)return;
            bool vertical=Random.value<(.15f+level*.18f);
            float sign=Random.value>.5f?1:-1;
            Vector2 pos,dir;
            if(vertical){
                var openRoads=new List<float>();
                foreach(float x in CityLayout.Vertical)if(x<rightEdge-2f)openRoads.Add(x);
                if(openRoads.Count==0)return;
                float roadX=openRoads[Random.Range(0,openRoads.Count)];
                pos=new Vector2(roadX+sign*.95f,-sign*16.2f);dir=new Vector2(0,sign);
            } else {
                float y=CityLayout.Horizontal[Random.Range(0,CityLayout.Horizontal.Length)];
                pos=new Vector2(sign>0?-30.2f:rightEdge-1.8f,y-sign*.95f);dir=new Vector2(sign,0);
            }
            if(Physics2D.OverlapCircle(pos,1.1f))return;
            float angle=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg-90;
            var go=Instantiate(trafficPrefab,pos,Quaternion.Euler(0,0,angle));
            var car=go.GetComponent<TrafficCar>();car.direction=dir;car.speed=Random.Range(2.2f,3.3f)+level*.25f;
            var sr=go.GetComponentInChildren<SpriteRenderer>();
            if(sr&&models.Length>0)sr.sprite=models[Random.Range(0,models.Length)];
            cars.Add(go);
        }
    }
}
