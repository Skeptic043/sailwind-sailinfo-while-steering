using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

[assembly: AssemblyVersion(Plugin.Version)]
[assembly: AssemblyFileVersion(Plugin.Version)]

[BepInPlugin(Id, "SailInfo While Steering", Version)]
[BepInDependency("pr0skynesis.sailinfo")]
[HarmonyPatch(typeof(GoPointer), "LateUpdate")]
public sealed class Plugin : BaseUnityPlugin
{
    internal const string Id = "com.skeptic043.sailwind.sailinfowhilesteering";
    internal const string Version = "0.1.1";
    private static readonly FieldInfo Hint = AccessTools.Field(typeof(LookUI), "hintText");
    private static Plugin instance;
    private readonly Harmony harmony = new Harmony(Id);
    private GoPointer owner;
    private TextMesh readout;
    private ConfigEntry<int> scalePercent;
    private Vector3 originalScale;

    private void Awake()
    {
        if (Hint == null || Hint.FieldType != typeof(TextMesh))
        {
            Logger.LogWarning("Sailwind's hint text is unavailable. Steering display disabled.");
            return;
        }
        scalePercent = Config.Bind("Display", "Steering readout scale (%)", 100,
            new ConfigDescription("Changes the size of the readout while steering. Hover text stays the same size.",
                new AcceptableValueRange<int>(50, 200)));
        scalePercent.SettingChanged += (sender, args) => ApplyScale();
        instance = this;
        harmony.PatchAll(typeof(Plugin));
    }

    [HarmonyPostfix]
    private static void AfterPointer(GoPointer __instance, GoPointerButton ___pointedAtButton,
        GoPointerButton ___stickyClickedButton, GoPointerButton ___clickedButton)
    {
        if (!instance || __instance.type != GoPointer.PointerType.crosshairMouse) return;
        string text = null;
        if (Settings.hintTextEnabled && __instance.lookUI && __instance.lookUI.isActiveAndEnabled &&
            !__instance.GetHeldItem() && !GameState.inCursorMenu && !GameState.currentlyLoading &&
            !GameState.sleeping && !BoatCamera.on && Time.timeScale > 0f)
            text = HelmHint.Read(___pointedAtButton, ___stickyClickedButton, ___clickedButton);
        instance.Display(__instance, text);
    }

    private void Display(GoPointer pointer, string text)
    {
        var camera = string.IsNullOrEmpty(text) ? null : Camera.main;
        if (!camera)
        {
            Hide();
            return;
        }
        if (!readout)
        {
            // Clone only the leaf TextMesh. The game's LookUI stays at the interaction target.
            var source = Hint.GetValue(pointer.lookUI) as TextMesh;
            if (!source) return;
            readout = Instantiate(source, camera.transform, false);
            originalScale = readout.transform.localScale;
            ApplyScale();
            readout.name = "SailInfo While Steering";
            readout.transform.localRotation = Quaternion.identity;
            readout.transform.localPosition = new Vector3(0f, -0.23f, 0.9f);
        }
        else if (readout.transform.parent != camera.transform)
            readout.transform.SetParent(camera.transform, false);

        owner = pointer;
        if (readout.text != text) readout.text = text;
        if (!readout.gameObject.activeSelf) readout.gameObject.SetActive(true);
    }

    private void ApplyScale()
    {
        if (readout) readout.transform.localScale = originalScale * (scalePercent.Value / 100f);
    }

    private void Update()
    {
        if (readout && (!owner || !owner.isActiveAndEnabled)) Hide();
    }

    private void Hide()
    {
        if (readout && readout.gameObject.activeSelf) readout.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        harmony.UnpatchSelf();
        if (readout) Destroy(readout.gameObject);
        instance = null;
    }
}
