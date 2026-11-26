using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("FFD700")]
[Name("分数转换奖励档位", 0)]
[Category("世界/通用/工具/集合")]
[Description("根据玩法分数和宝箱阶段值列表，计算达到的奖励档位等级（0表示未达到任何档位）")]
public class SwitchScoreToRewardTierNode : WorldFlowNode
{
	[Name("宝箱阶段值列表", 0)]
	public BBParameter<List<int>> chestCounts;

	private int m_RewardTier;

	private ValueInput<int> m_score;

	private FlowOutput m_Out;

	public override string name => "分数转换奖励档位";

	protected override void RegisterPorts()
	{
		AddFlowInput("执行", OnExecute);
		m_Out = AddFlowOutput("完成");
		m_score = AddValueInput<int>("分数");
		AddValueOutput("奖励档位", () => m_RewardTier);
	}

	private void OnExecute(Flow flow)
	{
		m_RewardTier = 0;
		int num = m_score?.value ?? 0;
		List<int> list = chestCounts?.value;
		if (list == null || list.Count == 0)
		{
			m_Out.Call(flow);
			return;
		}
		for (int i = 0; i < list.Count && num >= list.get_Item(i); i++)
		{
			m_RewardTier = i + 1;
		}
		m_Out.Call(flow);
	}
}
