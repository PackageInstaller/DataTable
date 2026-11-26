using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FFFF11")]
[Name("【废弃】通用玩法 初始化挑战目标", 0)]
[Category("世界/玩法")]
[Description("显示目标数据需要初始化（废弃,使用【挑战目标】)")]
public class PlayableChallengeDataInit : WorldFlowNode
{
	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("挑战种类", 0)]
	public BBParameter<EChallengeGroupType> m_ChallengeGroupTyp = EChallengeGroupType.DungeonChallenge;

	[Name("挑战限时", 0)]
	public BBParameter<float> m_ChallengeTime = 0f;

	[Name("最后警告倒计时", 0)]
	public BBParameter<float> m_EndWarningTime = -1f;

	[Name("是否可重置", 0)]
	public BBParameter<bool> m_CanReset = false;

	private bool hasStarted;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			hasStarted = true;
			m_ChallengeData.value.Reset();
			m_ChallengeData.value.Start(m_ChallengeGroupTyp.value, (long)m_ChallengeTime.value, (long)m_EndWarningTime.value);
			if (m_CanReset.value)
			{
				m_ChallengeData.value.SetChallengeRestHandle(ResetPlayable);
			}
			o.Call(f);
		});
	}

	private void ResetPlayable()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			PlayableUnitHelper.ResetPlayableUnit(playableUnit);
		}
	}

	protected override void OnStop()
	{
		if (hasStarted)
		{
			if (m_ChallengeData.value.currentState == EChallengeState.Fail || m_ChallengeData.value.currentState == EChallengeState.Success || m_ChallengeData.value.currentState == EChallengeState.End)
			{
				m_ChallengeData.value.Reset();
			}
			else
			{
				m_ChallengeData.value.Reset(needSync: true);
			}
		}
	}
}
