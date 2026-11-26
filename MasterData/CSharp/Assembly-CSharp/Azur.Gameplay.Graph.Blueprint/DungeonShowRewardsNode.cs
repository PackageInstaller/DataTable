using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示副本奖励", 0)]
[Category("世界/副本")]
[Description("显示服务器下发的副本奖励信息")]
public class DungeonShowRewardsNode : WorldFlowNode
{
	private ValueInput<List<CommonItem>> m_RewardsInput;

	private ValueInput<string> m_Title;

	private ValueInput<string> m_Content;

	private FlowOutput m_Output;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		m_Output = AddFlowOutput("Out");
		m_RewardsInput = AddValueInput<List<CommonItem>>("Rewards");
		m_Title = AddValueInput<string>("Title");
		m_Content = AddValueInput<string>("Content");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow flow)
	{
		m_Flow = flow;
		if (m_RewardsInput.value == null || m_RewardsInput.value.Count == 0)
		{
			m_Output.Call(flow);
		}
		else
		{
			m_Output.Call(m_Flow);
		}
	}

	private void SuccessCallback()
	{
		m_Output.Call(m_Flow);
	}

	private void CancelCallback()
	{
		m_Output.Call(m_Flow);
	}
}
