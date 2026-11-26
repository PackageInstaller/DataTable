using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("肉鸽 当奖励UI完成", 0)]
[Category("世界/肉鸽")]
[Description("肉鸽 当奖励UI完成")]
public class RogueOnRewardUIComplete : WorldEventNode
{
	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueRewardUIComplete, OnComplete);
	}

	protected override void OnStop()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueRewardUIComplete, OnComplete);
	}

	private void OnComplete(ERogueEvent type, VarList args)
	{
		m_Out.Call(Flow.New);
	}
}
