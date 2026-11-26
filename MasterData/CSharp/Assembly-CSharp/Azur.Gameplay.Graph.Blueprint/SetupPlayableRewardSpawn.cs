using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法奖励爆出表现配置", 0)]
[Category("世界/玩法")]
[Description("玩法奖励爆出表现定制化配置")]
public class SetupPlayableRewardSpawn : WorldFlowNode
{
	[Name("奖励爆出时长", 0)]
	public BBParameter<float> duration = 3f;

	[Name("奖励爆出曲线Id", 0)]
	public BBParameter<int> curveId = 1;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		DoWork();
		m_FlowOutput.Call(flow);
	}

	private void DoWork()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			RewardPresentationComponent component = playableUnit.GetComponent<RewardPresentationComponent>();
			if (component != null)
			{
				component.SetRewardSpawnDuration(duration.value);
				component.UpdateRewardCurveId(curveId.value);
			}
		}
	}
}
