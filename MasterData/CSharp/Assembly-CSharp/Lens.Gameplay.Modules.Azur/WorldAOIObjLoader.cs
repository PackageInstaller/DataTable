using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur;

public class WorldAOIObjLoader
{
	private ConcurrentQueue<AOIItemBase> m_CommandQueue = new ConcurrentQueue<AOIItemBase>();

	private List<AOIItemBase> m_TempCommandList = new List<AOIItemBase>();

	private HashSet<int> m_TempCommandIDSet = new HashSet<int>();

	private Action<IAOIItem> m_OnItemStartCreateEntity;

	private Action<IAOIItem> m_OnItemStartDestroyEntity;

	private Dictionary<int, AOIItemBase> m_CreatedItemDict = new Dictionary<int, AOIItemBase>();

	private Action m_OnUpdateDone;

	private WorldAOIMgr m_Mgr;

	private static Comparison<AOIItemBase> m_CompareByDist2DFunc;

	private static Comparison<AOIItemBase> CompareByDist2DFunc => m_CompareByDist2DFunc ?? (m_CompareByDist2DFunc = CompareByDist2D);

	public void Init(WorldAOIMgr mgr, Action onUpdateDone, Action<IAOIItem> onItemStartCreateEntity, Action<IAOIItem> onItemStartDestroyEntity)
	{
		m_OnUpdateDone = onUpdateDone;
		m_Mgr = mgr;
		m_OnItemStartCreateEntity = onItemStartCreateEntity;
		m_OnItemStartDestroyEntity = onItemStartDestroyEntity;
	}

	public Dictionary<int, AOIItemBase> GetCreatedItemDict()
	{
		return m_CreatedItemDict;
	}

	public void ClearAll()
	{
		m_CommandQueue.Clear();
		m_CreatedItemDict.Clear();
	}

	public void RemoveObj(AOIItemBase item)
	{
		if (item != null)
		{
			int sID = item.GetSID();
			if (sID != 0)
			{
				m_CreatedItemDict.Remove(sID);
			}
		}
	}

	public void RefreshItem(AOIItemBase item, EAOILevel level, float dist2D, float dist3D, EAOIOutOfRangeReason reason, bool forceRefresh = false)
	{
		bool num = forceRefresh || item.IsPosChangeItem();
		item.RefreshDataOnly(level, dist2D, dist3D, reason);
		if (num || item.NeedDestroyCheck() || item.NeedUpdateInMainThread())
		{
			m_CommandQueue.Enqueue(item);
		}
	}

	public bool IsCommandDone()
	{
		if (m_CommandQueue.Count == 0)
		{
			return m_TempCommandList.Count == 0;
		}
		return false;
	}

	public bool IsAllLoadDone()
	{
		foreach (KeyValuePair<int, AOIItemBase> item in m_CreatedItemDict)
		{
			AOIItemBase value = item.Value;
			if (!value.IsBlockByCond())
			{
				if (!AOIHelper.IsItemShouldCreateByLevel(value))
				{
					return false;
				}
				if (value is IAOICreateEntity iAOICreateEntity && iAOICreateEntity.GetEntityHandle() == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsAllForceLoadDone()
	{
		float num = TDGameTable.QueryFloat(ConstType.AOI_TASK_FORCELOAD_RANGE, 5f);
		foreach (KeyValuePair<int, AOIItemBase> item in m_CreatedItemDict)
		{
			AOIItemBase value = item.Value;
			if (!(value.GetDist2D() > num) && !value.IsBlockByCond())
			{
				if (!AOIHelper.IsItemShouldCreateByLevel(value))
				{
					return false;
				}
				if (value is IAOICreateEntity iAOICreateEntity && iAOICreateEntity.GetEntityHandle() == null)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void Update(int createCount = 500, int destroyCount = 50)
	{
		if (m_Mgr != null && m_Mgr.IsAOIPause())
		{
			return;
		}
		m_TempCommandList.Clear();
		m_TempCommandIDSet.Clear();
		AOIItemBase result;
		while (m_CommandQueue.TryDequeue(out result))
		{
			if (result != null && result.GetSID() != 0)
			{
				int sID = result.GetSID();
				if (!m_TempCommandIDSet.Contains(sID))
				{
					m_TempCommandIDSet.Add(sID);
					m_TempCommandList.Add(result);
				}
			}
		}
		if (m_TempCommandList.Count > 1)
		{
			m_TempCommandList.Sort(CompareByDist2DFunc);
		}
		for (int i = 0; i < m_TempCommandList.Count; i++)
		{
			AOIItemBase aOIItemBase = m_TempCommandList.get_Item(i);
			bool flag = AOIHelper.IsItemShouldCreateByLevel(aOIItemBase);
			if (flag)
			{
				if (createCount <= 0)
				{
					m_CommandQueue.Enqueue(aOIItemBase);
					continue;
				}
			}
			else if (destroyCount <= 0)
			{
				m_CommandQueue.Enqueue(aOIItemBase);
				continue;
			}
			aOIItemBase.RefreshOnDataChange();
			if (flag)
			{
				createCount--;
				m_CreatedItemDict.set_Item(aOIItemBase.GetSID(), aOIItemBase);
			}
			else
			{
				destroyCount--;
				m_CreatedItemDict.Remove(aOIItemBase.GetSID());
			}
		}
		m_OnUpdateDone?.Invoke();
	}

	private static int CompareByDist2D(AOIItemBase a, AOIItemBase b)
	{
		if (a == b)
		{
			return 0;
		}
		if (a == null)
		{
			return 1;
		}
		if (b == null)
		{
			return -1;
		}
		float dist2D = a.GetDist2D();
		float dist2D2 = b.GetDist2D();
		int num = dist2D.CompareTo(dist2D2);
		if (num != 0)
		{
			return num;
		}
		return a.GetSID().CompareTo(b.GetSID());
	}

	public void DumpLoadState()
	{
		int num = 0;
		foreach (KeyValuePair<int, AOIItemBase> item in m_CreatedItemDict)
		{
			AOIItemBase value = item.Value;
			if (!AOIHelper.IsItemShouldCreateByLevel(value))
			{
				num++;
			}
			if (value is IAOICreateEntity iAOICreateEntity && iAOICreateEntity.GetEntityHandle() == null)
			{
				num++;
			}
		}
		_ = 0;
	}
}
