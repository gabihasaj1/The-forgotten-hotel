using UnityEngine;

public class HotelGame : MonoBehaviour
{
    int clues, score;
    bool won;
    float messageUntil;
    string message = "";
    GameObject player, exit;
    Sprite square;
    Rigidbody2D body;
    Color gold = new Color(1f,.75f,.25f);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch() {
        if (FindObjectOfType<HotelGame>() == null)
            new GameObject("Hotel Game").AddComponent<HotelGame>();
    }
    void Start() {
        var tex = new Texture2D(1,1); tex.SetPixel(0,0,Color.white); tex.Apply();
        square = Sprite.Create(tex,new Rect(0,0,1,1),new Vector2(.5f,.5f),1);
        Camera cam = Camera.main;
        if (!cam) { var c = new GameObject("Main Camera"); c.tag="MainCamera"; cam=c.AddComponent<Camera>(); }
        cam.transform.position=new Vector3(0,0,-10);
        cam.orthographic=true; cam.orthographicSize=6.5f;
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.045f,.055f,.075f);
        Make("Floor",0,0,16,9,new Color(.17f,.19f,.23f),-2);
        Wall(0,4.5f,16,.25f); Wall(0,-4.5f,16,.25f);
        Wall(-8,0,.25f,9); Wall(8,0,.25f,9);
        foreach(float x in new float[]{-3,3}) { Wall(x,3,.22f,3); Wall(x,-3,.22f,3); }
        foreach(float x in new float[]{-7,-4,-2,2,4,7}) { Wall(x,1.5f,1.7f,.22f); Wall(x,-1.5f,1.7f,.22f); }
        player=Make("Player",-6,0,.56f,.56f,new Color(.25f,.75f,1f),2);
        player.AddComponent<BoxCollider2D>();
        body=player.AddComponent<Rigidbody2D>(); body.gravityScale=0; body.freezeRotation=true;
        exit=Make("Exit",7,0,.65f,1.1f,new Color(.8f,.22f,.25f),1);
        AddClue("Guest register",-6,3);
        AddClue("Room key",0,-3);
        AddClue("Secret note",6,3);
        message="Find all three clues to unlock the exit."; messageUntil=Time.time+5;
    }
    GameObject Make(string name,float x,float y,float w,float h,Color color,int order) {
        var g=new GameObject(name);
        g.transform.position=new Vector3(x,y,0); g.transform.localScale=new Vector3(w,h,1);
        var r=g.AddComponent<SpriteRenderer>(); r.sprite=square; r.color=color; r.sortingOrder=order;
        return g;
    }
    void Wall(float x,float y,float w,float h) {
        Make("Wall",x,y,w,h,new Color(.43f,.47f,.55f),0).AddComponent<BoxCollider2D>();
    }
    void AddClue(string name,float x,float y) {
        var g=Make(name,x,y,.43f,.55f,gold,1);
        collectibles.Add(g);
    }
    System.Collections.Generic.List<GameObject> collectibles=new System.Collections.Generic.List<GameObject>();
    void FixedUpdate() {
        if (!body || won) return;
        float x=Input.GetAxisRaw("Horizontal"), y=Input.GetAxisRaw("Vertical");
        body.velocity=new Vector2(x,y).normalized*4f;
    }
    void Update() {
        if (!player) return;
        if (Input.GetKeyDown(KeyCode.R)) {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name); return;
        }
        if(won) return;
        for(int i=collectibles.Count-1;i>=0;i--) {
            var g=collectibles[i];
            if(Vector2.Distance(player.transform.position,g.transform.position)<.65f) {
                clues++; score+=100; message="Collected: "+g.name; messageUntil=Time.time+3;
                collectibles.RemoveAt(i); Destroy(g);
                if(clues==3) { exit.GetComponent<SpriteRenderer>().color=new Color(.2f,.85f,.43f); message="Exit unlocked! Head to the green door."; }
            }
        }
        if(Vector2.Distance(player.transform.position,exit.transform.position)<.8f) {
            if(clues==3) { won=true; body.velocity=Vector2.zero; }
            else { message="Exit locked. Find the remaining clues."; messageUntil=Time.time+2; }
        }
    }
    void OnGUI() {
        GUIStyle title=new GUIStyle(GUI.skin.label); title.fontSize=25; title.fontStyle=FontStyle.Bold; title.normal.textColor=Color.white;
        GUIStyle info=new GUIStyle(GUI.skin.label); info.fontSize=16; info.normal.textColor=Color.white;
        GUI.Box(new Rect(12,10,365,100),"");
        GUI.Label(new Rect(25,14,340,35),"THE FORGOTTEN HOTEL",title);
        GUI.Label(new Rect(25,51,340,25),"Clues: "+clues+" / 3     Score: "+score,info);
        GUI.Label(new Rect(25,76,340,25),"WASD / arrows to move",info);
        if(Time.time<messageUntil) GUI.Label(new Rect(25,113,550,30),message,info);
        if(won) {
            float x=Screen.width/2f-180,y=Screen.height/2f-80;
            GUI.Box(new Rect(x,y,360,160),"");
            GUI.Label(new Rect(x+25,y+20,310,40),"YOU WIN! You escaped.",title);
            GUI.Label(new Rect(x+25,y+70,310,30),"All clues found! Final score: "+score,info);
            if(GUI.Button(new Rect(x+25,y+110,310,30),"Play again")) UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
