using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityCollecter<T> where T : EntityHandle
{
	protected List<T> m_entityList;

	protected Dictionary<int, T> m_entityIdDic;

	protected Dictionary<ulong, T> m_entityUUIDDic;

	public int count => m_entityList.Count;

	public bool isEmpty => m_entityList.Count == 0;

	public EntityCollecter(int initialCapacity = 30)
	{
		m_entityList = new List<T>(initialCapacity);
		m_entityIdDic = new Dictionary<int, T>(initialCapacity);
		m_entityUUIDDic = new Dictionary<ulong, T>(initialCapacity);
	}

	public void Add(T entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		OnlyAddByEntity(entity);
		OnlyAddByEntityId(entity.entity.data.entityId, entity);
		OnlyAddByUUID(entity.GetEntity<AliveEntity>().data.UUID, entity);
	}

	public virtual bool RemoveByEntityId(int entityId)
	{
		bool flag = m_entityIdDic.TryGetValue(entityId, out var value);
		if (flag)
		{
			m_entityList.Remove(value);
			m_entityUUIDDic.Remove(value.GetEntity<AliveEntity>().data.UUID);
		}
		return flag;
	}

	public bool RemoveByEntityUUID(ulong uuid)
	{
		bool flag = m_entityUUIDDic.TryGetValue(uuid, out var value);
		if (flag)
		{
			m_entityList.Remove(value);
			m_entityIdDic.Remove(value.GetEntity<AliveEntity>().data.entityId);
		}
		return flag;
	}

	public bool RemoveByEntity(T entity)
	{
		bool flag = m_entityList.Remove(entity);
		if (flag)
		{
			m_entityUUIDDic.Remove(entity.GetEntity<AliveEntity>().data.UUID);
			m_entityIdDic.Remove(entity.GetEntity<AliveEntity>().data.entityId);
		}
		return flag;
	}

	public T GetByEntityId(int entityId)
	{
		m_entityIdDic.TryGetValue(entityId, out var value);
		return value;
	}

	public T GetByUUID(ulong uuid)
	{
		m_entityUUIDDic.TryGetValue(uuid, out var value);
		return value;
	}

	public List<T> GetAllEntities()
	{
		return m_entityList;
	}

	public bool ContainsEntityId(int entityId)
	{
		return m_entityIdDic.ContainsKey(entityId);
	}

	public bool ContainsUUID(ulong uuid)
	{
		return m_entityUUIDDic.ContainsKey(uuid);
	}

	protected virtual void OnlyAddByUUID(ulong uuid, T entity)
	{
		m_entityUUIDDic.set_Item(uuid, entity);
	}

	public virtual bool OnlyRemoveByUUID(ulong uuid)
	{
		return m_entityUUIDDic.Remove(uuid);
	}

	protected virtual void OnlyAddByEntityId(int entityId, T entity)
	{
		m_entityIdDic.set_Item(entityId, entity);
	}

	public virtual bool OnlyRemoveByEntityId(int entityId)
	{
		return m_entityIdDic.Remove(entityId);
	}

	protected virtual void OnlyAddByEntity(T entity)
	{
		m_entityList.Add(entity);
	}

	public virtual bool OnlyRemoveByEntity(T entity)
	{
		return m_entityList.Remove(entity);
	}

	public virtual void Clear()
	{
		m_entityList.Clear();
		m_entityIdDic.Clear();
		m_entityUUIDDic.Clear();
	}
}
