using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改GameplayTag", 0)]
[Category("世界/通用/entity")]
[Description("给实体添加/删除GameplayTag")]
public class EntityEditGameplayTag : WorldFlowNode
{
	[Name("目标Entity", 0)]
	public EntityInput<EntityHandle> m_entityInput;

	[Name("GameplayTag", 0)]
	public ValueInput<GameplayTag> m_gameplayTag;

	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	protected override void RegisterPorts()
	{
		AddFlowInput("Add", OnAddInput);
		AddFlowInput("Remove", OnRemoveInput);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_gameplayTag = AddValueInput<GameplayTag>("GameplayTag");
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
	}

	private void OnAddInput(Flow f)
	{
		if (m_gameplayTag.value.IsEmpty())
		{
			return;
		}
		EntityHandle value = m_entityInput.value;
		if (value == null || value.entity == null || value.entity.data == null || value.entity.data.gameplayTagContainer == null)
		{
			if (m_EntityIdList == null || m_EntityIdList.value == null)
			{
				return;
			}
			for (int i = 0; i < m_EntityIdList.value.Count; i++)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
				if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity monsterEntity)
				{
					monsterEntity.data.gameplayTagContainer.AddTag(m_gameplayTag.value);
				}
			}
		}
		else
		{
			value.entity.data.gameplayTagContainer.AddTag(m_gameplayTag.value);
		}
	}

	private void OnRemoveInput(Flow f)
	{
		if (m_gameplayTag.value.IsEmpty())
		{
			return;
		}
		EntityHandle value = m_entityInput.value;
		if (value == null || value.entity == null || value.entity.data == null || value.entity.data.gameplayTagContainer == null)
		{
			if (m_EntityIdList == null || m_EntityIdList.value == null)
			{
				return;
			}
			for (int i = 0; i < m_EntityIdList.value.Count; i++)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
				if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity monsterEntity)
				{
					monsterEntity.data.gameplayTagContainer.RemoveTag(m_gameplayTag.value);
				}
			}
		}
		else
		{
			value.entity.data.gameplayTagContainer.RemoveTag(m_gameplayTag.value);
		}
	}
}
