using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检查元素属性", 0)]
[Category("世界/通用/战斗")]
[Description("检查实体身上是否有对应元素属性")]
public class EntityCheckElementalType : WorldFlowNode
{
	[Name("目标Entity", 0)]
	public EntityInput<EntityHandle> m_EntityInput;

	[Name("ElementalType", 0)]
	public ValueInput<EDamageElementalType> m_ElementalType;

	private FlowOutput m_FlowOutputTrue;

	private FlowOutput m_FlowOutputFalse;

	protected override void RegisterPorts()
	{
		AddFlowInput("Input", OnInput);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_ElementalType = AddValueInput<EDamageElementalType>("ElementalType");
		m_FlowOutputTrue = AddFlowOutput("True");
		m_FlowOutputFalse = AddFlowOutput("False");
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = m_EntityInput.value;
		if (value == null || value.entity.data == null || value.entity.data.gameplayTagContainer == null)
		{
			m_FlowOutputFalse.Call(f);
		}
		else if (!(value.entity is AliveEntity aliveEntity))
		{
			m_FlowOutputFalse.Call(f);
		}
		else if (aliveEntity.data.elementProperty.HasTargetElementType(m_ElementalType.value))
		{
			m_FlowOutputTrue.Call(f);
		}
		else
		{
			m_FlowOutputFalse.Call(f);
		}
	}
}
