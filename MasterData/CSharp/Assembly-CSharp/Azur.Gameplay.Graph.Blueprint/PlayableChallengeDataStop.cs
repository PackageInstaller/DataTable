using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FFFF11")]
[Name("【废弃】通用玩法 挑战目标停止", 0)]
[Category("世界/玩法")]
[Description("显示目标数据停止（废弃,使用【挑战目标】)")]
[Obsolete]
public class PlayableChallengeDataStop : WorldFlowNode
{
	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("强制隐藏", 0)]
	public bool forceHide;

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
				if (forceHide)
				{
					m_ChallengeData.value.Reset(needSync: true);
				}
				else
				{
					m_ChallengeData.value.Stop();
				}
				o.Call(f);
			}
		});
	}
}
