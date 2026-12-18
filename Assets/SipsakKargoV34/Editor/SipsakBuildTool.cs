using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace SipsakKargo.V34
{
    // Tek tıkla Build Settings düzeltme ve Windows (.exe) çıktısı alma.
    public static class SipsakBuildTool
    {
        static readonly string[] Scenes={"Assets/Scenes/MainMenu.unity","Assets/Scenes/SipsakKargo_Game.unity"};
        const string OutDir="Builds/Windows";
        const string Exe=OutDir+"/SipsakKargo.exe";

        [MenuItem("Şipşak Kargo/1 - Build Ayarlarını Düzelt",false,1)]
        public static void FixBuildSettings(){
            foreach(var s in Scenes)if(!File.Exists(s)){EditorUtility.DisplayDialog("Şipşak Kargo","Sahne bulunamadı:\n"+s,"Tamam");return;}
            EditorBuildSettings.scenes=Scenes.Select(s=>new EditorBuildSettingsScene(s,true)).ToArray();
            PlayerSettings.productName="Sipsak Kargo";
            PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.resizableWindow=true;
            AssetDatabase.SaveAssets();
            Debug.Log("Şipşak Kargo: Build Settings ayarlandı (MainMenu + SipsakKargo_Game).");
        }

        [MenuItem("Şipşak Kargo/2 - Windows Build Al (.exe)",false,2)]
        public static void BuildWindows(){
            if(EditorApplication.isPlayingOrWillChangePlaymode){EditorUtility.DisplayDialog("Şipşak Kargo","Önce Play modunu durdur.","Tamam");return;}
            FixBuildSettings();
            Directory.CreateDirectory(OutDir);
            var options=new BuildPlayerOptions{scenes=Scenes,locationPathName=Exe,target=BuildTarget.StandaloneWindows64,targetGroup=BuildTargetGroup.Standalone,options=BuildOptions.None};
            BuildReport report=BuildPipeline.BuildPlayer(options);
            var sum=report.summary;
            if(sum.result==BuildResult.Succeeded){
                EditorUtility.DisplayDialog("Şipşak Kargo",$"Build tamamlandı!\n{Path.GetFullPath(Exe)}\nBoyut: {sum.totalSize/1048576f:0.0} MB","Klasörü aç");
                EditorUtility.RevealInFinder(Path.GetFullPath(Exe));
            } else {
                EditorUtility.DisplayDialog("Şipşak Kargo","Build başarısız: "+sum.result+"\nConsole'daki ilk kırmızı hatayı kontrol et.\n(Windows Build Support modülü Unity Hub'dan kurulu olmalı.)","Tamam");
            }
        }
            const string WebGLDir="Builds/WebGL";

        // itch.io için tarayıcı (WebGL) çıktısı. Sıkıştırma kapalı: itch.io'da ek sunucu ayarı gerektirmez.
        [MenuItem("Şipşak Kargo/3 - WebGL Build Al (itch.io)",false,3)]
        public static void BuildWebGL(){
            if(EditorApplication.isPlayingOrWillChangePlaymode){EditorUtility.DisplayDialog("Şipşak Kargo","Önce Play modunu durdur.","Tamam");return;}
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL)){
                EditorUtility.DisplayDialog("Şipşak Kargo","WebGL Build Support modülü kurulu değil.\nUnity Hub > Installs > Unity 6000.6.12f1 > Add modules > WebGL Build Support kur, sonra tekrar dene.","Tamam");return;
            }
            FixBuildSettings();
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback=false;
            PlayerSettings.defaultWebScreenWidth=1280;PlayerSettings.defaultWebScreenHeight=720;
            PlayerSettings.runInBackground=true;
            Directory.CreateDirectory(WebGLDir);
            var options=new BuildPlayerOptions{scenes=Scenes,locationPathName=WebGLDir,target=BuildTarget.WebGL,targetGroup=BuildTargetGroup.WebGL,options=BuildOptions.None};
            BuildReport report=BuildPipeline.BuildPlayer(options);
            var sum=report.summary;
            if(sum.result==BuildResult.Succeeded){
                EditorUtility.DisplayDialog("Şipşak Kargo",$"WebGL build tamamlandı!\n{Path.GetFullPath(WebGLDir)}\n\nitch.io için: bu klasörün İÇİNDEKİ dosyaları (index.html, Build, TemplateData) seçip zip'le. Zip'i itch.io'ya yükle ve 'This file will be played in the browser' kutusunu işaretle.","Klasörü aç");
                EditorUtility.RevealInFinder(Path.GetFullPath(WebGLDir+"/index.html"));
            } else {
                EditorUtility.DisplayDialog("Şipşak Kargo","WebGL build başarısız: "+sum.result+"\nConsole'daki ilk kırmızı hatayı kontrol et.","Tamam");
            }
        }
    }
}
