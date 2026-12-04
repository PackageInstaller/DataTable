using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class SubordinationUtil
{
	private class SubordinationSortComparer : IComparer<Entity>
	{
		public int Compare(Entity _entity_1, Entity _entity_2)
		{
			LifeTimingComponent component = _entity_1.GetComponent<LifeTimingComponent>();
			LifeTimingComponent component2 = _entity_2.GetComponent<LifeTimingComponent>();
			return component.CreateTime.CompareTo(component2.CreateTime);
		}
	}

	private static SubordinationSortComparer mSubordinationSortComparer = new SubordinationSortComparer();

	public static int GetManagedEntityCount(Entity _subordinationEntity, GameTagEnumExtend _tag)
	{
		if (_subordinationEntity == null)
		{
			return 0;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return 0;
		}
		if (component.ManagedEntityDic.TryGetValue(_tag, out List<Entity> value))
		{
			return Enumerable.Count(value);
		}
		return 0;
	}

	public static int GetManagedEntityCountByInstanceId(Entity _subordinationEntity, GameTagEnumExtend _tag, int _instanceId)
	{
		if (_subordinationEntity == null)
		{
			return 0;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return 0;
		}
		if (!component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value))
		{
			return 0;
		}
		if (!value.TryGetValue(_instanceId, out var value2))
		{
			return 0;
		}
		return Enumerable.Count(value2);
	}

	public static int GetManagedEntityCountByGroupType(Entity _subordinationEntity, GameTagEnumExtend _tag, int _groupType)
	{
		if (_subordinationEntity == null)
		{
			return 0;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return 0;
		}
		if (!component.ManagedListDicByGroupType.TryGetValue(_tag, out Dictionary<int, List<Entity>> value))
		{
			return 0;
		}
		if (!value.TryGetValue(_groupType, out var value2))
		{
			return 0;
		}
		return Enumerable.Count(value2);
	}

	public static List<Entity> GetManagedEntityList(Entity _subordinationEntity, GameTagEnumExtend _tag)
	{
		if (_subordinationEntity == null)
		{
			return null;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return null;
		}
		if (!component.ManagedEntityDic.TryGetValue(_tag, out List<Entity> value))
		{
			return null;
		}
		return value;
	}

	public static List<Entity> GetManagedEntityListByInstanceId(Entity _subordinationEntity, GameTagEnumExtend _tag, int _instanceId)
	{
		if (_subordinationEntity == null)
		{
			return null;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return null;
		}
		if (!component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value))
		{
			return null;
		}
		if (!value.TryGetValue(_instanceId, out var value2))
		{
			return null;
		}
		return value2;
	}

	public static List<Entity> GetManagedEntityListByGroupType(Entity _subordinationEntity, GameTagEnumExtend _tag, int _groupType)
	{
		if (_subordinationEntity == null)
		{
			return null;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return null;
		}
		if (!component.ManagedListDicByGroupType.TryGetValue(_tag, out Dictionary<int, List<Entity>> value))
		{
			return null;
		}
		if (!value.TryGetValue(_groupType, out var value2))
		{
			return null;
		}
		return value2;
	}

	private static bool TryGetEntityTag(Entity _entity, out GameTagEnumExtend _tag)
	{
		if (_entity.HasTag(1004))
		{
			_tag = GameTagEnumExtend.SummonedTag;
			return true;
		}
		_tag = GameTagEnumExtend.DeadTag;
		return false;
	}

	private static bool TryGetInstanceId(Entity _entity, out int _instanceId)
	{
		_instanceId = -1;
		if (PawnUtil.IsSummoned(_entity))
		{
			SummonedInfoComponent component = _entity.GetComponent<SummonedInfoComponent>();
			if (component == null)
			{
				return false;
			}
			_instanceId = component.InstanceInfo.Id;
			return true;
		}
		return false;
	}

	private static bool TryGetGroupType(Entity _entity, out int _groupType)
	{
		_groupType = -1;
		if (PawnUtil.IsSummoned(_entity))
		{
			SummonedInfoComponent component = _entity.GetComponent<SummonedInfoComponent>();
			if (component == null)
			{
				return false;
			}
			_groupType = component.InstanceInfo.GroupType;
			return true;
		}
		return false;
	}

	public static void AddEntityToSubordination(Entity _addEntity, Entity _subordinationEntity)
	{
		if (_addEntity != null && _subordinationEntity != null && !_addEntity.HasTag(17) && !_subordinationEntity.HasTag(17) && TryGetEntityTag(_addEntity, out var _tag))
		{
			AddEntityToSubordination(_tag, _addEntity, _subordinationEntity);
		}
	}

	private static void AddEntityToSubordination(GameTagEnumExtend _tag, Entity _addEntity, Entity _subordinationEntity)
	{
		SubordinationComponent component = _addEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return;
		}
		component.SurbordinationEntity = _subordinationEntity;
		component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component == null)
		{
			return;
		}
		if (!component.ManagedEntityDic.TryGetValue(_tag, out List<Entity> value))
		{
			value = new List<Entity>();
			component.ManagedEntityDic.Add(_tag, value);
		}
		value.Add(_addEntity);
		if (TryGetInstanceId(_addEntity, out var _instanceId))
		{
			if (!component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value2))
			{
				value2 = new Dictionary<int, List<Entity>>();
				component.ManagedListDicByInstanceId.Add(_tag, value2);
			}
			if (!value2.TryGetValue(_instanceId, out var value3))
			{
				value3 = new List<Entity>();
				value2.Add(_instanceId, value3);
			}
			value3.Add(_addEntity);
		}
		if (TryGetGroupType(_addEntity, out var _groupType))
		{
			if (!component.ManagedListDicByGroupType.TryGetValue(_tag, out Dictionary<int, List<Entity>> value4))
			{
				value4 = new Dictionary<int, List<Entity>>();
				component.ManagedListDicByGroupType.Add(_tag, value4);
			}
			if (!value4.TryGetValue(_groupType, out var value5))
			{
				value5 = new List<Entity>();
				value4.Add(_groupType, value5);
			}
			value5.Add(_addEntity);
		}
	}

	public static void RemoveEntityFromSubordination(Entity _removeEntity, Entity _subordinationEntity = null)
	{
		if (_removeEntity == null || !TryGetEntityTag(_removeEntity, out var _tag))
		{
			return;
		}
		if (_subordinationEntity == null)
		{
			SubordinationComponent component = _removeEntity.GetComponent<SubordinationComponent>();
			if (component == null)
			{
				return;
			}
			_subordinationEntity = component.SurbordinationEntity;
		}
		RemoveEntityFromSubordination(_tag, _removeEntity, _subordinationEntity);
	}

	private static void RemoveEntityFromSubordination(GameTagEnumExtend _tag, Entity _removeEntity, Entity _subordinationEntity)
	{
		if (_removeEntity == null || _subordinationEntity == null)
		{
			return;
		}
		SubordinationComponent subordinationComponent = ((_removeEntity != null) ? _removeEntity.GetComponent<SubordinationComponent>() : null);
		if (subordinationComponent == null)
		{
			return;
		}
		subordinationComponent.SurbordinationEntity = null;
		subordinationComponent = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (subordinationComponent != null && subordinationComponent.ManagedEntityDic.TryGetValue(_tag, out List<Entity> value))
		{
			value.Remove(_removeEntity);
			if (TryGetInstanceId(_removeEntity, out var _instanceId) && subordinationComponent.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value2) && value2.TryGetValue(_instanceId, out value))
			{
				value.Remove(_removeEntity);
			}
			if (TryGetGroupType(_removeEntity, out var _groupType) && subordinationComponent.ManagedListDicByGroupType.TryGetValue(_tag, out value2) && value2.TryGetValue(_groupType, out value))
			{
				value.Remove(_removeEntity);
			}
		}
	}

	public static void KillFirstManagedEntityByInstanceId(Entity _subordinationEntity, GameTagEnumExtend _tag, int _instanceId)
	{
		List<Entity> managedEntityListByInstanceId = GetManagedEntityListByInstanceId(_subordinationEntity, _tag, _instanceId);
		if (managedEntityListByInstanceId != null && managedEntityListByInstanceId.Count != 0)
		{
			Entity entity = managedEntityListByInstanceId[0];
			entity.AddTag(17);
			RemoveEntityFromSubordination(entity, _subordinationEntity);
		}
	}

	public static void KillFirstManagedEntityByGroupType(Entity _subordinationEntity, GameTagEnumExtend _tag, int _groupType)
	{
		List<Entity> managedEntityListByGroupType = GetManagedEntityListByGroupType(_subordinationEntity, _tag, _groupType);
		if (managedEntityListByGroupType != null && managedEntityListByGroupType.Count != 0)
		{
			Entity entity = managedEntityListByGroupType[0];
			entity.AddTag(17);
			RemoveEntityFromSubordination(entity, _subordinationEntity);
		}
	}

	public static void RefreshFirstManagedEntityByInstanceId(Entity _subordinationEntity, GameTagEnumExtend _tag, int _instanceId)
	{
		if (_subordinationEntity == null)
		{
			return;
		}
		World world = _subordinationEntity.GetEntityWorld() as World;
		if (!world.IsRunningDedicatedServer())
		{
			return;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component != null && component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value) && value.TryGetValue(_instanceId, out var value2) && Enumerable.Count(value2) != 0)
		{
			Entity entity = value2[0];
			LifeTimingComponent component2 = entity.GetComponent<LifeTimingComponent>();
			if (component2 != null)
			{
				component2.CreateTime = world.ConstantCommandFrameInterval * (float)world.CommandFrame;
				OnManagedEntityLifeTimingChanged(_subordinationEntity, entity);
			}
		}
	}

	public static void RefreshFirstManagedEntityByGroupType(Entity _subordinationEntity, GameTagEnumExtend _tag, int _GroupType)
	{
		if (_subordinationEntity == null)
		{
			return;
		}
		World world = _subordinationEntity.GetEntityWorld() as World;
		if (!world.IsRunningDedicatedServer())
		{
			return;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component != null && component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value) && value.TryGetValue(_GroupType, out var value2) && Enumerable.Count(value2) != 0)
		{
			Entity entity = value2[0];
			LifeTimingComponent component2 = entity.GetComponent<LifeTimingComponent>();
			if (component2 != null)
			{
				component2.CreateTime = world.ConstantCommandFrameInterval * (float)world.CommandFrame;
				OnManagedEntityLifeTimingChanged(_subordinationEntity, entity);
			}
		}
	}

	public static void OnManagedEntityLifeTimingChanged(Entity _subordinationEntity, Entity _changedEntity)
	{
		if (_subordinationEntity == null || _subordinationEntity.HasTag(17))
		{
			return;
		}
		SubordinationComponent component = _subordinationEntity.GetComponent<SubordinationComponent>();
		if (component != null && TryGetEntityTag(_changedEntity, out var _tag) && component.ManagedEntityDic.TryGetValue(_tag, out List<Entity> value))
		{
			value.Sort(mSubordinationSortComparer);
			if (TryGetInstanceId(_changedEntity, out var _instanceId) && component.ManagedListDicByInstanceId.TryGetValue(_tag, out Dictionary<int, List<Entity>> value2) && value2.TryGetValue(_instanceId, out value) && Enumerable.Count(value) > 0)
			{
				value.Sort(mSubordinationSortComparer);
			}
			if (TryGetGroupType(_changedEntity, out var _groupType) && component.ManagedListDicByGroupType.TryGetValue(_tag, out value2) && value2.TryGetValue(_groupType, out value) && Enumerable.Count(value) > 0)
			{
				value.Sort(mSubordinationSortComparer);
			}
		}
	}

	public static void OnSelfLifeTimingChanged(Entity _entity)
	{
		if (_entity != null)
		{
			SubordinationComponent component = _entity.GetComponent<SubordinationComponent>();
			if (component != null)
			{
				OnManagedEntityLifeTimingChanged(component.SurbordinationEntity, _entity);
			}
		}
	}
}
