using UnityEngine;
namespace SipsakKargo.V34
{
    public static class CityLayout
    {
        public const float HalfWidth = 32f, HalfHeight = 18f;
        public static readonly float[] Horizontal = {-12,-4,4,12};
        public static readonly float[] Vertical = {-24,-12,0,12,24};
        public static readonly Vector2 Depot = new Vector2(-29,-13.65f);
        public static readonly Vector2[] Stops = {
            new Vector2(-28,-5.65f),new Vector2(-20,-13.65f),new Vector2(-27,5.65f),new Vector2(-19,13.65f),
            new Vector2(-8,-5.65f),new Vector2(5,-13.65f),new Vector2(-7,13.65f),new Vector2(7,5.65f),
            new Vector2(17,-13.65f),new Vector2(29,-5.65f),new Vector2(17,13.65f),new Vector2(29,13.65f),
            new Vector2(20,-5.65f),new Vector2(27,5.65f),new Vector2(20,5.65f),new Vector2(29,-13.65f)
        };
        public static readonly string[] Addresses = {
            "Çınar Apartmanı","Fırın Sokağı","Güneş Market","Çınar Parkı",
            "Merkez Eczanesi","Belediye Meydanı","Kitapçı","Saat Kulesi",
            "Sahil Evleri","Liman Market","Marina Parkı","Ufuk Apartmanı",
            "Deniz Apartmanı","Sahil Kafe","Yakamoz Market","Liman İş Merkezi"
        };
        public static readonly string[] Regions = {"Çınar Mahallesi","Şehir Merkezi","Sahil Mahallesi"};
        public static int Stage(int mission) => Mathf.Clamp(mission/4,0,2);
        public static readonly float[] GateX={-12f,12f};
        // Kapı etkileşim alanı açık tarafın yol kenarında: bariyerden üç birim önce.
        public static readonly Vector2[] GatePoints={new Vector2(-15f,-5.65f),new Vector2(9f,-5.65f)};
        public static float OpenRightEdge(int unlockedStage)=>unlockedStage==0?-12f:unlockedStage==1?12f:32f;
        public static Vector2 ClampVehicle(Vector2 p,int unlockedStage) => new Vector2(Mathf.Clamp(p.x,-30.7f,OpenRightEdge(unlockedStage)-1.3f),Mathf.Clamp(p.y,-16.7f,16.7f));
    }
}
