using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RangeEntitysSystem : ISystem, IClass, IUpdate
{
	public struct RangeEntitysData
	{
		private Dictionary<ERangeType, List<int>> m_rangeDict;

		public void Add(ERangeType type, int entityId)
		{
			if (m_rangeDict == null)
			{
				m_rangeDict = new Dictionary<ERangeType, List<int>>();
			}
			if (!m_rangeDict.TryGetValue(type, out var value))
			{
				value = new List<int>();
				m_rangeDict.Add(type, value);
			}
			value.Add(entityId);
		}

		public bool Contains(ERangeType type, int entityId)
		{
			if (m_rangeDict == null)
			{
				return false;
			}
			if (!m_rangeDict.TryGetValue(type, out var value))
			{
				return false;
			}
			return value.Contains(entityId);
		}

		public void Remove(ERangeType type, int entityId)
		{
			if (m_rangeDict.TryGetValue(type, out var value))
			{
				value.Remove(entityId);
			}
		}

		public IReadOnlyList<int> Get(ERangeType type)
		{
			return m_rangeDict.get_Item(type);
		}

		public void OnReset()
		{
			if (m_rangeDict != null)
			{
				m_rangeDict.Clear();
			}
		}
	}

	public enum ERangeType
	{
		Range1
	}

	private Dictionary<ERangeType, float> m_rangeDict = new Dictionary<ERangeType, float>();

	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "RangeEntitysSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticLateUpdateCondition => false;

	public bool staticBeforeUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		float value = TDGameTable.QueryFloat(ConstType.GUIDE_KIBO_SPECIAL_DISTANCE);
		m_rangeDict.Add(ERangeType.Range1, value);
	}

	public void OnLateUpdate()
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity == null)
		{
			return;
		}
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			Entity entity = allEntities.get_Item(i).entity;
			if (entity.data.entityId == m_entity.GetEntity<AliveEntity>().data.entityId)
			{
				continue;
			}
			foreach (KeyValuePair<ERangeType, float> item in m_rangeDict)
			{
				CheckRange(item.Key, entity, item.Value);
			}
		}
	}

	public void OnReset()
	{
		m_rangeDict.Clear();
	}

	private void CheckRange(ERangeType type, Entity entity, float range)
	{
		if (entity == null || entity.transform.GetRawTransform() == null)
		{
			return;
		}
		Vector3 position = m_entity.entity.transform.position;
		Vector3 position2 = entity.transform.position;
		if (LockUtility.CheckIsRange(position, position2, range))
		{
			if (!m_entity.GetEntity<AliveEntity>().data.rangeEntitysData.Contains(type, entity.data.entityId))
			{
				m_entity.GetEntity<AliveEntity>().data.rangeEntitysData.Add(type, entity.data.entityId);
				RangeEntityChangeArgs rangeEntityChangeArgs = ClassManager.Get<RangeEntityChangeArgs>();
				rangeEntityChangeArgs.ownerEntityId = m_entity.GetEntity<AliveEntity>().data.entityId;
				rangeEntityChangeArgs.targetEntityId = entity.data.entityId;
				rangeEntityChangeArgs.rangeType = type;
				rangeEntityChangeArgs.changeType = RangeEntityChangeArgs.ChangeType.enter;
				ExternalManager.DispatchEvent(EExternalEventType.RangeEntityChange, rangeEntityChangeArgs);
				ClassManager.Free(rangeEntityChangeArgs);
			}
		}
		else if (m_entity.GetEntity<AliveEntity>().data.rangeEntitysData.Contains(type, entity.data.entityId))
		{
			m_entity.GetEntity<AliveEntity>().data.rangeEntitysData.Remove(type, entity.data.entityId);
			RangeEntityChangeArgs rangeEntityChangeArgs2 = ClassManager.Get<RangeEntityChangeArgs>();
			rangeEntityChangeArgs2.ownerEntityId = m_entity.GetEntity<AliveEntity>().data.entityId;
			rangeEntityChangeArgs2.targetEntityId = entity.data.entityId;
			rangeEntityChangeArgs2.rangeType = type;
			rangeEntityChangeArgs2.changeType = RangeEntityChangeArgs.ChangeType.leave;
			ExternalManager.DispatchEvent(EExternalEventType.RangeEntityChange, rangeEntityChangeArgs2);
			ClassManager.Free(rangeEntityChangeArgs2);
		}
	}
}
