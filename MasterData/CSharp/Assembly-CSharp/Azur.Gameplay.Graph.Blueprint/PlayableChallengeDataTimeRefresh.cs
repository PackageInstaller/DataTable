using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FFFF11")]
[Name("【废弃】通用玩法 挑战时间刷新", 0)]
[Category("世界/玩法")]
[Description("挑战时间刷新（废弃,使用【挑战目标】)")]
public class PlayableChallengeDataTimeRefresh : WorldFlowNode
{
	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("剩余时间", 0)]
	public ValueInput<float> leftTime;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		leftTime = AddValueInput<float>("剩余时间");
	}

	private void OnInput(Flow f)
	{
		if (m_ChallengeData != null && m_ChallengeData.value != null)
		{
			float value = leftTime.value;
			m_ChallengeData.value.SetLeftTime((long)value);
			m_ChallengeData.value.RefreshStatusToRunning();
		}
	}
}
