using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("传送玩家到目标点", 0)]
[Color("f37669")]
[Category("世界/玩法流程")]
[Description("传送玩家到目标点")]
public class TransferPlayerNode : BasePlayableFlowNode
{
	[SerializeField]
	protected int m_TargetObjectIndex;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableObject playableObject = Playable?.FindPlayableObject(m_TargetObjectIndex);
		if (playableObject != null && EntityManager.ControllingEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.SafeSetPosition(playableObject.GetWorldPosition());
		}
		m_FlowOutput.Call(flow);
	}
}
