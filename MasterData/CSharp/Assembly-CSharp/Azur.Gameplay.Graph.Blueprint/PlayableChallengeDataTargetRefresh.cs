using System;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FFFF11")]
[Name("【废弃】通用玩法 刷新挑战目标数量", 0)]
[Category("世界/玩法")]
[Description("刷新需要显示挑战目标数量（废弃,使用【挑战目标】)")]
public class PlayableChallengeDataTargetRefresh<T> : WorldFlowNode where T : struct
{
	[Name("挑战目标唯一索引", 0)]
	public BBParameter<int> index;

	[Name("挑战目标数据块", 0)]
	public BBParameter<ChallengeTargetData> m_ChallengeData;

	[Name("更新数量", 0)]
	public BBParameter<T> value;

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
				m_ChallengeData.value.RefreshConditionData(index.value, value.value);
				o.Call(f);
			}
		});
	}
}
