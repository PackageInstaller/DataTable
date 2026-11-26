using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("重置随机事件目标选择", 0)]
[Category("世界/随机事件")]
[Description("重置随机事件目标选择")]
public class ResetRandomEvt : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddFlowInput("Restart", OnRestart);
	}

	private void OnRestart(Flow f)
	{
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		AzurWorld.RandomEvtMgr.ResetRandomEventEntitySelect(blackBoardValue);
	}
}
