using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改逻辑状态", 0)]
[Color("87ebc1")]
[Category("世界/玩法流程")]
[Description("修改指定玩法子对象的逻辑状态")]
public class ChangeLogicStateNode : BaseChangeStateNode
{
	[SerializeField]
	protected ECommonUnitStateType m_StateType;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	public LogicStateComponent LogicStateComponent => SubObject?.GetComponent<LogicStateComponent>();

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		LogicStateComponent.ChangeUnitState(m_StateType);
		flow.Call(m_FlowOutput);
	}
}
