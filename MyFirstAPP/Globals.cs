namespace MyFirstAPP
{ //عشان في حالةDebug  ما يستخدم ملف المضغوط و في حالة Release يستخدمMIN 
    public class Globals
    {
#if DEBUG
        public static string MIN = "";
#else
        public static string MIN = ".min";
#endif
    }
}
