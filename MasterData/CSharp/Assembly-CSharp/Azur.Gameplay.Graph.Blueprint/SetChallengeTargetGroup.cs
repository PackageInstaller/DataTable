using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【挑战目标】 设置挑战目标组", 0)]
[Category("世界/通用/挑战目标")]
[Description("设置一组挑战目标,自动更新数值,组id来自common_challenge表")]
public class SetChallengeTargetGroup : ChallengeTargetFlowNode
{
	private ValueInput<int> m_ChallengeGroupId;

	private FlowOutput m_Output;

	private bool m_HasShown;

	protected override void RegisterPorts()
	{
		AddFlowInput("开启", ShowChallengeGroup);
		m_ChallengeGroupId = AddValueInput<int>("条件组id");
		AddFlowInput("关闭", OnCloseFlow);
		m_Output = AddFlowOutput("out");
	}

	protected override void OnStop()
	{
		if (m_HasShown)
		{
			CloseChallengeGroup();
		}
	}

	private void OnCloseFlow(Flow flow)
	{
		CloseChallengeGroup();
		m_Output.Call(flow);
	}

	private void ShowChallengeGroup(Flow flow)
	{
		int value = m_ChallengeGroupId.value;
		if (value == 0)
		{
			CloseChallengeGroup();
		}
		else
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(ChallengeKey);
			m_ChallengeHandle.InitGroup(value);
			m_HasShown = true;
		}
		m_Output.Call(flow);
	}

	private void CloseChallengeGroup()
	{
		m_ChallengeHandle.CloseChallengeTarget();
		m_HasShown = false;
	}
}
