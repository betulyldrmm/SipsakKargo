using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif
namespace SipsakKargo.V34
{
    // Ayrı ana menü sahnesi: Oyuna Başla, Nasıl Oynanır, Çıkış ve en yüksek puan.
    public class MainMenu:MonoBehaviour
    {
        public Sprite logo,carA,carB,carC,coinIcon;
        public AudioClip music;
        Font font;
        RectTransform help,main;
        RectTransform[] movers;
        float[] moverSpeed;
        readonly Color ink=new Color32(12,27,36,255),panel=new Color32(24,43,54,255),white=new Color32(238,245,239,255),muted=new Color32(167,193,195,255),mint=new Color32(74,220,180,255),gold=new Color32(255,206,100,255),road=new Color32(52,60,66,255);

        void Awake(){Time.timeScale=1;}
        void Start(){
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if(music){var a=gameObject.AddComponent<AudioSource>();a.clip=music;a.loop=true;a.volume=.2f;a.Play();}
            var obj=new GameObject("Menü Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            obj.transform.SetParent(transform,false);
            obj.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=obj.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            if(!FindAnyObjectByType<EventSystem>()){
                var es=new GameObject("EventSystem",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            var root=(RectTransform)obj.transform;
            Fill(Rect("Arka plan",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero),new Color32(17,35,42,255));
            BuildStreet(root);

            main=Rect("Ana panel",root,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-300,-210),new Vector2(300,280));
            Fill(main,panel);
            Fill(Rect("Accent",main,new Vector2(0,1),Vector2.one,new Vector2(0,-6),Vector2.zero),mint);
            var img=Fill(Rect("Logo",main,new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(-48,-118),new Vector2(48,-22)),Color.white);img.sprite=logo;img.preserveAspect=true;
            Label(main,"ŞEHİR İÇİ KARGO TESLİMATI",16,mint,new Vector2(0,1),Vector2.one,new Vector2(10,-148),new Vector2(-10,-122));
            var title=Label(main,"ŞİPŞAK KARGO",46,white,new Vector2(0,1),Vector2.one,new Vector2(10,-206),new Vector2(-10,-148));title.fontStyle=FontStyle.Bold;
            int best=GameManager.BestScore;
            Label(main,best>0?$"En yüksek puan: {best}":"Henüz rekor yok — ilk teslimatını yap!",18,gold,new Vector2(0,1),Vector2.one,new Vector2(10,-240),new Vector2(-10,-212));
            MakeButton(main,"OYUNA BAŞLA  (Enter)",mint,ink,new Vector2(-190,170),new Vector2(190,225)).onClick.AddListener(Play);
            MakeButton(main,"NASIL OYNANIR",new Color32(57,78,91,255),white,new Vector2(-190,104),new Vector2(190,156)).onClick.AddListener(()=>ShowHelp(true));
            var quit=MakeButton(main,"ÇIKIŞ",new Color32(57,78,91,255),white,new Vector2(-190,38),new Vector2(190,90));quit.onClick.AddListener(Quit);
#if UNITY_WEBGL && !UNITY_EDITOR
            quit.gameObject.SetActive(false); // Tarayıcıda (itch.io) uygulamadan çıkılamaz.
#endif
            Label(main,"Betül Yıldırım  •  Mukadder Bölükbaşı — Kırklareli Üniversitesi\nGörsel/ses: Kenney.nl (CC0) • Müzik: Pixabay • Motor/çarpışma: Freesound (lhermanns, kevp888)",13,muted,Vector2.zero,new Vector2(1,0),new Vector2(10,2),new Vector2(-10,34));

            help=Rect("Nasıl oynanır",root,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-380,-260),new Vector2(380,270));
            Fill(help,panel);
            Fill(Rect("Accent",help,new Vector2(0,1),Vector2.one,new Vector2(0,-6),Vector2.zero),gold);
            var ht=Label(help,"NASIL OYNANIR",34,white,new Vector2(0,1),Vector2.one,new Vector2(10,-70),new Vector2(-10,-16));ht.fontStyle=FontStyle.Bold;
            var body=Label(help,
                "AMAÇ\n"+
                "Kargo sürücüsü olarak Şipşak Kargo dağıtım merkezinden aldığın paketleri şehirdeki adreslere zamanında ve mümkün olduğunca hasarsız ulaştır.\n\n"+
                "OYNANIŞ\n"+
                "• Kargo merkezinde dur, E ile görev panosunu aç: hedef mesafe, süre sınırı ve ödülü gör, görevi kabul et.\n"+
                "• Mini haritayı ve aracın etrafındaki yön okunu takip et.\n"+
                "• Trafik araçlarına ve binalara çarpma; çarpışmalar paketi hasarlar ve ödülü azaltır.\n"+
                "• Hedef teslimat alanında aracını durdur ve E ile paketi teslim et.\n"+
                "• Ödül; kalan süre, paket sağlığı ve çarpışma sayısına göre hesaplanır.\n"+
                "• Süre biterse görev başarısız olur; görevi depodan tekrar alabilirsin.\n"+
                "• KAZANMA: 16 teslimatın hepsini tamamla.  KAYBETME: 3 görev başarısız olursa kovulursun.\n"+
                "• Görevler tamamlandıkça daha uzak mahalleler ve yoğun trafikli rotalar açılır.\n\n"+
                "KONTROLLER\n"+
                "W / ↑ : Gaz     S / ↓ : Fren / Geri vites     A D / ← → : Direksiyon\n"+
                "SPACE : Ani fren     E : Kargo al / teslim et     ESC : Duraklatma menüsü",
                17,white,Vector2.zero,Vector2.one,new Vector2(40,80),new Vector2(-40,-80));
            body.alignment=TextAnchor.UpperLeft;
            MakeButton(help,"GERİ  (Esc)",mint,ink,new Vector2(-140,18),new Vector2(140,66)).onClick.AddListener(()=>ShowHelp(false));
            ShowHelp(false);
        }
        void BuildStreet(RectTransform root){
            // Menü arka planında akan küçük bir şehir yolu.
            var street=Rect("Yol",root,new Vector2(0,0),new Vector2(1,0),new Vector2(0,30),new Vector2(0,150));Fill(street,road);
            for(int i=0;i<16;i++){float u=i/16f;Fill(Rect("Şerit",street,new Vector2(u+.01f,.48f),new Vector2(u+.045f,.52f),Vector2.zero,Vector2.zero),new Color32(229,210,146,255));}
            var top=Rect("Yol üst",root,new Vector2(0,1),new Vector2(1,1),new Vector2(0,-120),new Vector2(0,-10));Fill(top,road);
            var sprites=new[]{logo,carA,carB,carC,carA};
            movers=new RectTransform[sprites.Length];moverSpeed=new float[sprites.Length];
            for(int i=0;i<sprites.Length;i++){
                bool lower=i%2==0;var parent=lower?street:top;
                // Kenney Pixel Vehicle Pack araçları yandan çizilmiştir (sağa bakar); sola gidenler aynalanır.
                var r=Rect("Araç",parent,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(-40,-26),new Vector2(40,26));
                var im=Fill(r,Color.white);im.sprite=sprites[i];im.preserveAspect=true;
                r.localScale=new Vector3(lower?1:-1,1,1);
                r.anchoredPosition=new Vector2(Random.Range(0,1280f),lower?-14:14);
                movers[i]=r;moverSpeed[i]=(lower?1:-1)*Random.Range(110f,190f);
            }
        }
        void Update(){
            if(movers!=null){
                float w=((RectTransform)movers[0].parent).rect.width+120;
                for(int i=0;i<movers.Length;i++){
                    var p=movers[i].anchoredPosition;p.x+=moverSpeed[i]*Time.deltaTime;
                    if(p.x>w-60)p.x=-60;if(p.x<-60)p.x=w-60;movers[i].anchoredPosition=p;
                }
            }
#if ENABLE_INPUT_SYSTEM
            var k=Keyboard.current;if(k==null)return;
            bool enter=k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame,esc=k.escapeKey.wasPressedThisFrame;
#else
            bool enter=Input.GetKeyDown(KeyCode.Return),esc=Input.GetKeyDown(KeyCode.Escape);
#endif
            if(help&&help.gameObject.activeSelf){if(esc||enter)ShowHelp(false);}
            else if(enter)Play();
        }
        void ShowHelp(bool show){help.gameObject.SetActive(show);main.gameObject.SetActive(!show);}
        void Play(){GameManager.StartImmediately=true;SceneManager.LoadScene(GameManager.GameScene);}
        void Quit(){
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        RectTransform Rect(string name,RectTransform parent,Vector2 a,Vector2 b,Vector2 lo,Vector2 hi){
            var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=a;r.anchorMax=b;r.offsetMin=lo;r.offsetMax=hi;return r;
        }
        Image Fill(RectTransform r,Color c){var img=r.gameObject.AddComponent<Image>();img.color=c;img.raycastTarget=false;return img;}
        Text Label(RectTransform p,string text,int size,Color color,Vector2 a,Vector2 b,Vector2 lo,Vector2 hi){
            var t=Rect("Metin",p,a,b,lo,hi).gameObject.AddComponent<Text>();t.font=font;t.text=text;t.fontSize=size;t.color=color;t.alignment=TextAnchor.MiddleCenter;
            t.raycastTarget=false;t.resizeTextForBestFit=true;t.resizeTextMinSize=11;t.resizeTextMaxSize=size;return t;
        }
        Button MakeButton(RectTransform p,string text,Color bg,Color fg,Vector2 lo,Vector2 hi){
            var r=Rect(text,p,new Vector2(.5f,0),new Vector2(.5f,0),lo,hi);var img=Fill(r,bg);img.raycastTarget=true;
            var b=r.gameObject.AddComponent<Button>();b.targetGraphic=img;
            var l=Label(r,text,22,fg,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);l.fontStyle=FontStyle.Bold;return b;
        }
    }
}
