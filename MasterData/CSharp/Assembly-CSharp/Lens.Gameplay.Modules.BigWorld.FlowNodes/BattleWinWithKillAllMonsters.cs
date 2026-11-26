using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("回复Lua胜利(击败所有敌人)", 0)]
[Category("Functions")]
[Description("回复Lua控制胜利逻辑，击败场上所有敌人")]
public class BattleWinWithKillAllMonsters : FlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnCast);
		_out = AddFlowOutput("Out");
	}

	private void OnCast(Flow f)
	{
		ExternalManager.DispatchEvent(EExternalEventType.BattleWinWithKillAll);
		_out.Call(f);
	}
}
