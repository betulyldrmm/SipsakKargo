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
    }
}
