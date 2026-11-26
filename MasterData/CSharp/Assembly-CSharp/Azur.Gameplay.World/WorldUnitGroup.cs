using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldUnitGroup : IClass
{
	private struct SubUnitLocalOffsetCache
	{
		public Vector3 LocalOffsetPos;

		public Quaternion LocalOffsetRot;
	}

	protected List<WorldUnitGroupUnitInfoBase> m_MasterUnits;

	protected WorldUnitGroupUnitInfoBase m_PlatformUnit;

	protected Dictionary<int, WorldUnitGroupUnitInfoBase> m_SubUnits;

	private Dictionary<int, SubUnitLocalOffsetCache> m_SubUnitLocalOffsetCaches;

	public IReadOnlyList<WorldUnitGroupUnitInfoBase> MasterUnits => m_MasterUnits;

	public IReadOnlyCollection<WorldUnitGroupUnitInfoBase> SubUnits => m_SubUnits.Values;

	public int PlatformUnitWorldMapId => m_PlatformUnit?.WorldMapId ?? 0;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init()
	{
		m_MasterUnits = AzurCollectionPool<List<WorldUnitGroupUnitInfoBase>, WorldUnitGroupUnitInfoBase>.Get();
		m_SubUnits = AzurCollectionPool<Dictionary<int, WorldUnitGroupUnitInfoBase>, KeyValuePair<int, WorldUnitGroupUnitInfoBase>>.Get();
		m_SubUnitLocalOffsetCaches = AzurCollectionPool<Dictionary<int, SubUnitLocalOffsetCache>, KeyValuePair<int, SubUnitLocalOffsetCache>>.Get();
	}

	public void OnReset()
	{
		for (int i = 0; i < m_MasterUnits.Count; i++)
		{
			ClassManager.Free(m_MasterUnits.get_Item(i));
		}
		foreach (WorldUnitGroupUnitInfoBase value in m_SubUnits.Values)
		{
			ClassManager.Free(value);
		}
		m_MasterUnits.Clear();
		m_SubUnits.Clear();
		m_SubUnitLocalOffsetCaches.Clear();
		AzurCollectionPool<List<WorldUnitGroupUnitInfoBase>, WorldUnitGroupUnitInfoBase>.Release(m_MasterUnits);
		AzurCollectionPool<Dictionary<int, WorldUnitGroupUnitInfoBase>, KeyValuePair<int, WorldUnitGroupUnitInfoBase>>.Release(m_SubUnits);
		AzurCollectionPool<Dictionary<int, SubUnitLocalOffsetCache>, KeyValuePair<int, SubUnitLocalOffsetCache>>.Release(m_SubUnitLocalOffsetCaches);
		m_MasterUnits = null;
		m_SubUnits = null;
		m_SubUnitLocalOffsetCaches = null;
		m_PlatformUnit = null;
	}

	public bool RegisterMasterUnit(int worldMapId, EWorldUnitGroupUnitType unitType, bool isPlatform = false)
	{
		for (int i = 0; i < m_MasterUnits.Count; i++)
		{
			if (m_MasterUnits.get_Item(i).WorldMapId == worldMapId)
			{
				return false;
			}
		}
		if (!GetUnitInfoByType(unitType, out var unitInfo))
		{
			return false;
		}
		unitInfo.Init(worldMapId);
		m_MasterUnits.Add(unitInfo);
		if (isPlatform)
		{
			_ = m_PlatformUnit;
			m_PlatformUnit = unitInfo;
			m_SubUnitLocalOffsetCaches.Clear();
		}
		return true;
	}

	public bool RegisterSubUnit(int worldMapId, EWorldUnitGroupUnitType unitType)
	{
		if (m_SubUnits.ContainsKey(worldMapId))
		{
			return false;
		}
		if (!GetUnitInfoByType(unitType, out var unitInfo))
		{
			return false;
		}
		unitInfo.Init(worldMapId);
		m_SubUnits.Add(worldMapId, unitInfo);
		m_SubUnitLocalOffsetCaches.Remove(worldMapId);
		return true;
	}

	private bool GetUnitInfoByType(EWorldUnitGroupUnitType unitType, out WorldUnitGroupUnitInfoBase unitInfo)
	{
		unitInfo = null;
		switch (unitType)
		{
		case EWorldUnitGroupUnitType.WorldUnit:
			unitInfo = ClassManager.Get<WorldUnitGroupWorldUnitInfo>();
			break;
		case EWorldUnitGroupUnitType.PlayableUnit:
			unitInfo = ClassManager.Get<WorldUnitGroupPlayableUnitInfo>();
			break;
		}
		return unitInfo != null;
	}

	private bool TryFindMasterUnitInfo(int worldMapId, out WorldUnitGroupUnitInfoBase unitInfo)
	{
		unitInfo = null;
		for (int i = 0; i < m_MasterUnits.Count; i++)
		{
			unitInfo = m_MasterUnits.get_Item(i);
			if (unitInfo.WorldMapId == worldMapId)
			{
				return true;
			}
		}
		return false;
	}

	public void OnMasterWorldUnitCreate(int worldMapId, ulong worldUnitId)
	{
		if (TryFindMasterUnitInfo(worldMapId, out var unitInfo) && unitInfo is WorldUnitGroupWorldUnitInfo worldUnitGroupWorldUnitInfo)
		{
			worldUnitGroupWorldUnitInfo.SetWorldUnitId(worldUnitId);
		}
	}

	public void OnMasterWorldUnitDestroy(int worldMapId, ulong worldUnitId)
	{
		if (TryFindMasterUnitInfo(worldMapId, out var unitInfo) && unitInfo is WorldUnitGroupWorldUnitInfo worldUnitGroupWorldUnitInfo)
		{
			worldUnitGroupWorldUnitInfo.SetWorldUnitId(0uL);
		}
	}

	public void OnMasterInstanceCreate(int worldMapId)
	{
		bool flag = false;
		if (TryFindMasterUnitInfo(worldMapId, out var unitInfo) && !unitInfo.HasCreateInstance())
		{
			unitInfo.SetInstanceCreated(isInstanceCreated: true);
			flag = true;
		}
		if (flag)
		{
			CheckAllMasterEntityCreated();
		}
	}

	public void OnMasterInstanceDestroy(int worldMapId)
	{
		bool flag = false;
		if (TryFindMasterUnitInfo(worldMapId, out var unitInfo) && unitInfo.HasCreateInstance())
		{
			unitInfo.SetInstanceCreated(isInstanceCreated: false);
			flag = true;
		}
		if (flag)
		{
			CheckAllMasterEntityCreated();
		}
	}

	public void OnSubWorldUnitCreate(int worldMapId, ulong worldUnitId)
	{
		if (m_SubUnits.TryGetValue(worldMapId, out var value) && value is WorldUnitGroupWorldUnitInfo worldUnitGroupWorldUnitInfo)
		{
			worldUnitGroupWorldUnitInfo.SetWorldUnitId(worldUnitId);
		}
	}

	public void OnSubWorldUnitDestroy(int worldMapId, ulong worldUnitId)
	{
		if (m_SubUnits.TryGetValue(worldMapId, out var value) && value is WorldUnitGroupWorldUnitInfo worldUnitGroupWorldUnitInfo)
		{
			worldUnitGroupWorldUnitInfo.SetWorldUnitId(0uL);
		}
	}

	public void OnSubInstanceCreate(int worldMapId)
	{
		if (m_SubUnits.TryGetValue(worldMapId, out var value))
		{
			value.SetInstanceCreated(isInstanceCreated: true);
		}
	}

	public void OnSubInstanceDestroy(int worldMapId)
	{
		if (m_SubUnits.TryGetValue(worldMapId, out var value))
		{
			value.SetInstanceCreated(isInstanceCreated: false);
		}
	}

	public bool CanCreateSubInstance(int worldMapId)
	{
		if (!m_SubUnits.ContainsKey(worldMapId))
		{
			return true;
		}
		return CanCreateSubInstance();
	}

	private bool CanCreateSubInstance()
	{
		for (int i = 0; i < m_MasterUnits.Count; i++)
		{
			if (!m_MasterUnits.get_Item(i).HasCreateInstance())
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetPlatformTransform(out Transform transform)
	{
		transform = null;
		if (m_PlatformUnit == null)
		{
			return false;
		}
		return m_PlatformUnit.TryGetUnitTransform(out transform);
	}

	public bool IsSubUnitWithPlatform(int worldMapId)
	{
		if (m_PlatformUnit == null)
		{
			return false;
		}
		return m_SubUnits.ContainsKey(worldMapId);
	}

	public bool IsPlatformInstanceCreatedForSubUnit(int worldMapId)
	{
		if (!IsSubUnitWithPlatform(worldMapId))
		{
			return false;
		}
		return m_PlatformUnit.HasCreateInstance();
	}

	public bool TryGetSubUnitPlatformOffsetPos(int worldMapId, out Vector3 localOffsetPos)
	{
		localOffsetPos = Vector3.zero;
		if (!TryGetSubUnitLocalOffsetCache(worldMapId, out var localOffsetCache))
		{
			return false;
		}
		localOffsetPos = localOffsetCache.LocalOffsetPos;
		return true;
	}

	public bool TryGetSubUnitTargetPose(int worldMapId, out Vector3 targetPos, out Quaternion targetRot)
	{
		targetPos = Vector3.zero;
		targetRot = Quaternion.identity;
		if (!TryGetSubUnitLocalOffsetCache(worldMapId, out var localOffsetCache))
		{
			return false;
		}
		if (!m_PlatformUnit.TryGetUnitTransform(out var transform))
		{
			return false;
		}
		targetPos = transform.position + transform.rotation * localOffsetCache.LocalOffsetPos;
		targetRot = transform.rotation * localOffsetCache.LocalOffsetRot;
		return true;
	}

	private bool TryGetSubUnitLocalOffsetCache(int worldMapId, out SubUnitLocalOffsetCache localOffsetCache)
	{
		localOffsetCache = default;
		if (!IsSubUnitWithPlatform(worldMapId))
		{
			return false;
		}
		if (m_SubUnitLocalOffsetCaches.TryGetValue(worldMapId, out localOffsetCache))
		{
			return true;
		}
		if (!m_SubUnits.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		Vector3 originalPos = m_PlatformUnit.OriginalPos;
		Quaternion quaternion = Quaternion.Inverse(m_PlatformUnit.OriginalRot);
		localOffsetCache.LocalOffsetPos = quaternion * (value.OriginalPos - originalPos);
		localOffsetCache.LocalOffsetRot = quaternion * value.OriginalRot;
		m_SubUnitLocalOffsetCaches.Add(worldMapId, localOffsetCache);
		return true;
	}

	private void CheckAllMasterEntityCreated()
	{
		if (CanCreateSubInstance())
		{
			foreach (WorldUnitGroupUnitInfoBase value in m_SubUnits.Values)
			{
				value.InformWhenMasterInstanceAllCreated();
			}
			return;
		}
		foreach (WorldUnitGroupUnitInfoBase value2 in m_SubUnits.Values)
		{
			value2.InformWhenMasterEntityDestroyed();
		}
	}
}
