using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers/Togglers")]
[Description("When In is called, calls On or Off depending on the current toggle state. Whenever Toggle input is called the state changes.")]
public class Toggle : FlowControlNode
{
	[Name("Start Open", 0)]
	public bool open = true;

	private bool original;

	public override string name => base.name + " " + (open ? "[ON]" : "[OFF]");

	public override void OnGraphStarted()
	{
		original = open;
	}

	public override void OnGraphStoped()
	{
		open = original;
	}

	protected override void RegisterPorts()
	{
		FlowOutput fOn = AddFlowOutput("On");
		FlowOutput fOff = AddFlowOutput("Off");
		AddFlowInput("In", (Flow f) =>
		{
			f.Call(open ? fOn : fOff);
		});
		AddFlowInput("Open", (Flow f) =>
		{
			open = true;
		});
		AddFlowInput("Close", (Flow f) =>
		{
			open = false;
		});
		AddFlowInput("Toggle", (Flow f) =>
		{
			open = !open;
		});
	}
}
