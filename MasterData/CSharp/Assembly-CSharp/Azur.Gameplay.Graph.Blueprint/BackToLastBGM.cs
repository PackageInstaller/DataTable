using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("回到上一个bgm", 0)]
[Category("世界/通用/表现")]
[Description("回到上一个bgm")]
public class BackToLastBGM : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		_out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		AudioManager.BackToLast();
		_out.Call(f);
	}
}
