using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FFFF11")]
[Name("【废弃】通用玩法 设置挑战目标", 0)]
[Category("世界/玩法")]
[Description("设置需要显示挑战目标（废弃,使用【挑战目标】)")]
public class PlayableChallengeDataTarget : WorldFlowNode
{
	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("挑战目标唯一索引", 0)]
	public BBParameter<int> index;

	[Name("挑战目标显示的内容key", 0)]
	public BBParameter<string> languageKey;

	[Name("挑战目标条件", 0)]
	public BBParameter<string> conditionStr;

	[Name("挑战目标组类型", 0)]
	public BBParameter<EChallengeType> targetType;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			if (m_ChallengeData == null || m_ChallengeData.GetValue() == null)
			{
				o.Call(f);
			}
			else if (conditionStr == null)
			{
				o.Call(f);
			}
			else
			{
				m_ChallengeData.value.SetConditionData(index.GetValue(), targetType.GetValue(), conditionStr.GetValue(), languageKey.GetValue());
				o.Call(f);
			}
		});
	}
}
