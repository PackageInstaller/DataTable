using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检查GameplayTag", 0)]
[Category("世界/通用/entity")]
[Description("检查实体是否拥有指定的GameplayTag")]
public class EntityCheckGameplayTag : WorldFlowNode
{
	[Name("目标Entity", 0)]
	public EntityInput<EntityHandle> m_entityInput;

	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_entityIdList;

	[Name("GameplayTag", 0)]
	public ValueInput<GameplayTag> m_gameplayTag;

	private FlowOutput m_flowOutputTrue;

	private FlowOutput m_flowOutputFalse;

	private FlowOutput m_FlowOutputAllFalse;

	protected override void RegisterPorts()
	{
		AddFlowInput("Input", OnInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_entityIdList = AddValueInput<List<int>>("EntityID列表");
		m_gameplayTag = AddValueInput<GameplayTag>("GameplayTag");
		m_flowOutputTrue = AddFlowOutput("True");
		m_flowOutputFalse = AddFlowOutput("False");
		m_FlowOutputAllFalse = AddFlowOutput("AllFalse");
	}

	private void OnInput(Flow f)
	{
		if (m_gameplayTag.value.IsEmpty())
		{
			m_flowOutputFalse.Call(f);
			return;
		}
		bool flag = false;
		if ((m_entityIdList.value != null && m_entityIdList.value.Count != 0) ? CheckEntityList() : CheckSingleEntity())
		{
			m_flowOutputTrue.Call(f);
		}
		else
		{
			m_flowOutputFalse.Call(f);
		}
		if (CheckAllEntity().allFalse)
		{
			m_FlowOutputAllFalse.Call(f);
		}
	}

	private bool CheckSingleEntity()
	{
		EntityHandle value = m_entityInput.value;
		if (value == null || value.entity.data == null || value.entity.data.gameplayTagContainer == null)
		{
			return false;
		}
		return value.entity.data.gameplayTagContainer.HasTag(m_gameplayTag.value);
	}

	private bool CheckEntityList()
	{
		List<int> value = m_entityIdList.value;
		if (value == null || value.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity.data != null && entityHandle.entity.data.gameplayTagContainer != null && !entityHandle.entity.data.gameplayTagContainer.HasTag(m_gameplayTag.value))
			{
				return false;
			}
		}
		return true;
	}

	private (bool anyTrue, bool anyFalse, bool allTrue, bool allFalse) CheckAllEntity()
	{
		bool item = false;
		bool item2 = false;
		bool item3 = true;
		bool item4 = true;
		List<int> value = m_entityIdList.value;
		if (value == null || value.Count == 0)
		{
			return (anyTrue: false, anyFalse: true, allTrue: false, allFalse: true);
		}
		for (int i = 0; i < value.Count; i++)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity.data != null && entityHandle.entity.data.gameplayTagContainer != null)
			{
				if (entityHandle.entity.data.gameplayTagContainer.HasTag(m_gameplayTag.value))
				{
					item = true;
					item4 = false;
				}
				else
				{
					item2 = true;
					item3 = false;
				}
			}
		}
		return (anyTrue: item, anyFalse: item2, allTrue: item3, allFalse: item4);
	}
}
