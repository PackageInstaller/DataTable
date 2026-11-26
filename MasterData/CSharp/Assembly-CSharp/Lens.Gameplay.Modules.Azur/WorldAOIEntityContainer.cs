using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldAOIEntityContainer
{
	public class AOIEntityData(IAOIItem item, Action entityCountChangeCb)
	{
		public IAOIItem aoiItem;

		public HashSet<EntityHandle> entityList = new HashSet<EntityHandle>();

		public bool isDirty;

		private List<int> m_EntityIdList = new List<int>();

		private Action m_OnEntityChangeCb;

		private void OnEntityCreateNew(AOIItemBase obj)
		{
			EntityHandle entity = EntityManager.GetEntity(AOIHelper.GetEntityId(obj));
			entityList.Add(entity);
			isDirty = true;
			m_OnEntityChangeCb?.Invoke();
		}

		private void OnEntityDestroyNew(AOIItemBase obj)
		{
			EntityHandle entity = EntityManager.GetEntity(AOIHelper.GetEntityId(obj));
			entityList.Remove(entity);
			isDirty = true;
			m_OnEntityChangeCb?.Invoke();
		}

		public int GetEntityCount()
		{
			return entityList.Count;
		}

		public void OnReset()
		{
		}

		private void OnEntityCreate(EntityHandle obj)
		{
		}

		private void OnEntityDestroy(EntityHandle obj)
		{
			entityList.Remove(obj);
			isDirty = true;
			m_OnEntityChangeCb?.Invoke();
		}
	}

	public class AOINodeData
	{
		public string nodeName;

		public Dictionary<int, AOIEntityData> entityDict = new Dictionary<int, AOIEntityData>();

		public int entityCount;

		private Action<string> m_OnEntityCountChangeCb;

		public AOINodeData(string n, Action<string> onEntityCountChangeCb)
		{
			nodeName = n;
			m_OnEntityCountChangeCb = onEntityCountChangeCb;
		}

		public void AddItem(IAOIItem item)
		{
			if (!entityDict.ContainsKey(item.GetSID()))
			{
				entityDict.set_Item(item.GetSID(), new AOIEntityData(item, OnEntityCountChange));
				OnEntityCountChange();
			}
		}

		private void OnEntityCountChange()
		{
			m_OnEntityCountChangeCb?.Invoke(nodeName);
		}

		public void RemoveItem(IAOIItem item)
		{
			if (entityDict.TryGetValue(item.GetSID(), out var value))
			{
				value.OnReset();
				entityDict.Remove(item.GetSID());
			}
		}

		public int GetEntityCount()
		{
			bool flag = false;
			foreach (KeyValuePair<int, AOIEntityData> item in entityDict)
			{
				if (item.Value.isDirty)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				entityCount = 0;
				foreach (KeyValuePair<int, AOIEntityData> item2 in entityDict)
				{
					entityCount += item2.Value.GetEntityCount();
				}
			}
			return entityCount;
		}
	}

	public const string ALWAYS_NODE_NAME = "[Node-Always]";

	private Dictionary<string, AOINodeData> m_EntityDict = new Dictionary<string, AOINodeData>();

	private Action<string> m_OnEntityCountChangeCb;

	private Dictionary<IAOIItem, string> m_ItemNodeDict = new Dictionary<IAOIItem, string>();

	private List<int> m_EntityIdList = new List<int>();

	private Vector3 m_PlayerPos;

	public void SetObjTypeCreate(EWorldObjectType objType, bool create)
	{
		foreach (KeyValuePair<string, AOINodeData> item in m_EntityDict)
		{
			foreach (KeyValuePair<int, AOIEntityData> item2 in item.Value.entityDict)
			{
				_ = item2;
			}
		}
	}

	public int GetEntityCount(string nodeName)
	{
		if (!m_EntityDict.TryGetValue(nodeName, out var value))
		{
			return 0;
		}
		return value.GetEntityCount();
	}

	public void SetVisibleCount(string nodeName, int count)
	{
		if (!m_EntityDict.TryGetValue(nodeName, out var value))
		{
			return;
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (KeyValuePair<int, AOIEntityData> item in value.entityDict)
		{
			list.AddRange(item.Value.entityList);
		}
		m_PlayerPos = EntityManager.ControllingEntity.entity.data.transform.position;
		list.Sort(SortEntity);
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = i < count;
			if (list.get_Item(i).entity == null)
			{
				continue;
			}
			EntityHandle entityHandle = list.get_Item(i);
			if (entityHandle == null)
			{
				MJLog.LogError("[{0}] is not AliveEntity", list.get_Item(i));
			}
			else if (flag)
			{
				if (entityHandle.IsValid())
				{
					entityHandle.entity.Resume();
				}
				SetEntityVisible(entityHandle, visible: true);
			}
			else
			{
				if (entityHandle.IsValid())
				{
					entityHandle.entity.Pause();
				}
				SetEntityVisible(entityHandle, visible: false);
			}
		}
	}

	private void SetEntityVisible(EntityHandle entity, bool visible)
	{
		if (entity != null && entity.entity != null && entity.entity.transform != null)
		{
			entity.entity.transform.gameObject.SetActive(visible);
		}
	}

	public void SetEntityCountChangeCb(Action<string> onEntityCountChangeCb)
	{
		m_OnEntityCountChangeCb = onEntityCountChangeCb;
	}

	public void OnItemStartCreateEntity(IAOIItem item)
	{
	}

	private void OnEntityCreateNew(AOIItemBase obj)
	{
		EntityHandle entity = EntityManager.GetEntity(AOIHelper.GetEntityId(obj));
		if (entity.entity != null)
		{
			OnEntityCreate(obj, entity.entity);
		}
	}

	private void OnEntityCreate(IAOIItem item, Entity obj)
	{
		if (obj == null || !obj.IsValid() || obj.transform.GetRawTransform().parent == null)
		{
			obj?.IsValid();
			return;
		}
		string name = obj.transform.GetRawTransform().parent.gameObject.name;
		m_ItemNodeDict.set_Item(item, name);
		RefreshEntityList(item, name, isAdd: true);
	}

	private void OnEntityDestroy(AOIItemBase obj)
	{
		OnItemStartDestroyEntity(obj);
	}

	public void OnItemStartDestroyEntity(IAOIItem item)
	{
		if (m_ItemNodeDict.TryGetValue(item, out var value))
		{
			RefreshEntityList(item, value, isAdd: false);
		}
	}

	private void RefreshEntityList(IAOIItem item, string nodeName, bool isAdd)
	{
		if (item != null)
		{
			if (!m_EntityDict.TryGetValue(nodeName, out var value))
			{
				value = new AOINodeData(nodeName, OnEntityCountChange);
				m_EntityDict.set_Item(nodeName, value);
			}
			if (isAdd)
			{
				value.AddItem(item);
			}
			else
			{
				value.RemoveItem(item);
			}
		}
	}

	private void OnEntityCountChange(string obj)
	{
		m_OnEntityCountChangeCb?.Invoke(obj);
	}

	private int SortEntity(EntityHandle a, EntityHandle b)
	{
		if (a.entity == null && b.entity == null)
		{
			return 0;
		}
		if (a.entity == null)
		{
			return -1;
		}
		if (b.entity == null)
		{
			return 1;
		}
		if (a.entity.transform == null && b.entity.transform == null)
		{
			return 0;
		}
		if (a.entity.transform == null)
		{
			return 1;
		}
		if (b.entity.transform == null)
		{
			return -1;
		}
		Vector3 position = a.entity.transform.position;
		Vector3 position2 = b.entity.transform.position;
		return (position - m_PlayerPos).sqrMagnitude.CompareTo((position2 - m_PlayerPos).sqrMagnitude);
	}
}
