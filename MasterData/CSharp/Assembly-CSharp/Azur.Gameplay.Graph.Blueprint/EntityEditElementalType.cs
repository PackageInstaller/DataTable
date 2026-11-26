using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改元素属性", 0)]
[Category("世界/通用/战斗")]
[Description("修改实体身上的元素属性")]
public class EntityEditElementalType : WorldFlowNode
{
	[Name("目标Entity", 0)]
	public EntityInput<EntityHandle> m_EntityInput;

	[Name("ElementalType", 0)]
	public ValueInput<EDamageElementalType> m_ElementalType;

	[Name("ElementalType(Int)", 0)]
	public ValueInput<int> m_ElementalTypeInt;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置", OnSetInput);
		AddFlowInput("添加", OnAddInput);
		AddFlowInput("清理", OnClearInput);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_ElementalType = AddValueInput<EDamageElementalType>("ElementalType");
		m_ElementalTypeInt = AddValueInput<int>("ElementalType(Int)");
	}

	private int GetElementType()
	{
		if (m_ElementalType.value > EDamageElementalType.None)
		{
			return (int)m_ElementalType.value;
		}
		return m_ElementalTypeInt.value;
	}

	private void OnSetInput(Flow f)
	{
		EntityHandle value = m_EntityInput.value;
		if (value != null && value.entity.data != null && value.entity is AliveEntity aliveEntity)
		{
			aliveEntity.data.elementProperty.ClearElementType();
			aliveEntity.data.elementProperty.SetElementType(GetElementType());
		}
	}

	private void OnAddInput(Flow f)
	{
		EntityHandle value = m_EntityInput.value;
		if (value != null && value.entity.data != null && value.entity is AliveEntity aliveEntity)
		{
			aliveEntity.data.elementProperty.SetElementType(GetElementType());
		}
	}

	private void OnClearInput(Flow f)
	{
		EntityHandle value = m_EntityInput.value;
		if (value != null && value.entity.data != null && value.entity is AliveEntity aliveEntity)
		{
			aliveEntity.data.elementProperty.ClearElementType();
		}
	}
}
