using System.Collections.Generic;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Gameplay.Modules.Azur;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_BRG : BaseHomeModule
{
	private const float MODE_UPDATE_TIME = 1f;

	private float m_ModeUpdateTimer;

	private List<int> m_RemoveBreakItemBrgAoiIdList;

	private Dictionary<int, Matrix4x4> m_AddBreakItemBrgDataDict;

	private const float MODE_VISIBLE_UPDATE_TIME = 0.1f;

	private float m_ModeUpdateVisibleTimer;

	private List<int> m_ShowBrgAoiIdList;

	private List<int> m_HideBrgAoiIdList;

	private Dictionary<int, Matrix4x4> m_UpdateBreakItemBrgDataDict;

	private bool m_UseBatch = true;

	protected override string MODULE_NAME => "BRG";

	protected override void OnInitialize()
	{
		m_AddBreakItemBrgDataDict = new Dictionary<int, Matrix4x4>();
		m_RemoveBreakItemBrgAoiIdList = new List<int>();
		m_ShowBrgAoiIdList = new List<int>();
		m_HideBrgAoiIdList = new List<int>();
		m_UpdateBreakItemBrgDataDict = new Dictionary<int, Matrix4x4>();
	}

	protected override void OnInitHomeScene()
	{
		base.OnInitHomeScene();
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
		HandleBatchRemoveBrgObjs();
		OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene)
		{
			m_ModeUpdateTimer += deltaTime;
			if (m_ModeUpdateTimer >= 1f)
			{
				BatchHandleBrgData();
				m_ModeUpdateTimer = 0f;
			}
			m_ModeUpdateVisibleTimer += deltaTime;
			if (m_ModeUpdateVisibleTimer >= 0.1f)
			{
				HandleBatchSetBrgVisible();
				m_ModeUpdateVisibleTimer = 0f;
			}
		}
	}

	protected override void OnDispose()
	{
		m_AddBreakItemBrgDataDict?.Clear();
		m_RemoveBreakItemBrgAoiIdList?.Clear();
		m_UpdateBreakItemBrgDataDict?.Clear();
		m_ShowBrgAoiIdList?.Clear();
		m_HideBrgAoiIdList?.Clear();
	}

	public void SetUseBatch(bool useBatch)
	{
		m_UseBatch = useBatch;
	}

	public void OnBatchRemoveBrgId(int brgItemId)
	{
		if (m_UseBatch)
		{
			m_RemoveBreakItemBrgAoiIdList.Add(brgItemId);
			if (m_AddBreakItemBrgDataDict.ContainsKey(brgItemId))
			{
				m_AddBreakItemBrgDataDict.Remove(brgItemId);
			}
		}
		else
		{
			AzurWorld.breakableItemMgr?.UnregisterArtObj(brgItemId);
			Singleton<BrgManager>.Get().RemoveAoiObj(brgItemId);
		}
	}

	public void OnBatchAddBrgId(int brgItemId, Matrix4x4 matrix4X4)
	{
		if (m_UseBatch)
		{
			if (!m_AddBreakItemBrgDataDict.TryAdd(brgItemId, matrix4X4))
			{
				m_AddBreakItemBrgDataDict.set_Item(brgItemId, matrix4X4);
			}
			if (m_RemoveBreakItemBrgAoiIdList.Contains(brgItemId))
			{
				m_RemoveBreakItemBrgAoiIdList.Remove(brgItemId);
			}
		}
		else
		{
			AzurWorld.breakableItemMgr?.RegisterArtObj(brgItemId);
			Singleton<BrgManager>.Get().AddAoiObj(brgItemId, matrix4X4);
		}
	}

	public void OnBatchUpdateBrgPos(int brgItemId, Matrix4x4 matrix4X4)
	{
		if (m_UseBatch)
		{
			if (!m_UpdateBreakItemBrgDataDict.TryAdd(brgItemId, matrix4X4))
			{
				m_UpdateBreakItemBrgDataDict.set_Item(brgItemId, matrix4X4);
			}
		}
		else
		{
			Singleton<BrgManager>.Get().UpdateAoiPos(brgItemId, matrix4X4);
		}
	}

	private void BatchHandleBrgData()
	{
		HandleBatchRemoveBrgObjs();
		HandleBatchAddBrgObjs();
	}

	public void OnExportBatchAddBrgObjs()
	{
		HandleBatchAddBrgObjs();
	}

	private void HandleBatchAddBrgObjs()
	{
		if (m_AddBreakItemBrgDataDict.Count <= 0)
		{
			return;
		}
		NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_AddBreakItemBrgDataDict.Count, Allocator.TempJob, "HomeModule_BRG_Item");
		NativeArray<Matrix4x4> arr2 = NativeTagFactory.CreateArray<Matrix4x4>(m_AddBreakItemBrgDataDict.Count, Allocator.TempJob, "HomeModule_BRG_Item");
		int num = 0;
		foreach (KeyValuePair<int, Matrix4x4> item in m_AddBreakItemBrgDataDict)
		{
			arr.set_Item(num, item.Key);
			arr2.set_Item(num, item.Value);
			AzurWorld.breakableItemMgr?.RegisterArtObj(arr.get_Item(num));
			num++;
		}
		Singleton<BrgManager>.Get().AddAoiObjs(arr, arr2);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
		m_AddBreakItemBrgDataDict.Clear();
	}

	public void OnBatchUpdateBrgObjs()
	{
		HandleBatchUpdateBrgObjs();
	}

	private void HandleBatchUpdateBrgObjs()
	{
		if (m_UpdateBreakItemBrgDataDict.Count <= 0)
		{
			return;
		}
		NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_UpdateBreakItemBrgDataDict.Count, Allocator.TempJob, "HomeModule_BRG_Update");
		NativeArray<Matrix4x4> arr2 = NativeTagFactory.CreateArray<Matrix4x4>(m_UpdateBreakItemBrgDataDict.Count, Allocator.TempJob, "HomeModule_BRG_Update");
		int num = 0;
		foreach (KeyValuePair<int, Matrix4x4> item in m_UpdateBreakItemBrgDataDict)
		{
			arr.set_Item(num, item.Key);
			arr2.set_Item(num, item.Value);
			num++;
		}
		Singleton<BrgManager>.Get().BatchUpdateAoiPos(arr, arr2);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
		m_UpdateBreakItemBrgDataDict.Clear();
	}

	public void OnExportBatchRemove()
	{
		HandleBatchRemoveBrgObjs();
	}

	private void HandleBatchRemoveBrgObjs()
	{
		if (m_RemoveBreakItemBrgAoiIdList.Count > 0)
		{
			NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_RemoveBreakItemBrgAoiIdList.Count, Allocator.TempJob, "HomeModule_BRG_BreakableItem");
			for (int i = 0; i < m_RemoveBreakItemBrgAoiIdList.Count; i++)
			{
				int value = m_RemoveBreakItemBrgAoiIdList.get_Item(i);
				arr.set_Item(i, value);
				AzurWorld.breakableItemMgr?.UnregisterArtObj(arr.get_Item(i));
			}
			Singleton<BrgManager>.Get().RemoveAoiObjs(arr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
			m_RemoveBreakItemBrgAoiIdList.Clear();
		}
	}

	public void OnBatchShowBrgId(int brgItemId)
	{
		if (m_UseBatch)
		{
			if (!m_ShowBrgAoiIdList.Contains(brgItemId))
			{
				m_ShowBrgAoiIdList.Add(brgItemId);
			}
			m_HideBrgAoiIdList.Remove(brgItemId);
		}
		else
		{
			Singleton<BrgManager>.Get().SetAoiVisible(brgItemId, visible: true);
		}
	}

	public void OnBatchHideBrgId(int brgItemId)
	{
		if (m_UseBatch)
		{
			if (!m_HideBrgAoiIdList.Contains(brgItemId))
			{
				m_HideBrgAoiIdList.Add(brgItemId);
			}
			m_ShowBrgAoiIdList.Remove(brgItemId);
		}
		else
		{
			Singleton<BrgManager>.Get().SetAoiVisible(brgItemId, visible: false);
		}
	}

	public void OnBatchSetBrgVisible(int brgItemId, bool visible)
	{
		if (visible)
		{
			OnBatchShowBrgId(brgItemId);
		}
		else
		{
			OnBatchHideBrgId(brgItemId);
		}
	}

	public void OnExportBatchVisible()
	{
		HandleBatchSetBrgVisible();
	}

	private void HandleBatchSetBrgVisible()
	{
		if (m_ShowBrgAoiIdList.Count > 0)
		{
			NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_ShowBrgAoiIdList.Count, Allocator.TempJob, "HomeModule_BRG_Show");
			for (int i = 0; i < m_ShowBrgAoiIdList.Count; i++)
			{
				arr.set_Item(i, m_ShowBrgAoiIdList.get_Item(i));
			}
			Singleton<BrgManager>.Get().SetAoiVisible(arr, visible: true);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
			m_ShowBrgAoiIdList.Clear();
		}
		if (m_HideBrgAoiIdList.Count > 0)
		{
			NativeArray<int> arr2 = NativeTagFactory.CreateArray<int>(m_HideBrgAoiIdList.Count, Allocator.TempJob, "HomeModule_BRG_Hide");
			for (int j = 0; j < m_HideBrgAoiIdList.Count; j++)
			{
				arr2.set_Item(j, m_HideBrgAoiIdList.get_Item(j));
			}
			Singleton<BrgManager>.Get().SetAoiVisible(arr2, visible: false);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
			m_HideBrgAoiIdList.Clear();
		}
	}
}
