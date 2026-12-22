using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quick-start scene builder. Add this component to an empty GameObject,
/// then press Play. It creates a simple 3v3 street-football prototype arena.
/// Replace the generated primitives with proper art assets as development continues.
/// </summary>
public class StreetLegendsBootstrap : MonoBehaviour
{
    public Material homeMaterial;
    public Material awayMaterial;
    public Material courtMaterial;

    private void Start()
    {
        BuildArena();
    }

    private void BuildArena()
    {
        Material home = MakeMaterial(homeMaterial, new Color(0.12f, 0.55f, 1f));
        Material away = MakeMaterial(awayMaterial, new Color(1f, 0.25f, 0.18f));
        Material court = MakeMaterial(courtMaterial, new Color(0.12f, 0.14f, 0.17f));
        Material line = MakeMaterial(null, Color.white);

        CreatePrimitive("Court", PrimitiveType.Cube, new Vector3(0, -0.35f, 0),
            new Vector3(22, 0.5f, 34), court);

        CreatePrimitive("Centre line", PrimitiveType.Cube, new Vector3(0, -0.08f, 0),
            new Vector3(21.8f, 0.03f, 0.08f), line);

        CreateWall("Left wall", new Vector3(-11.2f, 1.1f, 0), new Vector3(0.4f, 2.2f, 34));
        CreateWall("Right wall", new Vector3(11.2f, 1.1f, 0), new Vector3(0.4f, 2.2f, 34));
        CreateWall("North wall", new Vector3(0, 1.1f, 17.2f), new Vector3(22.4f, 2.2f, 0.4f));
        CreateWall("South wall", new Vector3(0, 1.1f, -17.2f), new Vector3(22.4f, 2.2f, 0.4f));

        CreateGoal("North goal", new Vector3(0, 1.2f, 16.5f), false);
        CreateGoal("South goal", new Vector3(0, 1.2f, -16.5f), true);

        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Match Ball";
        ball.tag = "Untagged";
        ball.transform.position = new Vector3(0, 0.65f, 0);
        ball.transform.localScale = Vector3.one * 0.65f;
        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.mass = 0.45f;
        rb.drag = 0.25f;
        rb.angularDrag = 0.12f;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        ball.AddComponent<FootballBall>();

        GameObject human = CreatePlayer("Home Player 1", new Vector3(-3, 0.1f, -5), home, true);
        CreatePlayer("Home Player 2", new Vector3(3, 0.1f, -8), home, false);
        CreatePlayer("Home Player 3", new Vector3(0, 0.1f, -11), home, false);
        CreatePlayer("Away Player 1", new Vector3(-3, 0.1f, 5), away, false);
        CreatePlayer("Away Player 2", new Vector3(3, 0.1f, 8), away, false);
        CreatePlayer("Away Player 3", new Vector3(0, 0.1f, 11), away, false);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 65;
        cameraObject.AddComponent<AudioListener>();
        FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
        follow.target = human.transform;

        Light sun = new GameObject("Arena Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
        RenderSettings.ambientLight = new Color(0.45f, 0.48f, 0.55f);

        MatchManager manager = gameObject.AddComponent<MatchManager>();
        manager.ball = ball.transform;
        manager.homeGoal = new Vector3(0, 0.6f, -2);
        manager.awayGoal = new Vector3(0, 0.6f, 2);

        BuildHUD(human.GetComponent<FootballPlayerController>(), ball.GetComponent<FootballBall>(), follow, manager);
    }

    private GameObject CreatePlayer(string playerName, Vector3 position, Material material, bool human)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = playerName;
        player.transform.position = position;
        player.GetComponent<Renderer>().material = material;
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.42f;
        cc.center = new Vector3(0, 0.9f, 0);
        FootballPlayerController controller = player.AddComponent<FootballPlayerController>();
        controller.isHuman = human;
        return player;
    }

    private void CreateGoal(string goalName, Vector3 position, bool homeScores)
    {
        GameObject goal = new GameObject(goalName);
        goal.transform.position = position;
        BoxCollider trigger = goal.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(5.5f, 2.4f, 1.2f);
        GoalTrigger goalTrigger = goal.AddComponent<GoalTrigger>();
        goalTrigger.homeTeamScores = homeScores;
    }

    private void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        CreatePrimitive(name, PrimitiveType.Cube, position, scale,
            MakeMaterial(null, new Color(0.055f, 0.06f, 0.08f)));
    }

    private GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        if (material != null) obj.GetComponent<Renderer>().material = material;
        return obj;
    }

    private Material MakeMaterial(Material supplied, Color fallback)
    {
        if (supplied != null) return supplied;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = fallback;
        return mat;
    }

    private void BuildHUD(FootballPlayerController player, FootballBall ball,
        FollowCamera follow, MatchManager manager)
    {
        GameObject canvasObject = new GameObject("Mobile HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        Text score = MakeText(canvasObject.transform, "Score", "0 - 0",
            new Vector2(0.5f, 0.92f), new Vector2(300, 90), 48);
        manager.scoreText = score;

        GameObject stick = new GameObject("Move Joystick");
        stick.transform.SetParent(canvasObject.transform, false);
        RectTransform stickRect = stick.AddComponent<RectTransform>();
        stickRect.anchorMin = new Vector2(0.08f, 0.08f);
        stickRect.anchorMax = new Vector2(0.08f, 0.08f);
        stickRect.sizeDelta = new Vector2(220, 220);
        Image stickImage = stick.AddComponent<Image>();
        stickImage.color = new Color(1, 1, 1, 0.22f);
        MobileJoystick joystick = stick.AddComponent<MobileJoystick>();
        joystick.player = player;

        MakeButton(canvasObject.transform, "SHOOT", new Vector2(0.88f, 0.16f),
            new Vector2(150, 100), () => ball.Shoot(player.transform));
        MakeButton(canvasObject.transform, "PASS", new Vector2(0.76f, 0.10f),
            new Vector2(130, 85), () => ball.Pass(player.transform));
        MakeButton(canvasObject.transform, "SPRINT", new Vector2(0.76f, 0.25f),
            new Vector2(130, 85), () => player.SetSprint(true),
            () => player.SetSprint(false));
        MakeButton(canvasObject.transform, "CAMERA", new Vector2(0.9f, 0.88f),
            new Vector2(150, 75), () => follow.NextMode());
    }

    private Text MakeText(Transform parent, string name, string value,
        Vector2 anchor, Vector2 size, int fontSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        Text text = obj.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return text;
    }

    private void MakeButton(Transform parent, string label, Vector2 anchor,
        Vector2 size, UnityEngine.Events.UnityAction click,
        UnityEngine.Events.UnityAction release = null)
    {
        GameObject obj = new GameObject(label);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.05f, 0.35f, 0.75f, 0.85f);
        Button button = obj.AddComponent<Button>();
        button.onClick.AddListener(click);
        if (release != null)
        {
            HoldButton hold = obj.AddComponent<HoldButton>();
            hold.onRelease = release;
        }
        Text text = MakeText(obj.transform, "Label", label, new Vector2(0.5f, 0.5f),
            size, 24);
        text.raycastTarget = false;
    }
}
