using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityIdVisibleSetter : VisibleSetter
{
	private readonly Dictionary<int, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<int, HashSet<EEntityHideSource>>();

	private readonly Dictionary<int, HashSet<EEntityHideSource>> m_ShowReasonDict = new Dictionary<int, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (data is EntityIdVisibleSetterData entityIdVisibleSetterData)
		{
			AddReason(entityIdVisibleSetterData.isShow ? m_ShowReasonDict : m_ReasonDict, entityIdVisibleSetterData.id, reason);
		}
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (data is EntityIdVisibleSetterData entityIdVisibleSetterData)
		{
			RemoveReason(entityIdVisibleSetterData.isShow ? m_ShowReasonDict : m_ReasonDict, entityIdVisibleSetterData.id, reason);
		}
	}

	public override bool IsForceShow(EntityHandle entity)
	{
		if (entity?.entity?.data == null)
		{
			return false;
		}
		return HasReason(m_ShowReasonDict, entity.entity.data.entityId);
	}

	public override bool CanShow(EntityHandle entity)
	{
		if (entity?.entity?.data == null)
		{
			return true;
		}
		return !HasReason(m_ReasonDict, entity.entity.data.entityId);
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		if (entity?.entity?.data != null && !HasReason(m_ShowReasonDict, entity.entity.data.entityId))
		{
			GetRawHideReasons(entity, ref reasons);
		}
	}

	public void GetRawHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		if (entity?.entity?.data != null && m_ReasonDict.TryGetValue(entity.entity.data.entityId, out var value))
		{
			reasons.AddRange(value);
		}
	}

	public void GetShowReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		if (entity?.entity?.data != null && m_ShowReasonDict.TryGetValue(entity.entity.data.entityId, out var value))
		{
			reasons.AddRange(value);
		}
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		EntityHandle entity = EntityManager.GetEntity((data as EntityIdVisibleSetterData).id);
		if (entity != null)
		{
			result.Add(entity);
		}
	}

	public void OnEntityRemove(int entityId)
	{
		m_ReasonDict.Remove(entityId);
		m_ShowReasonDict.Remove(entityId);
	}

	private static void AddReason(Dictionary<int, HashSet<EEntityHideSource>> reasonDict, int entityId, EEntityHideSource reason)
	{
		if (!reasonDict.TryGetValue(entityId, out var value))
		{
			value = new HashSet<EEntityHideSource>();
			reasonDict.set_Item(entityId, value);
		}
		value.Add(reason);
	}

	private static void RemoveReason(Dictionary<int, HashSet<EEntityHideSource>> reasonDict, int entityId, EEntityHideSource reason)
	{
		if (reasonDict.TryGetValue(entityId, out var value))
		{
			value.Remove(reason);
			if (value.Count == 0)
			{
				reasonDict.Remove(entityId);
			}
		}
	}

	private static bool HasReason(Dictionary<int, HashSet<EEntityHideSource>> reasonDict, int entityId)
	{
		if (reasonDict.TryGetValue(entityId, out var value))
		{
			return value.Count > 0;
		}
		return false;
	}
}
