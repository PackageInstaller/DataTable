using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示飘字", 0)]
[Category("世界/通用/UI")]
[Description("通过Words的key显示飘字")]
public class ShowFlyMsgNode : WorldFlowNode
{
	public BBParameter<string> strKey;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			WorldAdapter.ShowFlyMsg(strKey.value, isWordsKey: true);
			o.Call(f);
		});
	}
}
