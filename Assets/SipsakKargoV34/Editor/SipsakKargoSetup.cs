using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace SipsakKargo.V34
{
    public static class SipsakKargoSetup
    {
        const string Root="Assets/SipsakKargoV34";
        static Material mat;
        static Sprite tile,grass,asphalt,sidewalk,van,marker,tree,arrow,gateIcon;
        static Sprite[] buildings,models;
        static Transform city;
        static Color C(byte r,byte g,byte b)=>new Color32(r,g,b,255);
        [MenuItem("Şipşak Kargo/V3.4 - 16 Görevli Şehri Oluştur",true)]
        static bool Validate()=>!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling;
        [MenuItem("Şipşak Kargo/V3.4 - 16 Görevli Şehri Oluştur")]
        static void CreateScene(){
            if(!Validate())return;
            if(!EditorUtility.DisplayDialog("Şipşak Kargo V3.4","Yeni V3.4 sahnesi oluşturulacak. Eski sahneler korunur.","Oluştur","Vazgeç"))return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            try{
                Prepare();
                if(!AssetDatabase.IsValidFolder("Assets/Scenes"))AssetDatabase.CreateFolder("Assets","Scenes");
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                BuildCity();
                var cameraObj=new GameObject("Main Camera");cameraObj.tag="MainCamera";
                var cam=cameraObj.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=10.5f;cam.backgroundColor=C(17,35,42);cam.clearFlags=CameraClearFlags.SolidColor;cameraObj.transform.position=new Vector3(-20,-6,-10);cameraObj.AddComponent<AudioListener>();
                var light=new GameObject("Global Light 2D").AddComponent<Light2D>();light.lightType=Light2D.LightType.Global;light.intensity=1;
                var player=Vehicle("DeliveryVan V3",van,CityLayout.Depot+new Vector2(1.2f,0),-90,false).AddComponent<PlayerCarController>();player.gameObject.tag="Player";
                var depot=Point("Kargo yükleme alanı",CityLayout.Depot);
                var targets=new Transform[CityLayout.Stops.Length];
                for(int i=0;i<targets.Length;i++)targets[i]=Point($"{i+1:00} {CityLayout.Addresses[i]}",CityLayout.Stops[i]);
                var delivery=new GameObject("DeliveryManager V3").AddComponent<DeliveryManager>();delivery.player=player;delivery.depot=depot;delivery.destinations=targets;delivery.packageSprite=Import("package");delivery.worldMaterial=mat;
                delivery.gateBarriers=new GameObject[2];delivery.gatePoints=new Transform[2];
                for(int i=0;i<2;i++){
                    delivery.gateBarriers[i]=RegionBarrier(i);
                    delivery.gatePoints[i]=Visual("Bölge açma noktası • "+CityLayout.Regions[i+1],gateIcon,CityLayout.GatePoints[i],new Vector2(1.45f,1.45f),new Color32(155,116,190,255),12,city).transform;
                }
                var traffic=new GameObject("TrafficSpawner V3").AddComponent<TrafficSpawner>();traffic.trafficPrefab=Prefab();traffic.models=models;traffic.delivery=delivery;
                var game=new GameObject("GameManager V3").AddComponent<GameManager>();game.player=player;game.delivery=delivery;game.traffic=traffic;
                var sound=new GameObject("AudioManager V3").AddComponent<AudioManager>();sound.player=player;sound.pickup=Load<AudioClip>("Audio/pickup.wav");sound.delivery=Load<AudioClip>("Audio/delivery.wav");sound.crash=Load<AudioClip>("Audio/crash.wav");sound.music=Load<AudioClip>("Audio/music.wav");sound.engine=Load<AudioClip>("Audio/engine.wav");
                var direction=Visual("Hedef yön oku",arrow,Vector2.zero,new Vector2(1.05f,1.05f),Color.white,15).GetComponent<SpriteRenderer>();
                var follow=new GameObject("Kamera ve yön takibi").AddComponent<CityCamera>();follow.cam=cam;follow.player=player;follow.delivery=delivery;follow.arrow=direction;
                var hud=new GameObject("GameHUD V3").AddComponent<GameHUD>();hud.game=game;hud.delivery=delivery;hud.logo=Import("van");hud.healthIcon=Import("package");hud.coinIcon=Import("coin");hud.clockIcon=Import("clock");
                string path=AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/SipsakKargo_Game_V34.unity");
                if(!EditorSceneManager.SaveScene(scene,path))throw new Exception("Sahne kaydedilemedi.");
                AssetDatabase.SaveAssets();Selection.activeGameObject=player.gameObject;
                EditorUtility.DisplayDialog("Şipşak Kargo V3.4","Sahne oluşturuldu:\n"+path+"\nPlay ile test et.","Tamam");
            }catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("V3.4 Kurulum","Console'daki ilk kırmızı hatayı paylaş.\n"+e.Message,"Tamam");}
        }
        static T Load<T>(string relative)where T:UnityEngine.Object{var asset=AssetDatabase.LoadAssetAtPath<T>(Root+"/"+relative);if(!asset)throw new Exception("Dosya yok: "+relative);return asset;}
        static Sprite Import(string name){
            string p=Root+"/Art/"+name+".png";
            AssetDatabase.ImportAsset(p,ImportAssetOptions.ForceSynchronousImport);
            var i=AssetImporter.GetAtPath(p)as TextureImporter;if(!i)throw new Exception("Görsel yok: "+name);
            i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=32;i.filterMode=FilterMode.Point;i.mipmapEnabled=false;i.textureCompression=TextureImporterCompression.Uncompressed;i.alphaIsTransparency=true;
            var settings=new TextureImporterSettings();i.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;i.SetTextureSettings(settings);i.SaveAndReimport();
            return Load<Sprite>("Art/"+name+".png");
        }
        static void Prepare(){
            tile=Import("tile");grass=Import("grass");asphalt=Import("asphalt");sidewalk=Import("sidewalk");van=Import("van");marker=Import("marker");tree=Import("tree");arrow=Import("arrow");gateIcon=Import("gate");
            buildings=new[]{Import("apartment"),Import("shop"),Import("apartment2"),Import("shop2"),Import("depot")};
            models=new[]{Import("car0"),Import("car1"),Import("car2"),Import("car3")};
            var shader=Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");if(!shader)throw new Exception("Universal 2D URP shader bulunamadı.");
            string path=Root+"/CityUnlit.mat";mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        }
        static GameObject Visual(string name,Sprite sprite,Vector2 pos,Vector2 size,Color color,int order,Transform parent=null){
            var go=new GameObject(name);if(parent)go.transform.SetParent(parent,false);
            go.transform.position=pos;
            go.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.color=color;sr.sortingOrder=order;return go;
        }
        static void Surface(string name,Sprite sprite,Vector2 pos,Vector2 size,int order){
            var go=Visual(name,sprite,pos,Vector2.one,Color.white,order,city);go.transform.localScale=Vector3.one;
            var sr=go.GetComponent<SpriteRenderer>();sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;sr.tileMode=SpriteTileMode.Continuous;
        }
        static void Box(string name,Vector2 pos,Vector2 size,Color color,int order){Visual(name,tile,pos,size,color,order,city);}
        static void Wall(Vector2 pos,Vector2 size){var go=new GameObject("Şehir sınırı");go.transform.SetParent(city);go.transform.position=pos;go.AddComponent<BoxCollider2D>().size=size;}
        static void Building(Vector2 pos,Vector2 size,Sprite sprite,string name){
            var go=new GameObject(name);go.transform.SetParent(city);go.transform.position=pos;go.AddComponent<BoxCollider2D>().size=size;
            Visual("Cephe",sprite,pos,size,Color.white,3,go.transform);
        }
        static void Park(Vector2 p){
            Surface("Park",grass,p,new Vector2(5.1f,2.1f),-10);
            Box("Park yolu",p,new Vector2(4.8f,.45f),C(193,180,151),-6);
            for(int i=0;i<4;i++)Visual("Park ağacı",tree,p+new Vector2(-1.8f+i*1.15f,i%2==0?.75f:-.75f),new Vector2(1.215f,1.215f),Color.white,3,city);
            Box("Bank",p+new Vector2(0,.45f),new Vector2(.85f,.22f),C(129,82,51),2);
        }
        static void BuildCity(){
            city=new GameObject("Şehir • Çınar, Merkez, Sahil").transform;
            Surface("Zemin",grass,Vector2.zero,new Vector2(64,36),-30);
            foreach(float y in CityLayout.Horizontal){Surface("Yatay kaldırım",sidewalk,new Vector2(0,y),new Vector2(64,5.4f),-20);Surface("Yatay asfalt",asphalt,new Vector2(0,y),new Vector2(64,4.6f),-18);}
            foreach(float x in CityLayout.Vertical){Surface("Dikey kaldırım",sidewalk,new Vector2(x,0),new Vector2(5.4f,36),-20);Surface("Dikey asfalt",asphalt,new Vector2(x,0),new Vector2(4.6f,36),-18);}
            var line=C(229,210,146);
            foreach(float y in CityLayout.Horizontal)for(int x=-31;x<=31;x+=2){bool cross=false;foreach(float vx in CityLayout.Vertical)if(Mathf.Abs(x-vx)<3)cross=true;if(!cross)Box("Şerit",new Vector2(x,y),new Vector2(.85f,.10f),line,-16);}
            foreach(float x in CityLayout.Vertical)for(int y=-17;y<=17;y+=2){bool cross=false;foreach(float hy in CityLayout.Horizontal)if(Mathf.Abs(y-hy)<3)cross=true;if(!cross)Box("Şerit",new Vector2(x,y),new Vector2(.10f,.85f),line,-16);}
            foreach(float x in CityLayout.Vertical)foreach(float y in CityLayout.Horizontal){
                // Kavşak kenarında zebra geçidi
                for(int j=-3;j<=3;j++){
                    Box("Yaya geçidi",new Vector2(x+j*.52f,y+2.8f),new Vector2(.28f,.56f),C(218,226,215),-15);
                    Box("Yaya geçidi",new Vector2(x+2.8f,y+j*.52f),new Vector2(.56f,.28f),C(218,226,215),-15);
                }
            }
            int n=0;
            foreach(float x in new[]{-29f,-18f,-6f,6f,18f,29f})foreach(float y in new[]{-16f,-8f,0f,8f,16f}){
                if(x==-29&&y==-16){Building(new Vector2(x,y),new Vector2(4.6f,2.15f),buildings[4],"Şipşak Kargo Dağıtım Merkezi");continue;}
                if((n++%5)==3){Park(new Vector2(x,y));continue;}
                Building(new Vector2(x,y),new Vector2(Mathf.Abs(x)>24?3.5f:4.8f,2f),buildings[n%4],n%2==0?"Apartman":"Dükkân");
                Visual("Ağaç",tree,new Vector2(x+(Mathf.Abs(x)>24?2:2.65f),y),new Vector2(1.12f,1.12f),Color.white,4,city);
            }
            Wall(new Vector2(-31.9f,0),new Vector2(.4f,36));Wall(new Vector2(31.9f,0),new Vector2(.4f,36));Wall(new Vector2(0,-17.9f),new Vector2(64,.4f));Wall(new Vector2(0,17.9f),new Vector2(64,.4f));
        }
        static GameObject RegionBarrier(int index){
            float x=CityLayout.GateX[index];
            var go=new GameObject("Kilitli mahalle sınırı • "+CityLayout.Regions[index+1]);go.transform.SetParent(city,false);
            go.transform.position=new Vector3(x,0,0);
            var collider=go.AddComponent<BoxCollider2D>();collider.size=new Vector2(.55f,36.5f);
            // Engel tek parça collider; yol boyunca görünür turuncu/gri sınır.
            Visual("Sınır çizgisi",tile,new Vector2(x,0),new Vector2(.48f,36f),C(95,69,45),7,go.transform);
            foreach(float y in CityLayout.Horizontal){
                Visual("Yol kapısı",tile,new Vector2(x,y),new Vector2(.75f,4.8f),C(61,44,40),10,go.transform);
                for(int j=-4;j<=4;j++){
                    Visual("Uyarı şeridi",tile,new Vector2(x,y+j*.51f),new Vector2(.64f,.28f),j%2==0?C(255,184,56):C(219,89,55),11,go.transform);
                }
            }
            return go;
        }
        static Transform Point(string name,Vector2 pos)=>Visual(name,marker,pos,new Vector2(1.65f,1.65f),new Color(.45f,.6f,.6f,.55f),5,city).transform;
        static GameObject Vehicle(string name,Sprite sprite,Vector2 pos,float rotation,bool npc){
            var go=new GameObject(name);go.transform.position=pos;
            Visual("Sprite",sprite,pos,new Vector2(1.82f,1.82f),Color.white,8,go.transform);
            go.transform.rotation=Quaternion.Euler(0,0,rotation);
            go.AddComponent<BoxCollider2D>().size=new Vector2(1.05f,1.65f);
            var rb=go.AddComponent<Rigidbody2D>();rb.gravityScale=0;rb.bodyType=npc?RigidbodyType2D.Kinematic:RigidbodyType2D.Dynamic;rb.interpolation=RigidbodyInterpolation2D.Interpolate;
            if(npc)go.AddComponent<TrafficCar>();return go;
        }
        static GameObject Prefab(){
            var go=Vehicle("TrafficCar V3",models[0],new Vector2(100,100),0,true);
            string path=AssetDatabase.GenerateUniqueAssetPath(Root+"/TrafficCarV34.prefab");var asset=PrefabUtility.SaveAsPrefabAsset(go,path);
            UnityEngine.Object.DestroyImmediate(go);if(!asset)throw new Exception("Trafik prefabı kaydedilemedi.");return asset;
        }
    }
}
