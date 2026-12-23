using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

// Ruined temple, night: "The light is low" prompt appears twice (3 s in, and again later). Create / Q each time:
// a short letterboxed cutscene of the wolf bounding in, then night vision while it mauls the Dread Knight and returns.
public class WolfCompanion : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { SceneManager.sceneLoaded -= OnLoad; SceneManager.sceneLoaded += OnLoad; OnLoad(SceneManager.GetActiveScene(), LoadSceneMode.Single); }
    static void OnLoad(Scene s, LoadSceneMode m) { if (s.name == "KnightRuinedTemple" && !FindAnyObjectByType<WolfCompanion>()) new GameObject("Wolf Companion").AddComponent<WolfCompanion>(); }

    public static bool Prompting => inst && inst.promptA > 0.01f; static WolfCompanion inst; void Awake() => inst = this;
    float promptA, bars, cardA; Font serif, sans; Volume vision; bool busy;

    IEnumerator Start()
    {
        serif = Font.CreateDynamicFontFromOSFont(new[] { "Cambria", "Georgia", "Times New Roman" }, 32); sans = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial" }, 24);
        var dn = FindAnyObjectByType<DayNightToggle>();
        foreach (float at in new[] { 3f, 15f })
        {   while (Time.timeSinceLevelLoad < at || busy || GameMenu.IsOpen || KnightInput.Locked) yield return null;
            if (dn && !dn.IsNight) yield break;
            bool used = false;
            for (float t = 0f; t < 6.5f && !used; t += Time.deltaTime)
            {   promptA = Mathf.Clamp01(t * 3f) * Mathf.Clamp01((6.5f - t) * 2f);
                var kb = Keyboard.current; var gp = Gamepad.current;
                if (!GameMenu.IsOpen && ((kb != null && kb.qKey.wasPressedThisFrame) || (gp != null && gp.selectButton.wasPressedThisFrame))) used = true;
                yield return null; }
            promptA = 0f;
            if (used) yield return Summon();
        }
    }

    Vector3 Ground(Vector3 p, float fallbackY) => Physics.Raycast(p + Vector3.up * 3f, Vector3.down, out var h, 10f, ~0, QueryTriggerInteraction.Ignore) && !h.transform.GetComponentInParent<DarkKnightAI>() && !h.transform.GetComponentInParent<KnightController>() ? h.point : new Vector3(p.x, fallbackY, p.z);

    IEnumerator Summon()
    {
        var hero = CineFx.Hero(); var boss = FindAnyObjectByType<DarkKnightAI>(); var pf = Resources.Load<GameObject>("WolfCompanion"); var cam = Camera.main;
        if (!hero || !boss || !pf || !cam) yield break; busy = true;
        float y0 = hero.transform.position.y; var hp = hero.transform.position; var toBoss = boss.transform.position - hp; toBoss.y = 0f; toBoss.Normalize(); var side = Vector3.Cross(Vector3.up, toBoss);
        var wolf = Instantiate(pf, Ground(hp - toBoss * 9f + side * 2f, y0), Quaternion.LookRotation(toBoss));
        foreach (var c in wolf.GetComponentsInChildren<Collider>()) c.enabled = false;
        var an = wolf.GetComponentInChildren<Animator>();
        void Anim(string s) { if (an && an.HasState(0, Animator.StringToHash(s))) an.CrossFadeInFixedTime(s, 0.12f); }
        void Run(Vector3 to, float speed) { var d = to - wolf.transform.position; d.y = 0f; if (d.sqrMagnitude < 0.01f) return;
            wolf.transform.rotation = Quaternion.Slerp(wolf.transform.rotation, Quaternion.LookRotation(d), 12f * Time.deltaTime);
            wolf.transform.position = Ground(wolf.transform.position + d.normalized * Mathf.Min(speed * Time.deltaTime, d.magnitude), y0); }

        // entry cutscene: low tracking shot as the wolf bounds out of the dark
        var tpc = cam.GetComponent<ThirdPersonCamera>(); var cp = cam.transform.position; var cr = cam.transform.rotation; float fov0 = cam.fieldOfView;
        KnightInput.Locked = true; KnightInput.ScriptedDir = Vector3.zero; DarkKnightAI.Scripted = true; Vision(true); Anim("Running_New"); Haptics.Pulse(0.4f, 0.2f, 0.4f);
        for (float t = 0; t < 2.6f; t += Time.deltaTime)
        {   if (tpc) tpc.enabled = false; bars = Mathf.MoveTowards(bars, 1f, Time.deltaTime * 3f); cardA = Mathf.Clamp01((t - 0.4f) * 2f) * Mathf.Clamp01((2.5f - t) * 3f);
            Run(hp - side * 1.5f, 7f); var w = wolf.transform.position;
            cam.transform.position = w + side * 2.4f + wolf.transform.forward * 1.6f + Vector3.up * 0.55f; cam.transform.LookAt(w + Vector3.up * 0.55f); cam.fieldOfView = Mathf.Lerp(45f, 38f, t / 2.6f);
            yield return null; }
        cam.transform.SetPositionAndRotation(cp, cr); cam.fieldOfView = fov0; if (tpc) tpc.enabled = true; cardA = 0f;
        KnightInput.Locked = false; DarkKnightAI.Scripted = false;
        // engage: sprint to the boss, two bites
        for (float t = 0; t < 2.5f && boss; t += Time.deltaTime)
        {   bars = Mathf.MoveTowards(bars, 0f, Time.deltaTime * 2f); var d = boss.transform.position - wolf.transform.position; d.y = 0f; if (d.magnitude < 1.6f) break;
            Run(boss.transform.position, 10f); yield return null; }
        foreach (var s in new[] { "AttackL", "AttackR" })
        {   Anim(s); yield return new WaitForSeconds(0.35f);
            if (boss) boss.TakeHit(18f, boss.transform.position + Vector3.up * 1.1f, wolf.transform); Haptics.Pulse(0.6f, 0.4f, 0.15f);
            yield return new WaitForSeconds(0.45f); }
        // back into the dark
        Anim("Running_New"); var back = hero.transform.position - toBoss * 7f;
        for (float t = 0; t < 2f; t += Time.deltaTime) { Run(back, 11f); yield return null; }
        Vision(false);
        for (float t = 0; t < 0.6f; t += Time.deltaTime) { wolf.transform.localScale *= 1f - Time.deltaTime * 1.5f; yield return null; }
        Destroy(wolf); bars = 0f; busy = false;
    }

    void Vision(bool on)
    {
        if (!vision) { vision = gameObject.AddComponent<Volume>(); vision.isGlobal = true; vision.priority = 50f; var p = ScriptableObject.CreateInstance<VolumeProfile>();
            var ca = p.Add<ColorAdjustments>(true); ca.postExposure.Override(1.3f); ca.saturation.Override(-55f); ca.colorFilter.Override(new Color(0.7f, 0.95f, 1f));
            var vg = p.Add<Vignette>(true); vg.intensity.Override(0.45f); vg.color.Override(new Color(0.02f, 0.08f, 0.1f)); vision.profile = p; vision.weight = 0f; }
        StartCoroutine(Fade(on ? 1f : 0f));
    }
    IEnumerator Fade(float to) { float from = vision.weight; for (float t = 0; t < 0.5f; t += Time.deltaTime) { vision.weight = Mathf.Lerp(from, to, t / 0.5f); yield return null; } vision.weight = to; }

    void OnGUI()
    {
        if (GameMenu.IsOpen) return; float W = Screen.width, H = Screen.height;
        if (bars > 0f) { float b = H * 0.11f * bars; GUI.color = Color.black; GUI.DrawTexture(new Rect(0, 0, W, b), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, H - b, W, b), Texture2D.whiteTexture); GUI.color = Color.white; }
        var a = new GUIStyle(GUI.skin.label) { font = serif, fontSize = Mathf.RoundToInt(H * 0.034f), alignment = TextAnchor.MiddleCenter, wordWrap = false, clipping = TextClipping.Overflow };
        var b2 = new GUIStyle(a) { font = sans, fontSize = Mathf.RoundToInt(H * 0.02f) };
        if (cardA > 0.01f) { a.normal.textColor = new Color(0.75f, 0.92f, 1f, cardA); Gx.Label(new Rect(0, H * 0.8f, W, H * 0.05f), "THE GREY WOLF", a);
            b2.normal.textColor = new Color(0.9f, 0.9f, 0.93f, cardA * 0.9f); Gx.Label(new Rect(0, H * 0.845f, W, H * 0.04f), "Eyes of the night", b2); }
        if (promptA <= 0.01f) return; float y = H * 0.66f;
        GUI.color = new Color(0, 0, 0, 0.45f * promptA); GUI.DrawTexture(new Rect(W * 0.25f, y - H * 0.015f, W * 0.5f, H * 0.12f), Texture2D.whiteTexture); GUI.color = Color.white;
        a.normal.textColor = new Color(0.75f, 0.92f, 1f, promptA); Gx.Label(new Rect(0, y, W, H * 0.05f), "THE LIGHT IS LOW", a);
        b2.normal.textColor = new Color(0.92f, 0.92f, 0.95f, promptA); Gx.Label(new Rect(0, y + H * 0.05f, W, H * 0.04f), "Call your wolf companion: his night vision hunts the Dread Knight   ·   CREATE / Q", b2);
    }
}
