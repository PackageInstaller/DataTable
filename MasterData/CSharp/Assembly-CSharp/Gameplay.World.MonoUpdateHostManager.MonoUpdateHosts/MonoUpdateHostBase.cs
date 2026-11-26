using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager.MonoUpdateHosts;

public abstract class MonoUpdateHostBase<TComp, TUpdateData> : IMonoUpdateHost where TComp : MonoBehaviour where TUpdateData : MonoUpdateDelegateDataBase<TComp>
{
	private int m_Id;

	private string m_CompName;

	private Dictionary<int, int> m_CompId2Index;

	private Dictionary<int, int> m_CompIndex2Id;

	protected List<TUpdateData> m_UpdateDatas;

	protected int GetNextId()
	{
		return m_Id++;
	}

	public void Init()
	{
		m_CompName = typeof(TComp).Name;
		m_CompId2Index = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		m_CompIndex2Id = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		m_UpdateDatas = AzurCollectionPool<List<TUpdateData>, TUpdateData>.Get();
	}

	public void Release()
	{
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_CompId2Index);
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_CompIndex2Id);
		AzurCollectionPool<List<TUpdateData>, TUpdateData>.Release(m_UpdateDatas);
		m_CompId2Index = null;
		m_UpdateDatas = null;
		m_CompIndex2Id = null;
	}

	public string GetComponentTypeName()
	{
		return m_CompName;
	}

	public int Register(MonoBehaviour mono)
	{
		TComp val = mono as TComp;
		if (val == null)
		{
			return -1;
		}
		TUpdateData val2 = ClassManager.Get<TUpdateData>();
		val2.InitData(val);
		int nextId = GetNextId();
		m_UpdateDatas.Add(val2);
		int num = m_UpdateDatas.Count - 1;
		m_CompId2Index.set_Item(nextId, num);
		m_CompIndex2Id.set_Item(num, nextId);
		return nextId;
	}

	public bool Deregister(int id)
	{
		if (!m_CompId2Index.TryGetValue(id, out var value) || value >= m_UpdateDatas.Count)
		{
			return false;
		}
		ClassManager.Free(m_UpdateDatas.get_Item(value));
		int num = m_UpdateDatas.Count - 1;
		if (value != num)
		{
			TUpdateData value2 = m_UpdateDatas.get_Item(num);
			int num2 = m_CompIndex2Id.get_Item(num);
			m_UpdateDatas.set_Item(value, value2);
			m_CompId2Index.set_Item(num2, value);
			m_CompIndex2Id.set_Item(value, num2);
		}
		m_UpdateDatas.RemoveAt(num);
		m_CompId2Index.Remove(id);
		m_CompIndex2Id.Remove(num);
		return true;
	}

	public virtual void UpdateAll(float dt)
	{
		for (int i = 0; i < m_UpdateDatas.Count; i++)
		{
			Update(dt, m_UpdateDatas.get_Item(i));
		}
	}

	protected virtual void Update(float dt, TUpdateData data)
	{
	}
}
