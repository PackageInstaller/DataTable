using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class EntityGroup
{
	private ObjectPoolBase m_EntityPool;

	private List<Entity> m_Entities;

	private Dictionary<int, Entity> m_EntityMap;

	public int Id { get; }

	public int EntityCount => m_Entities.Count;

	public int PoolTotalCount => m_EntityPool.TotalCount;

	public EntityGroup(int id, Type entityType, float instanceAutoReleaseInterval, float instanceExpireTime, int sameResCapacity, int totalCapacity)
	{
		Id = id;
		m_EntityPool = FrameworkEntry.ObjectPoolMgr.CreateObjectPool(entityType, id, instanceExpireTime);
		m_EntityPool.AutoReleaseInterval = instanceAutoReleaseInterval;
		m_EntityPool.SameResCapacity = sameResCapacity;
		m_EntityPool.TotalCapacity = totalCapacity;
		m_Entities = new List<Entity>();
		m_EntityMap = new Dictionary<int, Entity>();
	}

	public void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		for (int i = 0; i < m_Entities.Count; i++)
		{
			m_Entities.get_Item(i).OnUpdate(deltaTime, unScaledDeltaTime);
		}
	}

	public Entity Get(int id, string assetName)
	{
		Entity entity = (Entity)m_EntityPool.GetObject(assetName);
		entity.SetGroup(this);
		entity.SetId(id);
		m_Entities.Add(entity);
		m_EntityMap.set_Item(id, entity);
		return entity;
	}

	public Entity FindEntity(int entityId)
	{
		if (m_EntityMap.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public Entity FindEntity(string entityAssetName)
	{
		if (string.IsNullOrEmpty(entityAssetName))
		{
			throw new FrameworkException("Entity asset name is invalid.");
		}
		for (int i = 0; i < m_Entities.Count; i++)
		{
			Entity entity = m_Entities.get_Item(i);
			if (entity.AssetName == entityAssetName)
			{
				return entity;
			}
		}
		return null;
	}

	private void InnerHideEntity(Entity entity)
	{
		int id = entity.Id;
		if (m_EntityMap.Remove(id))
		{
			if (entity.transform != null)
			{
				if (entity.transform.parent != ManagerCenter.Entity.transform)
				{
					entity.transform.SetParent(ManagerCenter.Entity.transform, worldPositionStays: false);
				}
				entity.transform.localPosition = Vector3.zero;
				entity.transform.localScale = Vector3.one;
				entity.transform.localRotation = Quaternion.identity;
			}
			m_Entities.Remove(entity);
			m_EntityPool.PutBackObject(entity);
		}
		else
		{
			LogGame.LogError("隐藏实体失败，实体对象已不在实体组中，可能已经被隐藏。AssetName = " + entity.AssetName);
		}
	}

	public void HideEntity(int entityId)
	{
		HideEntity(FindEntity(entityId));
	}

	public void HideEntity(Entity entity)
	{
		try
		{
			if (entity != null)
			{
				InnerHideEntity(entity);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	public void HideAll()
	{
		for (int num = m_Entities.Count - 1; num >= 0; num--)
		{
			HideEntity(m_Entities.get_Item(num));
		}
	}

	public void Dispose()
	{
		HideAll();
		FrameworkEntry.ObjectPoolMgr.DestroyObjectPool(m_EntityPool);
	}
}
