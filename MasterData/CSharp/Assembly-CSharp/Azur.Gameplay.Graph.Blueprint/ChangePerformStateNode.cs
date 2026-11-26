using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改表现状态", 0)]
[Color("87ebc1")]
[Category("世界/玩法流程")]
[Description("修改指定玩法子对象的表现状态")]
public class ChangePerformStateNode : BaseChangeStateNode
{
	[SerializeField]
	protected string m_PlayerName;

	[SerializeField]
	protected string m_StateName;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	public PerformStateComponent PerformStateComponent => SubObject?.GetComponent<PerformStateComponent>();

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		PerformStateComponent.ChangePerformState(m_PlayerName, m_StateName);
		flow.Call(m_FlowOutput);
	}
}
