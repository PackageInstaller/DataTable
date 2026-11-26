using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Lens.Gameplay.Managers.WorldScene;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;

namespace Azur.Gameplay.Units;

public class BreakableItemMgr : BasePlay
{
	private int m_CurFrameCount;

	private const int m_FixedFrameCount = 3;

	private List<int> m_RemoveBreakItemBrgAoiIdList;

	private Dictionary<int, ulong> m_AddBreakItemUnitIdDict;

	private Dictionary<int, Matrix4x4> m_AddBreakItemBrgDataDict;

	private List<int> m_TrackedBrgAddIds;

	private List<int> m_TrackedBrgRemoveIds;

	private bool m_UseBatch = true;

	public int TrackedBrgAddCount => m_TrackedBrgAddIds?.Count ?? 0;

	public int TrackedBrgRemoveCount => m_TrackedBrgRemoveIds?.Count ?? 0;

	public void SetUseBatch(bool useBatch)
	{
		m_UseBatch = useBatch;
	}

	public void AddBatchRemoveBrgAoiId(int brgItemAoiId)
	{
		if (m_UseBatch)
		{
			m_RemoveBreakItemBrgAoiIdList.Add(brgItemAoiId);
		}
		else
		{
			WorldSceneManager.BRGProvider.RemoveBRGRender(brgItemAoiId);
		}
	}

	public void AddBatchAddBrgAoiId(ulong unitId, int brgItemAoiId, Matrix4x4 matrix4X4)
	{
		if (m_UseBatch)
		{
			if (unitId != 0)
			{
				if (!m_AddBreakItemUnitIdDict.ContainsKey(brgItemAoiId))
				{
					m_AddBreakItemUnitIdDict.Add(brgItemAoiId, unitId);
				}
				else
				{
					m_AddBreakItemUnitIdDict.set_Item(brgItemAoiId, unitId);
				}
			}
			if (!m_AddBreakItemBrgDataDict.ContainsKey(brgItemAoiId))
			{
				m_AddBreakItemBrgDataDict.Add(brgItemAoiId, matrix4X4);
			}
			else
			{
				m_AddBreakItemBrgDataDict.set_Item(brgItemAoiId, matrix4X4);
			}
		}
		else
		{
			m_TrackedBrgAddIds.Add(brgItemAoiId);
			Singleton<BrgManager>.Get().AddAoiObj(brgItemAoiId, matrix4X4);
		}
	}

	private void BatchHandleBrgData()
	{
		if (Singleton<BrgManager>.Get().Exist())
		{
			if (m_CurFrameCount == 0)
			{
				m_CurFrameCount = Time.frameCount;
			}
			if (Time.frameCount - m_CurFrameCount >= 3)
			{
				HandleBatchRemoveAoiObjs();
				HandleBatchAddAoiObjs();
				m_CurFrameCount = 0;
			}
		}
	}

	private void HandleBatchAddAoiObjs()
	{
		if (m_AddBreakItemBrgDataDict.Count <= 0)
		{
			return;
		}
		NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_AddBreakItemBrgDataDict.Count, Allocator.TempJob, "WorldUnitMgr_BreakableItem");
		NativeArray<Matrix4x4> arr2 = NativeTagFactory.CreateArray<Matrix4x4>(m_AddBreakItemBrgDataDict.Count, Allocator.TempJob, "WorldUnitMgr_BreakableItem");
		int num = 0;
		foreach (KeyValuePair<int, Matrix4x4> item in m_AddBreakItemBrgDataDict)
		{
			arr.set_Item(num, item.Key);
			arr2.set_Item(num, item.Value);
			m_TrackedBrgAddIds.Add(arr.get_Item(num));
			num++;
		}
		Singleton<BrgManager>.Get().AddAoiObjs(arr, arr2);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
		BatchAddBrgRendererComplete();
		m_AddBreakItemBrgDataDict.Clear();
	}

	private void HandleBatchRemoveAoiObjs()
	{
		if (m_RemoveBreakItemBrgAoiIdList.Count > 0)
		{
			NativeArray<int> arr = NativeTagFactory.CreateArray<int>(m_RemoveBreakItemBrgAoiIdList.Count, Allocator.TempJob, "WorldUnitMgr_BreakableItem");
			for (int i = 0; i < m_RemoveBreakItemBrgAoiIdList.Count; i++)
			{
				int num = m_RemoveBreakItemBrgAoiIdList.get_Item(i);
				arr.set_Item(i, num);
				m_AddBreakItemBrgDataDict.Remove(num);
				m_AddBreakItemUnitIdDict.Remove(num);
				m_TrackedBrgRemoveIds.Add(num);
			}
			Singleton<BrgManager>.Get().RemoveAoiObjs(arr);
			for (int j = 0; j < arr.Length; j++)
			{
				WorldSceneManager.BRGProvider.RemoveBRGRenderData(arr.get_Item(j));
			}
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
			m_RemoveBreakItemBrgAoiIdList.Clear();
		}
	}

	private void BatchAddBrgRendererComplete()
	{
		VarList varList = VarList.Get();
		foreach (KeyValuePair<int, ulong> item in m_AddBreakItemUnitIdDict)
		{
			varList.AddULong(item.Value);
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldBreakableReady, varList);
		m_AddBreakItemUnitIdDict.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		BatchHandleBrgData();
	}

	public void RegisterArtObj(int artObjId)
	{
		if (artObjId > 0)
		{
			m_TrackedBrgAddIds.Add(artObjId);
		}
	}

	public void UnregisterArtObj(int artObjId)
	{
		if (artObjId > 0)
		{
			m_TrackedBrgRemoveIds.Add(artObjId);
		}
	}

	public List<int> GetTrackedBrgAddIds()
	{
		if (m_TrackedBrgAddIds == null)
		{
			return new List<int>();
		}
		return new List<int>(m_TrackedBrgAddIds);
	}

	public List<int> GetTrackedBrgRemoveIds()
	{
		if (m_TrackedBrgRemoveIds == null)
		{
			return new List<int>();
		}
		return new List<int>(m_TrackedBrgRemoveIds);
	}

	protected override void OnCreate()
	{
		m_AddBreakItemUnitIdDict = new Dictionary<int, ulong>();
		m_AddBreakItemBrgDataDict = new Dictionary<int, Matrix4x4>();
		m_RemoveBreakItemBrgAoiIdList = new List<int>();
		m_TrackedBrgAddIds = new List<int>();
		m_TrackedBrgRemoveIds = new List<int>();
	}

	protected override void OnDispose()
	{
		m_AddBreakItemUnitIdDict?.Clear();
		m_AddBreakItemBrgDataDict?.Clear();
		m_RemoveBreakItemBrgAoiIdList?.Clear();
		m_TrackedBrgAddIds?.Clear();
		m_TrackedBrgRemoveIds?.Clear();
	}
}
