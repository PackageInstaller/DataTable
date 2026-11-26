using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("绑定玩法子对象", 0)]
[Color("93FB7A")]
[Category("世界/玩法流程")]
[Description("绑定玩法子对象到别的子对象的节点下")]
public class BindPlayableObjectNode : BaseChangeStateNode
{
	[SerializeField]
	protected int m_TargetObjectIndex;

	[SerializeField]
	protected string m_TargetBindPointName;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	public BindObjectComponent BindObjectComponent => SubObject?.GetComponent<BindObjectComponent>();

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		BindObjectComponent.BindObject2Point(m_TargetObjectIndex, m_TargetBindPointName);
		flow.Call(m_FlowOutput);
	}
}
