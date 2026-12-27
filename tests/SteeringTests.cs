using System;

// Stand-ins for just the game state consumed by the production selection code.
class GoPointerButton { public string description; }
class GPButtonSteeringWheel : GoPointerButton
{
    public bool sticky, clicked, locked, hasHud = true;
    public bool isActiveAndEnabled = true;
    public bool IsStickyClicked() { return sticky; }
    public bool IsCliked() { return clicked; }
    public SailInfo.RudderHUD GetComponent<T>() { return hasHud ? new SailInfo.RudderHUD() : null; }
}
namespace SailInfo { class RudderHUD { public bool isActiveAndEnabled = true; } }

class SteeringTests
{
    static int count;
    static void Expect(string expected, string actual, string scenario)
    {
        if (expected != actual) throw new Exception(scenario + ": expected '" + expected + "', got '" + actual + "'");
        count++;
    }

    static void Main()
    {
        var helm = new GPButtonSteeringWheel { sticky = true, description = "Wind 8" };
        var winch = new GoPointerButton();
        Expect("Wind 8", HelmHint.Read(null, helm, null), "sticky helm looking ahead");
        helm.description = "Wind 9";
        Expect("Wind 9", HelmHint.Read(null, helm, null), "live wind change");
        Expect(null, HelmHint.Read(winch, helm, null), "other prompt wins");
        Expect("Wind 9", HelmHint.Read(null, helm, null), "resume after prompt");
        Expect(null, HelmHint.Read(helm, helm, null), "native hover owns display");
        helm.sticky = false;
        Expect(null, HelmHint.Read(null, helm, null), "released sticky state");
        Expect(null, HelmHint.Read(null, null, null), "no helm");
        Expect(null, HelmHint.Read(null, winch, null), "sticky winch");
        helm.clicked = true;
        Expect("Wind 9", HelmHint.Read(null, null, helm), "mouse steering");
        Expect("Wind 9", HelmHint.Read(helm, null, helm), "native UI clears clicked target");
        helm.locked = true;
        Expect(null, HelmHint.Read(null, null, helm), "locked mouse steering");
        helm.locked = false;
        helm.hasHud = false;
        Expect(null, HelmHint.Read(null, null, helm), "missing SailInfo HUD");
        helm.hasHud = true;
        helm.isActiveAndEnabled = false;
        Expect(null, HelmHint.Read(null, null, helm), "disabled helm");
        Console.WriteLine("{0} steering checks passed", count);
    }
}
