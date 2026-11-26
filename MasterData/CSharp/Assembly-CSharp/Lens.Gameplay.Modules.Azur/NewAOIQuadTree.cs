using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using NativeTrees;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class NewAOIQuadTree
{
	private readonly struct QuarterSizeBounds(float2 nodeCenter, float2 nodeQuarterSize)
	{
		public readonly float2 nodeCenter = nodeCenter;

		public readonly float2 nodeQuarterSize = nodeQuarterSize;

		public static QuarterSizeBounds GetQuad(in QuarterSizeBounds parent, int index)
		{
			return new QuarterSizeBounds(parent.nodeCenter + QuadCenterOffsets[index] * parent.nodeQuarterSize, 0.5f * parent.nodeQuarterSize);
		}
	}

	private CommonPool<AOICalcData> m_ObjPool = CommonPool<AOICalcData>.CreateInstance(new PoolSetting
	{
		maxCacheCount = 50,
		minKeepCount = 50
	});

	private Dictionary<uint, List<AOICalcData>> m_ItemDict = new Dictionary<uint, List<AOICalcData>>();

	private Dictionary<int, uint> m_Item2NodeIdDict = new Dictionary<int, uint>();

	private Dictionary<int, List<uint>> m_Item2NodeIdListDict = new Dictionary<int, List<uint>>();

	private Dictionary<int, AOICalcData> m_AllItemDict = new Dictionary<int, AOICalcData>();

	private HashSet<int> m_IdSet = new HashSet<int>();

	private List<AOICalcOutput> m_ThisFrameChangedItemList = new List<AOICalcOutput>();

	private List<AOICalcOutput> m_LastFrameNeedCheckItemList = new List<AOICalcOutput>();

	private int m_InvisibleHeight;

	private int m_AlwaysShowCheckRange;

	private AABB2D m_Bounds;

	private float2 m_BoundsCenter;

	private float2 m_BoundsExtents;

	private float2 m_BoundsQuarterSize;

	private int m_MaxDepth;

	private List<AOICalcData> m_AlwaysList = new List<AOICalcData>();

	private List<AOICalcData> m_SlientPosChangeList = new List<AOICalcData>();

	private Dictionary<int, List<AOICalcData>> m_ParentDict = new Dictionary<int, List<AOICalcData>>();

	private Dictionary<int, AOIExcludeRangeData> m_ExcludeRangeDict = new Dictionary<int, AOIExcludeRangeData>();

	private static int m_ExcludeRangeId;

	private Stack<List<AOICalcData>> m_LocalListPool = new Stack<List<AOICalcData>>();

	private Stack<List<uint>> m_LocalUnitListPool = new Stack<List<uint>>();

	private List<AOICalcOutput> m_ExcludeItemList = new List<AOICalcOutput>();

	private List<AOICalcData> m_TempItemList = new List<AOICalcData>();

	private static readonly int[] QuadMasks = new int[4] { 3, 6, 9, 12 };

	private WorldAOIMgr m_AOIMgr;

	private object m_Object = new object();

	private ulong m_FrameCount;

	private readonly object m_PendingGate = new object();

	private Dictionary<int, AABB2D> m_PendingBoundsFront = new Dictionary<int, AABB2D>(64);

	private Dictionary<int, AABB2D> m_PendingBoundsBack = new Dictionary<int, AABB2D>(64);

	private Dictionary<int, Vector3> m_PendingPosFront = new Dictionary<int, Vector3>(64);

	private Dictionary<int, Vector3> m_PendingPosBack = new Dictionary<int, Vector3>(64);

	private static readonly float2[] QuadCenterOffsets = new float2[4]
	{
		new float2(-1f, -1f),
		new float2(1f, -1f),
		new float2(-1f, 1f),
		new float2(1f, 1f)
	};

	public bool IsInitialized => m_AOIMgr != null;

	private List<uint> GetUnitList()
	{
		if (m_LocalUnitListPool.Count <= 0)
		{
			return new List<uint>();
		}
		return m_LocalUnitListPool.Pop();
	}

	private void ReleaseList(List<uint> list)
	{
		list.Clear();
		m_LocalUnitListPool.Push(list);
	}

	private List<AOICalcData> GetList()
	{
		if (m_LocalListPool.Count <= 0)
		{
			return new List<AOICalcData>();
		}
		return m_LocalListPool.Pop();
	}

	private void ReleaseList(List<AOICalcData> list)
	{
		list.Clear();
		m_LocalListPool.Push(list);
	}

	public void Init(Vector3 centerPos, float range, int maxDepth, WorldAOIMgr aoiMgr)
	{
		lock (m_Object)
		{
			m_AOIMgr = aoiMgr;
			m_Bounds = new AABB2D(centerPos, range);
			m_MaxDepth = maxDepth;
			m_BoundsCenter = m_Bounds.Center;
			m_BoundsExtents = m_Bounds.Size / 2f;
			m_BoundsQuarterSize = m_BoundsExtents / 2f;
			foreach (KeyValuePair<uint, List<AOICalcData>> item in m_ItemDict)
			{
				item.Value.Clear();
				ReleaseList(item.Value);
			}
			m_TempItemList.AddRange(m_AllItemDict.Values);
			m_AllItemDict.Clear();
			m_ItemDict.Clear();
			m_Item2NodeIdDict.Clear();
			foreach (KeyValuePair<int, List<uint>> item2 in m_Item2NodeIdListDict)
			{
				ReleaseList(item2.Value);
			}
			m_Item2NodeIdListDict.Clear();
			m_IdSet.Clear();
			m_ThisFrameChangedItemList.Clear();
			m_LastFrameNeedCheckItemList.Clear();
			m_AlwaysList.Clear();
			m_SlientPosChangeList.Clear();
			m_ParentDict.Clear();
			m_ExcludeRangeDict.Clear();
			m_ExcludeItemList.Clear();
			lock (m_PendingGate)
			{
				m_PendingBoundsFront.Clear();
				m_PendingBoundsBack.Clear();
				m_PendingPosFront.Clear();
				m_PendingPosBack.Clear();
			}
			InitQuad(1u, 0);
			foreach (AOICalcData tempItem in m_TempItemList)
			{
				AddItem(tempItem);
				m_AllItemDict.set_Item(tempItem.sId, tempItem);
			}
			m_TempItemList.Clear();
			m_AlwaysShowCheckRange = TDGameTable.QueryInt(ConstType.AOI_ALWAYS_SHOW_RANGE, 1024);
		}
	}

	public void Clear()
	{
		lock (m_Object)
		{
			m_AllItemDict.Clear();
			m_ItemDict.Clear();
			m_Item2NodeIdDict.Clear();
			foreach (KeyValuePair<int, List<uint>> item in m_Item2NodeIdListDict)
			{
				ReleaseList(item.Value);
			}
			m_Item2NodeIdListDict.Clear();
			m_IdSet.Clear();
			m_ThisFrameChangedItemList.Clear();
			m_LastFrameNeedCheckItemList.Clear();
			m_AlwaysList.Clear();
			m_SlientPosChangeList.Clear();
			m_ParentDict.Clear();
			m_ExcludeRangeDict.Clear();
			m_ExcludeItemList.Clear();
			m_TempItemList.Clear();
			lock (m_PendingGate)
			{
				m_PendingBoundsFront.Clear();
				m_PendingBoundsBack.Clear();
				m_PendingPosFront.Clear();
				m_PendingPosBack.Clear();
			}
		}
	}

	public void OnVisit(Vector3 probePos)
	{
		lock (m_Object)
		{
			ApplyPendingBounds();
			AOICalcInputParam checkData = PrepareCalcInputParam(probePos);
			ReAddPosChangeList();
			for (int i = 0; i < m_AlwaysList.Count; i++)
			{
				AOICalcData aOICalcData = m_AlwaysList.get_Item(i);
				aOICalcData.Bounds = m_AOIMgr.GetBounds(aOICalcData.sId);
				bool curVisible = AOIHelper.CalcDist(in checkData, aOICalcData, m_InvisibleHeight);
				OnVisibleChange(in checkData.alwaysRange, aOICalcData, curVisible);
			}
			for (int j = 0; j < m_SlientPosChangeList.Count; j++)
			{
				AOICalcData aOICalcData2 = m_SlientPosChangeList.get_Item(j);
				aOICalcData2.Bounds = m_AOIMgr.GetBounds(aOICalcData2.sId);
				bool curVisible2 = AOIHelper.CalcDist(in checkData, aOICalcData2, m_InvisibleHeight);
				OnVisibleChange(in checkData.range, aOICalcData2, curVisible2);
			}
			QuarterSizeBounds quarterSizeBounds = new QuarterSizeBounds(m_BoundsCenter, m_BoundsQuarterSize);
			RangeNext(checkData, 1u, in quarterSizeBounds, 0);
			ReCalcLastDirtyList(in checkData);
			CalcParentDict(checkData);
			CalcExcludeList();
			bool suc = m_AOIMgr.OnThreadCalcEnd(checkData.range, in m_ThisFrameChangedItemList);
			FillNeedCheckList(suc);
		}
	}

	public void CalcImmediately(int sId, Vector3 probePos)
	{
		lock (m_Object)
		{
			ApplyPendingBounds();
			AOICalcInputParam checkData = PrepareCalcInputParam(probePos);
			m_ExcludeItemList.Clear();
			if (TryGetData(sId, out var data))
			{
				if (!data.isAlways && !data.slientPosChanged && data.isPosChanged)
				{
					data.Bounds = m_AOIMgr.GetBounds(sId);
					m_AllItemDict.set_Item(sId, data);
					ReAdd(data);
				}
				bool curVisible = AOIHelper.CalcDist(in checkData, data, m_InvisibleHeight);
				OnVisibleChange(in checkData.range, data, curVisible);
				CalcExcludeList();
				m_AOIMgr.OnThreadCalcEnd(checkData.range, in m_ThisFrameChangedItemList);
			}
		}
	}

	public void RefreshPosChangeFlag(int sId, bool posChangeFlag)
	{
		lock (m_Object)
		{
			if (!TryGetData(sId, out var data))
			{
				return;
			}
			data.isPosChanged = posChangeFlag;
			bool flag = false;
			for (int i = 0; i < m_LastFrameNeedCheckItemList.Count; i++)
			{
				if (m_LastFrameNeedCheckItemList.get_Item(i).sId == sId)
				{
					flag = true;
					m_LastFrameNeedCheckItemList.set_Item(i, new AOICalcOutput(data));
					break;
				}
			}
			if (!flag)
			{
				m_LastFrameNeedCheckItemList.Add(new AOICalcOutput(data));
			}
		}
	}

	public bool SetParent(int src, int parentId)
	{
		lock (m_Object)
		{
			if (!TryGetData(src, out var data))
			{
				return false;
			}
			parentId = Math.Max(parentId, 0);
			if (src == parentId)
			{
				MJLog.LogError("[AOI_DEBUG][Parent] Item cannot be its own parent [{0}]", src, ELogModule.AOI);
				return false;
			}
			if (data.parentId == parentId)
			{
				return true;
			}
			if (!IsParentRelationValid(data, parentId))
			{
				return false;
			}
			RemoveParentMapping(data);
			data.parentId = parentId;
			data.Bounds = m_AOIMgr.GetBounds(src);
			ReAdd(data);
			return true;
		}
	}

	private bool IsParentRelationValid(AOICalcData data, int parentId)
	{
		if (parentId <= 0)
		{
			return true;
		}
		if (data.sId == parentId)
		{
			MJLog.LogError("[AOI_DEBUG][Parent] Item cannot be its own parent [{0}]", data.sId, ELogModule.AOI);
			return false;
		}
		if (data.isAlways || data.slientPosChanged)
		{
			MJLog.LogError("[AOI_DEBUG][Parent] Child cannot be always or silent [{0}][{1}][{2}]", data.sId, data.isAlways, data.slientPosChanged, ELogModule.AOI);
			return false;
		}
		if (m_ParentDict.TryGetValue(data.sId, out var value) && value.Count > 0)
		{
			MJLog.LogError("[AOI_DEBUG][Parent] Parent cannot become a child [{0}][{1}]", data.sId, parentId, ELogModule.AOI);
			return false;
		}
		if (m_AllItemDict.TryGetValue(parentId, out var value2) && value2.parentId > 0)
		{
			MJLog.LogError("[AOI_DEBUG][Parent] Multi-level parent relation is not supported [{0}][{1}][{2}]", data.sId, parentId, value2.parentId, ELogModule.AOI);
			return false;
		}
		return true;
	}

	private void RemoveParentMapping(AOICalcData data)
	{
		int parentId = data.parentId;
		if (parentId > 0 && m_ParentDict.TryGetValue(parentId, out var value))
		{
			value.Remove(data);
			if (value.Count == 0)
			{
				m_ParentDict.Remove(parentId);
			}
		}
	}

	public void RefreshBounds(int sId, AABB2D bounds)
	{
		lock (m_PendingGate)
		{
			m_PendingBoundsFront.set_Item(sId, bounds);
		}
	}

	public void RefreshBounds(int sId, Vector3 pos)
	{
		lock (m_PendingGate)
		{
			m_PendingPosFront.set_Item(sId, pos);
		}
	}

	private void ApplyPendingBounds()
	{
		Dictionary<int, AABB2D> pendingBoundsFront;
		Dictionary<int, Vector3> pendingPosFront;
		lock (m_PendingGate)
		{
			pendingBoundsFront = m_PendingBoundsFront;
			m_PendingBoundsFront = m_PendingBoundsBack;
			m_PendingBoundsBack = pendingBoundsFront;
			pendingPosFront = m_PendingPosFront;
			m_PendingPosFront = m_PendingPosBack;
			m_PendingPosBack = pendingPosFront;
		}
		if (pendingBoundsFront.Count > 0)
		{
			foreach (KeyValuePair<int, AABB2D> item in pendingBoundsFront)
			{
				ApplyBoundsNow(item.Key, item.Value);
			}
			pendingBoundsFront.Clear();
		}
		if (pendingPosFront.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, Vector3> item2 in pendingPosFront)
		{
			ApplyPosNow(item2.Key, item2.Value);
		}
		pendingPosFront.Clear();
	}

	private void ApplyBoundsNow(int sId, AABB2D bounds)
	{
		if (TryGetData(sId, out var data))
		{
			data.Bounds = bounds;
			ReAdd(data);
		}
	}

	private void ApplyPosNow(int sId, Vector3 pos)
	{
		if (TryGetData(sId, out var data))
		{
			data.Bounds = new AABB2D(pos, data.Bounds.range);
			ReAdd(data);
		}
	}

	public void SetIgnoreHeight(int sId, bool iHeight)
	{
		lock (m_Object)
		{
			if (TryGetData(sId, out var data))
			{
				data.SetIgnoreHeight(iHeight);
			}
		}
	}

	public void SetHeightDist(int sId, int dist)
	{
		lock (m_Object)
		{
			if (TryGetData(sId, out var data))
			{
				data.SetHeightDist(dist);
			}
		}
	}

	public bool TryGetData(int sId, out AOICalcData data)
	{
		if (m_AllItemDict.TryGetValue(sId, out data))
		{
			return true;
		}
		return false;
	}

	public int AddExcludeRange(EAOIExcludeType exType, int exId, Vector3 centerPos, float range, float height, EAOIExcludeMode excludeMode = EAOIExcludeMode.Cache)
	{
		lock (m_Object)
		{
			m_ExcludeRangeId++;
			m_ExcludeRangeDict.set_Item(m_ExcludeRangeId, new AOIExcludeRangeData
			{
				excludeType = exType,
				typeId = exId,
				bounds = new AABB2D(centerPos, range),
				height = height,
				excludeMode = excludeMode
			});
			return m_ExcludeRangeId;
		}
	}

	public bool RemoveExcludeRange(int id)
	{
		lock (m_Object)
		{
			return m_ExcludeRangeDict.Remove(id);
		}
	}

	public IReadOnlyDictionary<int, AOICalcData> GetAllItemDict()
	{
		return m_AllItemDict;
	}

	public bool AddItem(AOIItemBase item)
	{
		lock (m_Object)
		{
			if (item == null)
			{
				return false;
			}
			int sID = item.GetSID();
			if (sID == 0)
			{
				MJLog.LogError("AddItem sId is zero [{0}] [{1}]", item, sID);
				return false;
			}
			if (!m_AllItemDict.ContainsKey(sID))
			{
				AOICalcData aOICalcData = m_ObjPool.Get();
				aOICalcData.Init(item);
				AddItem(aOICalcData);
				m_AllItemDict.set_Item(sID, aOICalcData);
				return true;
			}
			return false;
		}
	}

	public bool AddItem(int sId, AABB2D b, bool iPosChange = false, bool iPlayerRange = false, EAOICalcType cType = EAOICalcType.Rect, bool iHeight = false, int hDist = 0, bool isAlways = false, bool slientPosChange = false)
	{
		lock (m_Object)
		{
			if (!m_AllItemDict.ContainsKey(sId))
			{
				AOICalcData aOICalcData = m_ObjPool.Get();
				aOICalcData.Init(sId, b, iPosChange, iPlayerRange, cType, iHeight, hDist, isAlways, slientPosChange);
				AddItem(aOICalcData);
				m_AllItemDict.set_Item(sId, aOICalcData);
				return true;
			}
			return false;
		}
	}

	public bool RemoveItem(IAOIItem item)
	{
		lock (m_Object)
		{
			if (item == null)
			{
				return false;
			}
			int sID = item.GetSID();
			if (sID == 0)
			{
				return false;
			}
			if (!m_AllItemDict.Remove(sID, out var value) || value == null)
			{
				return false;
			}
			TryRemoveItem(value);
			value.Reset2Cache();
			m_ObjPool.Recycle(value);
			return true;
		}
	}

	public bool RemoveItem(int sId)
	{
		lock (m_Object)
		{
			if (!m_AllItemDict.Remove(sId, out var value))
			{
				return false;
			}
			TryRemoveItem(value);
			if (value != null)
			{
				value.Reset2Cache();
				m_ObjPool.Recycle(value);
				return true;
			}
			return false;
		}
	}

	private void CalcParentDict(AOICalcInputParam checkData)
	{
		foreach (KeyValuePair<int, List<AOICalcData>> item in m_ParentDict)
		{
			bool flag = false;
			if (m_AllItemDict.TryGetValue(item.Key, out var value))
			{
				flag = value.isVisible;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				AOICalcData aOICalcData = item.Value.get_Item(i);
				aOICalcData.Bounds = m_AOIMgr.GetBounds(aOICalcData.sId);
				bool flag2 = AOIHelper.CalcDist(in checkData, aOICalcData, m_InvisibleHeight);
				bool curVisible = flag & flag2;
				OnVisibleChange(in checkData.range, aOICalcData, curVisible);
			}
		}
	}

	private void ReAddPosChangeList()
	{
		for (int i = 0; i < m_LastFrameNeedCheckItemList.Count; i++)
		{
			int sId = m_LastFrameNeedCheckItemList.get_Item(i).sId;
			if (sId != 0 && m_AllItemDict.TryGetValue(sId, out var value) && !value.isAlways && !value.slientPosChanged && value.parentId <= 0 && value.isPosChanged)
			{
				value.Bounds = m_AOIMgr.GetBounds(sId);
				m_AllItemDict.set_Item(sId, value);
				ReAdd(value);
			}
		}
	}

	private void ReCalcLastDirtyList(in AOICalcInputParam checkData)
	{
		for (int i = 0; i < m_LastFrameNeedCheckItemList.Count; i++)
		{
			int sId = m_LastFrameNeedCheckItemList.get_Item(i).sId;
			if (sId != 0 && !IsInChanged(sId) && m_AllItemDict.TryGetValue(sId, out var value) && value.parentId <= 0)
			{
				bool curVisible = AOIHelper.CalcDist(in checkData, value, m_InvisibleHeight);
				OnVisibleChange(in checkData.range, value, curVisible, forceRefresh: true);
			}
		}
	}

	private void CalcExcludeList()
	{
		foreach (KeyValuePair<int, AOIExcludeRangeData> item in m_ExcludeRangeDict)
		{
			AOIExcludeRangeData value = item.Value;
			bool isCacheExcluded = value.excludeMode == EAOIExcludeMode.Cache;
			for (int num = m_ThisFrameChangedItemList.Count - 1; num >= 0; num--)
			{
				AOICalcOutput aOICalcOutput = m_ThisFrameChangedItemList.get_Item(num);
				if (TryGetData(aOICalcOutput.sId, out var data) && AOIHelper.IsItemShouldCreateByLevel(aOICalcOutput.aoiLevel) && (data.excludeType != value.excludeType || data.excludeId != value.typeId))
				{
					float num2 = Mathf.Abs(value.bounds.Pos.y - data.Bounds.Pos.y);
					float num3 = ((value.height == 0f) ? 5f : value.height);
					if (Vector2.Distance(value.bounds.Center, data.Bounds.Center) < value.bounds.range && num2 < num3)
					{
						bool flag = !aOICalcOutput.isExcluded;
						aOICalcOutput.isExcluded = true;
						aOICalcOutput.isCacheExcluded = isCacheExcluded;
						aOICalcOutput.excludeType = value.excludeType;
						m_ThisFrameChangedItemList.set_Item(num, aOICalcOutput);
						if (flag)
						{
							m_ExcludeItemList.Add(aOICalcOutput);
						}
					}
				}
			}
		}
	}

	private void FillNeedCheckList(bool suc)
	{
		if (!suc)
		{
			return;
		}
		m_LastFrameNeedCheckItemList.Clear();
		for (int i = 0; i < m_ThisFrameChangedItemList.Count; i++)
		{
			AOICalcOutput item = m_ThisFrameChangedItemList.get_Item(i);
			int sId = item.sId;
			if (sId != 0 && m_AllItemDict.TryGetValue(sId, out var value) && (AOIHelper.IsItemNeedUpdate(m_AOIMgr.GetRealAOILevel(value.sId)) || m_AOIMgr.IsBlockByCond(value.sId) || m_AOIMgr.IsEntityCreated(value.sId)))
			{
				m_LastFrameNeedCheckItemList.Add(item);
			}
		}
		for (int j = 0; j < m_ExcludeItemList.Count; j++)
		{
			AOICalcOutput item2 = m_ExcludeItemList.get_Item(j);
			bool flag = false;
			for (int k = 0; k < m_LastFrameNeedCheckItemList.Count; k++)
			{
				if (m_LastFrameNeedCheckItemList.get_Item(k).sId == item2.sId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				m_LastFrameNeedCheckItemList.Add(item2);
			}
		}
		m_ExcludeItemList.Clear();
	}

	private AOICalcInputParam PrepareCalcInputParam(Vector3 probePos)
	{
		AOICalcInputParam result = default;
		int aOIVisibleRange = m_AOIMgr.RangeGetter.GetAOIVisibleRange();
		result.range = new AABB2D(probePos, aOIVisibleRange);
		result.noRange = new AABB2D(probePos, 0f);
		result.alwaysRange = new AABB2D(probePos, m_AlwaysShowCheckRange);
		result.rangeScale = WorldAOIMgr.AOIRangeScale;
		m_ThisFrameChangedItemList.Clear();
		m_IdSet.Clear();
		result.camView = m_AOIMgr.GetCameraViewData();
		m_InvisibleHeight = m_AOIMgr.RangeGetter.GetQualityData().invisibleHeight;
		return result;
	}

	private bool IsInChanged(int sId)
	{
		return m_IdSet.Contains(sId);
	}

	private void AddItem(AOICalcData data)
	{
		data.parentId = Math.Max(data.parentId, 0);
		if (!IsParentRelationValid(data, data.parentId))
		{
			data.parentId = 0;
		}
		if (data.isAlways)
		{
			if (!m_AlwaysList.Contains(data))
			{
				m_AlwaysList.Add(data);
			}
		}
		else if (data.slientPosChanged)
		{
			if (!m_SlientPosChangeList.Contains(data))
			{
				m_SlientPosChangeList.Add(data);
			}
		}
		else if (data.parentId > 0)
		{
			if (!m_ParentDict.TryGetValue(data.parentId, out var value))
			{
				value = new List<AOICalcData>();
				m_ParentDict.set_Item(data.parentId, value);
			}
			if (!value.Contains(data))
			{
				value.Add(data);
			}
		}
		else
		{
			InsertNext(1u, data, new QuarterSizeBounds(m_BoundsCenter, m_BoundsQuarterSize), 0);
		}
	}

	private bool Range(in AOICalcInputParam checkData, uint nodeId, in QuarterSizeBounds quarterSizeBounds, List<AOICalcData> itemList, int depth)
	{
		for (int i = 0; i < itemList.Count; i++)
		{
			AOICalcData aOICalcData = itemList.get_Item(i);
			if (aOICalcData.sId != 0 && !aOICalcData.isAlways && !aOICalcData.slientPosChanged && aOICalcData.parentId <= 0)
			{
				bool curVisible = AOIHelper.CalcDist(in checkData, aOICalcData, m_InvisibleHeight);
				OnVisibleChange(in checkData.range, aOICalcData, curVisible);
			}
		}
		if (depth == m_MaxDepth)
		{
			return true;
		}
		return RangeNext(checkData, nodeId, in quarterSizeBounds, depth);
	}

	private void OnVisibleChange(in AABB2D range, AOICalcData data, bool curVisible, bool forceRefresh = false)
	{
		if (data == null)
		{
			return;
		}
		int sId = data.sId;
		if ((forceRefresh | curVisible) || data.isVisible)
		{
			data.isVisible = curVisible;
			if (!IsInChanged(sId))
			{
				EAOILevel aoiLevel = AOIHelper.CalcAOILevel(curVisible, data.dist2D);
				_ = data.aoiLevel;
				data.aoiLevel = aoiLevel;
				AOICalcOutput item = new AOICalcOutput(data);
				m_IdSet.Add(data.sId);
				m_ThisFrameChangedItemList.Add(item);
			}
		}
	}

	private bool RangeNext(AOICalcInputParam checkData, uint nodeId, in QuarterSizeBounds quarterSizeBounds, int parentDepth)
	{
		parentDepth++;
		AABB2D AABB2D = ((checkData.rangeScale > 1f) ? new AABB2D(checkData.range.Pos, checkData.range.range * checkData.rangeScale) : checkData.range);
		int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, in AABB2D);
		for (int i = 0; i < 4; i++)
		{
			int num = QuadMasks[i];
			if ((boundsMask & num) == num)
			{
				uint quadId = GetQuadId(nodeId, i);
				if (m_ItemDict.TryGetValue(quadId, out var value) && !Range(in checkData, quadId, QuarterSizeBounds.GetQuad(in quarterSizeBounds, i), value, parentDepth))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void InsertNext(uint nodeId, AOICalcData data, QuarterSizeBounds quarterSizeBounds, int parentDepth)
	{
		if (data == null)
		{
			return;
		}
		AABB2D AABB2D = data.Bounds;
		parentDepth++;
		int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, in AABB2D);
		for (int i = 0; i < 4; i++)
		{
			int num = QuadMasks[i];
			if ((boundsMask & num) == num)
			{
				uint quadId = GetQuadId(nodeId, i);
				if (parentDepth < m_MaxDepth)
				{
					QuarterSizeBounds quad = QuarterSizeBounds.GetQuad(in quarterSizeBounds, i);
					InsertNext(quadId, data, quad, parentDepth);
				}
				else
				{
					InsertCurDepth(quadId, data);
				}
			}
		}
	}

	private bool TryAddItem(AOICalcData data, uint nodeId)
	{
		if (data == null)
		{
			return false;
		}
		int sId = data.sId;
		if (sId == 0)
		{
			MJLog.LogError("TryAddItem sId is zero [{0}]", sId);
			return false;
		}
		if (m_Item2NodeIdListDict.TryGetValue(sId, out var value))
		{
			if (!value.Contains(nodeId))
			{
				value.Add(nodeId);
				return true;
			}
			return false;
		}
		if (m_Item2NodeIdDict.TryGetValue(sId, out var value2) && value2 == nodeId)
		{
			return false;
		}
		if (m_Item2NodeIdDict.Remove(sId, out value2))
		{
			value = GetUnitList();
			value.Clear();
			m_Item2NodeIdListDict.set_Item(sId, value);
			value.Add(nodeId);
			value.Add(value2);
			return false;
		}
		m_Item2NodeIdDict.set_Item(sId, nodeId);
		return true;
	}

	private void ReAdd(AOICalcData data)
	{
		TryRemoveItem(data);
		AddItem(data);
	}

	private void TryRemoveItem(AOICalcData data)
	{
		if (data == null)
		{
			return;
		}
		if (m_AlwaysList.Contains(data))
		{
			m_AlwaysList.Remove(data);
		}
		if (m_SlientPosChangeList.Contains(data))
		{
			m_SlientPosChangeList.Remove(data);
		}
		RemoveParentMapping(data);
		int sId = data.sId;
		if (m_Item2NodeIdDict.Remove(sId, out var value))
		{
			if (m_ItemDict.TryGetValue(value, out var value2))
			{
				value2.Remove(data);
			}
		}
		else
		{
			if (!m_Item2NodeIdListDict.Remove(sId, out var value3))
			{
				return;
			}
			foreach (uint item in value3)
			{
				if (m_ItemDict.TryGetValue(item, out var value4))
				{
					value4.Remove(data);
				}
			}
			ReleaseList(value3);
		}
	}

	private void InitQuad(uint nodeId, int parentDepth)
	{
		parentDepth++;
		if (parentDepth <= m_MaxDepth)
		{
			for (int i = 0; i < 4; i++)
			{
				uint quadId = GetQuadId(nodeId, i);
				List<AOICalcData> list = GetList();
				list.Clear();
				m_ItemDict.set_Item(quadId, list);
				InitQuad(quadId, parentDepth);
			}
		}
	}

	private void InsertCurDepth(uint nodeId, AOICalcData data)
	{
		if (m_ItemDict.TryGetValue(nodeId, out var value) && !value.Contains(data))
		{
			TryAddItem(data, nodeId);
			value.Add(data);
		}
	}

	private static uint GetQuadId(uint parent, int quadIndex)
	{
		return (parent << 2) | (uint)quadIndex;
	}

	private static int GetBoundsMask(float2 nodeCenter, in AABB2D AABB2D)
	{
		int num = math.bitmask(AABB2D.min.xyxy <= nodeCenter.xyxy) >> 2;
		int num2 = math.bitmask(AABB2D.max.xyxy >= nodeCenter.xyxy) >> 2;
		return num | (num2 << 2);
	}
}
