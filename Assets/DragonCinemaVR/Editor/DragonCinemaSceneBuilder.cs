using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using System.IO;
using DragonCinemaVR;

namespace DragonCinemaVR.Editor
{
    public static class DragonCinemaSceneBuilder
    {
        const string Root = "Assets/DragonCinemaVR/Scenes/";
        [MenuItem("Tools/Dragon Cinema VR/Generate Scenes")]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(Root);
            BuildMenu();
            BuildCinema(false);
            BuildCinema(true);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Dragon Cinema VR scenes generated.");
        }

        static Material Mat(string name, Color color, float metallic = 0f)
        {
            var shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var mat = new Material(shader) { name = name, color = color };
            mat.SetFloat("_Metallic", metallic);
            return mat;
        }

        static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(parent); go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static void CameraRig(Vector3 pos, Vector3 lookAt)
        {
            var camGo = new GameObject("Player Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = pos;
            camGo.transform.LookAt(lookAt);
            camGo.AddComponent<Camera>().nearClipPlane = .05f;
            camGo.AddComponent<AudioListener>();
        }

        static void AddButton(Canvas canvas, string label, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(canvas.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(340, 82); rt.anchoredPosition = position;
            go.GetComponent<Image>().color = new Color(.28f,.035f,.055f,.96f);
            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var t = textGo.GetComponent<Text>(); t.text = label; t.alignment = TextAnchor.MiddleCenter;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = 27; t.color = Color.white;
            t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
            t.rectTransform.offsetMin = Vector2.zero; t.rectTransform.offsetMax = Vector2.zero;
            go.GetComponent<Button>().onClick.AddListener(action);
        }

        static Canvas MakeCanvas(string name, Vector3 pos, Vector3 euler, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace;
            go.transform.position = pos; go.transform.eulerAngles = euler;
            var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = size; rt.localScale = Vector3.one * .0015f;
            return c;
        }

        static void BuildMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CameraRig(new Vector3(0,1.65f,-3.8f), new Vector3(0,1.5f,0));
            var dark = Mat("Dragon Charcoal", new Color(.025f,.025f,.035f));
            var red = Mat("Dragon Cinema Red", new Color(.42f,.025f,.055f));
            var gold = Mat("Dragon Gold", new Color(.85f,.58f,.2f), .55f);
            Cube("Lobby Floor", new Vector3(0,-.15f,0), new Vector3(16,.3f,12), dark);
            Cube("Back Wall", new Vector3(0,3,5), new Vector3(16,6,.3f), dark);
            Cube("Gold Feature Panel", new Vector3(0,2.5f,4.78f), new Vector3(5,2.2f,.08f), gold);
            Cube("Red Accent", new Vector3(0,1.8f,4.7f), new Vector3(4.7f,.12f,.06f), red);

            var canvas = MakeCanvas("Dragon Cinema Main Menu", new Vector3(0,2.4f,2.2f), Vector3.zero, new Vector2(900,600));
            var panel = new GameObject("Menu Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvas.transform,false);
            var pr=panel.GetComponent<RectTransform>(); pr.sizeDelta=new Vector2(900,600);
            panel.GetComponent<Image>().color=new Color(.035f,.025f,.04f,.94f);
            var titleGo=new GameObject("Title",typeof(RectTransform),typeof(Text)); titleGo.transform.SetParent(panel.transform,false);
            var title=titleGo.GetComponent<Text>(); title.text="DRAGON CINEMA VR"; title.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); title.fontSize=64; title.fontStyle=FontStyle.Bold; title.alignment=TextAnchor.MiddleCenter; title.color=new Color(1,.78f,.38f);
            var tr=title.rectTransform; tr.anchorMin=new Vector2(0, .68f); tr.anchorMax=new Vector2(1,.98f); tr.offsetMin=tr.offsetMax=Vector2.zero;
            var app = new GameObject("Dragon Cinema App").AddComponent<DragonCinemaApp>();
            AddButton(canvas,"AUGMENTED REALITY CINEMA",new Vector2(0,110),app.OpenAR);
            AddButton(canvas,"VIRTUAL CINEMA",new Vector2(0,-5),app.OpenVirtualCinema);
            AddButton(canvas,"EXIT",new Vector2(0,-120),app.Quit);
            EditorSceneManager.SaveScene(scene, Root+"MainMenu.unity");
        }

        static void BuildCinema(bool ar)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CameraRig(new Vector3(0,1.65f,-3.8f), new Vector3(0,1.5f,2));
            var floor=Mat("Auditorium Carpet",new Color(.045f,.025f,.035f));
            var wall=Mat("Acoustic Walls",new Color(.018f,.018f,.025f));
            var seat=Mat("Plush Red Seats",new Color(.38f,.018f,.045f));
            var gold=Mat("Warm Brass",new Color(.8f,.52f,.18f),.65f);
            var screenMat=Mat("Cinema Screen",new Color(.012f,.014f,.02f));
            Cube("Floor",new Vector3(0,-.2f,3),new Vector3(18,.4f,20),floor);
            if(!ar)
            {
                Cube("Rear Wall",new Vector3(0,4,12),new Vector3(18,8,.4f),wall);
                Cube("Left Wall",new Vector3(-9,4,3),new Vector3(.4f,8,18),wall);
                Cube("Right Wall",new Vector3(9,4,3),new Vector3(.4f,8,18),wall);
                Cube("Ceiling",new Vector3(0,8,3),new Vector3(18,.3f,18),wall);
                Cube("Screen Frame",new Vector3(0,4.1f,9),new Vector3(10.8f,6.2f,.35f),gold);
            }
            var screen=Cube("Giant Movie Screen",new Vector3(0,4.1f,8.78f),new Vector3(10.4f,5.85f,.12f),screenMat);
            screen.AddComponent<VideoPlayer>().playOnAwake=false;
            for(int row=0;row<4;row++)
                for(int col=0;col<7;col++)
                {
                    float x=(col-3)*1.35f, z=row*1.55f+.5f;
                    Cube("Cinema Seat Base",new Vector3(x,.55f,z),new Vector3(1.08f,.45f,.85f),seat);
                    Cube("Cinema Seat Back",new Vector3(x,1.15f,z+.34f),new Vector3(1.08f,1.05f,.32f),seat);
                    Cube("Cinema Armrest L",new Vector3(x-.57f,.8f,z),new Vector3(.12f,.5f,.85f),gold);
                    Cube("Cinema Armrest R",new Vector3(x+.57f,.8f,z),new Vector3(.12f,.5f,.85f),gold);
                }
            for(int i=-4;i<=4;i+=2)
            {
                var lightGo=new GameObject("Warm Aisle Light"); lightGo.transform.position=new Vector3(i,.22f,1.2f);
                var light=lightGo.AddComponent<Light>(); light.type=LightType.Point; light.range=2.2f; light.intensity=.35f; light.color=new Color(1,.55f,.25f);
            }
            if(ar)
            {
                var notice=Cube("Passthrough Setup Notice",new Vector3(0,1.8f,2.5f),new Vector3(2.8f,.8f,.04f),gold);
                var adapter=new GameObject("Meta Passthrough Adapter").AddComponent<PassthroughAdapter>();
                // Assign the Meta XR SDK passthrough layer here after importing the SDK.
                var controls=MakeCanvas("AR Screen Controls",new Vector3(0,1.2f,1.8f),Vector3.zero,new Vector2(500,120));
                AddButton(controls,"RE-CENTER",new Vector2(0,0),()=>{});
            }
            var menuCanvas=MakeCanvas("Cinema Navigation",new Vector3(0,1.2f,-1.5f),Vector3.zero,new Vector2(400,100));
            var app=FindObjectOfType<DragonCinemaApp>();
            if(app==null) app=new GameObject("Dragon Cinema App").AddComponent<DragonCinemaApp>();
            AddButton(menuCanvas,"BACK TO LOBBY",new Vector2(0,0),app.OpenMenu);
            EditorSceneManager.SaveScene(scene,Root+(ar?"ARCinema.unity":"VirtualCinema.unity"));
        }
    }
}
