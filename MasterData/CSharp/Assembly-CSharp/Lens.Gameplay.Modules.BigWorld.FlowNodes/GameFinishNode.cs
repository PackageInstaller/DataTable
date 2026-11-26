using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("结束战斗", 0)]
[Category("Functions")]
[Description("立刻结束战斗（无结果 仅用于和玩家战斗的结束）")]
public class GameFinishNode : FlowNode
{
	private FlowInput cast;

	private Flow m_flow;

	private FlowOutput finished;

	protected override void RegisterPorts()
	{
		AddFlowInput("强制结束战斗", ForceStopBattle);
	}

	private void ForceStopBattle(Flow f)
	{
		BattleManager.ForceOutBattle();
	}
}
