using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FFFF11")]
[Name("【废弃】通用玩法 设置玩法结果", 0)]
[Category("世界/玩法")]
[Description("设置需要显示的玩法结果（废弃,使用【挑战目标】)")]
public class PlayableChallengeSetResult : WorldFlowNode
{
	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("玩法是否胜利", 0)]
	public BBParameter<bool> m_IsWin;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (m_ChallengeData == null || m_ChallengeData.GetValue() == null)
			{
				o.Call(f);
			}
			else
			{
				m_ChallengeData.value.SetGroupStatus(m_IsWin.GetValue());
				o.Call(f);
			}
		});
	}
}
