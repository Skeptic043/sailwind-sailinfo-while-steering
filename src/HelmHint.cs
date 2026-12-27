using System.Reflection;

internal static class HelmHint
{
    private static readonly FieldInfo Locked = typeof(GPButtonSteeringWheel)
        .GetField("locked", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    internal static string Read(GoPointerButton target, GoPointerButton sticky, GoPointerButton clicked)
    {
        // The game shows hovered controls itself, except the one being clicked.
        var helm = (sticky ?? clicked) as GPButtonSteeringWheel;
        if (helm == null || !helm.isActiveAndEnabled ||
            (target != null && (target != helm || target != clicked))) return null;
        if (!(helm == sticky && helm.IsStickyClicked()) &&
            !(helm == clicked && helm.IsCliked())) return null;
        if (Locked == null || (bool)Locked.GetValue(helm)) return null;

        var hud = helm.GetComponent<SailInfo.RudderHUD>();
        return hud != null && hud.isActiveAndEnabled ? helm.description : null;
    }
}
