using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 检查单位碰撞类型", 0)]
[Category("世界/玩法")]
[Description("判断单位当前碰撞类型是否是指定类型")]
public class PlayableCheckColliderType : BasePlayableFlowNode
{
	private FlowOutput m_OutTrue;

	private FlowOutput m_OutFalse;

	private ValueInput<EntityHandle> m_EntityInput;

	private ValueInput<EColliderDefinitionType> m_ColliderTypeInput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_OutTrue = AddFlowOutput("True");
		m_OutFalse = AddFlowOutput("False");
		m_EntityInput = AddValueInput<EntityHandle>("Entity");
		m_ColliderTypeInput = AddValueInput<EColliderDefinitionType>("碰撞类型");
	}

	private void OnFlowInput(Flow f)
	{
		EntityHandle entityHandle = m_EntityInput.value ?? entity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			m_OutFalse.Call(f);
			return;
		}
		AliveEntity aliveEntity = entityHandle.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			m_OutFalse.Call(f);
		}
		else if (aliveEntity.data.collisionType == (int)m_ColliderTypeInput.value)
		{
			m_OutTrue.Call(f);
		}
		else
		{
			m_OutFalse.Call(f);
		}
	}
}
