using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class AOIGroupedCollection
{
	private int m_MaxAOIDistance = 125;

	private IAOIHandler m_AOIHandler;

	private IPlayerPositionProvider m_PlayerPosition;

	private Dictionary<EAOIGroupType, AOIGroupData> m_GroupDataMap;

	private Dictionary<int, IHomeAOI> m_AllObjects;

	private Dictionary<EAOIGroupType, List<IHomeAOI>> m_ObjectGroups;

	private Dictionary<EAOIGroupType, int> m_CurrentGroupUpdateIndex;

	private Dictionary<EAOIEntityType, int> m_CurrentVisibleCountDic = new Dictionary<EAOIEntityType, int>(8);

	private int m_LastFrameIndex = -1;

	private double m_LastFrameNpcTime;

	private double m_LastFramePetTime;

	private Vector3 m_LastPlayerPos;

	public int Count => OnGetCount();

	public int VisibleCount => OnGetVisibleCount();

	public int MaxAOIDistance
	{
		get
		{
			return m_MaxAOIDistance;
		}
		set
		{
			m_MaxAOIDistance = value;
		}
	}

	public AOIGroupedCollection(IAOIHandler aoiHandler, IPlayerPositionProvider playerPositionProvider, List<AOIGroupConfig> groupConfigs, int maxAoiDistance = 125)
	{
		m_AOIHandler = aoiHandler;
		m_PlayerPosition = playerPositionProvider;
		m_MaxAOIDistance = maxAoiDistance;
		m_GroupDataMap = new Dictionary<EAOIGroupType, AOIGroupData>();
		if (groupConfigs != null)
		{
			foreach (AOIGroupConfig groupConfig in groupConfigs)
			{
				AOIGroupData value = new AOIGroupData(groupConfig, maxAoiDistance);
				m_GroupDataMap.set_Item(groupConfig.GroupType, value);
			}
		}
		m_ObjectGroups = new Dictionary<EAOIGroupType, List<IHomeAOI>>(5);
		m_AllObjects = new Dictionary<int, IHomeAOI>(100);
		m_CurrentGroupUpdateIndex = new Dictionary<EAOIGroupType, int>(5);
	}

	public List<IHomeAOI> OnGetGroupList(EAOIGroupType groupType)
	{
		if (m_ObjectGroups == null)
		{
			return null;
		}
		return m_ObjectGroups.GetValueOrDefault(groupType);
	}

	private int OnGetCurrentGroupUpdateIndex(EAOIGroupType groupType)
	{
		if (m_CurrentGroupUpdateIndex == null)
		{
			return 0;
		}
		return m_CurrentGroupUpdateIndex.GetValueOrDefault(groupType);
	}

	public bool AddItem(IHomeAOI item)
	{
		if (item == null)
		{
			MJLog.LogError("AOIGroupedCollection: 添加对象失败，对象为空", ELogModule.Home);
			return false;
		}
		if (m_AllObjects.ContainsKey(item.ObjectId))
		{
			return false;
		}
		m_AllObjects.set_Item(item.ObjectId, item);
		if (!m_ObjectGroups.TryGetValue(item.GroupType, out var value))
		{
			value = new List<IHomeAOI>((item.GroupType == EAOIGroupType.Building) ? 100 : 20);
			m_ObjectGroups.Add(item.GroupType, value);
		}
		value.Add(item);
		GetGroupData(item.GroupType)?.GetEntityData(item.EntityType)?.AddObject(item);
		item.CellPosition = GetGridPosition(item.Position);
		item.DistanceToPlayer = CalculateSquareDistance(item);
		item.IsInAOIRange = false;
		item.LodLevel = EAOILodLevel.None;
		item.OnInitAOIRange();
		return true;
	}

	public bool RemoveItem(IHomeAOI item, bool needExitAOI = true)
	{
		if (item == null || !m_AllObjects.ContainsKey(item.ObjectId))
		{
			MJLog.LogError("AOIGroupedCollection: 移除对象失败，对象为空或不存在", ELogModule.Home);
			return false;
		}
		if (item.IsInAOIRange & needExitAOI)
		{
			item.IsInAOIRange = false;
			item.OnExitAOIRange();
		}
		GetGroupData(item.GroupType)?.GetEntityData(item.EntityType)?.RemoveObject(item);
		m_AllObjects.Remove(item.ObjectId);
		if (m_ObjectGroups.TryGetValue(item.GroupType, out var value))
		{
			value.Remove(item);
		}
		return true;
	}

	public void OnForceRefreshByGroupType(EAOIGroupType groupType)
	{
		switch (groupType)
		{
		case EAOIGroupType.Building:
			OnForceUpdateWithBuild(isForceUpdate: true);
			break;
		case EAOIGroupType.NPC:
			OnForceUpdateWithNPC(isForceUpdate: true);
			break;
		case EAOIGroupType.Crop:
			OnForceUpdateWithCrop(isForceUpdate: true);
			break;
		}
	}

	public void Clear()
	{
		foreach (List<IHomeAOI> value in m_ObjectGroups.Values)
		{
			foreach (IHomeAOI item in value)
			{
				if (item.IsInAOIRange)
				{
					item.IsInAOIRange = false;
				}
			}
		}
		foreach (AOIGroupData value2 in m_GroupDataMap.Values)
		{
			foreach (AOIEntityData allEntityDatum in value2.GetAllEntityData())
			{
				allEntityDatum.ClearAll();
			}
		}
		m_AllObjects.Clear();
		m_ObjectGroups.Clear();
		m_CurrentGroupUpdateIndex.Clear();
		m_LastFrameIndex = -1;
		m_LastFrameNpcTime = 0.0;
	}

	public void UpdateByFrame(int frameIndex)
	{
		if (frameIndex != m_LastFrameIndex)
		{
			m_LastFrameIndex = frameIndex;
			if (!UpdateByFrameWithBuild(frameIndex) && !UpdateByFrameWithNPC(frameIndex) && !UpdateByFrameWithPet(frameIndex))
			{
				UpdateByFrameWithCrop(frameIndex);
				UpdateByFrameWithOther(frameIndex, EAOIGroupType.RanchDrop, executeAoi: true);
			}
		}
	}

	public bool UpdateByFrameWithBuild(int frameIndex)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Building);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		if (OnForceUpdateWithBuild())
		{
			return true;
		}
		int count = list.Count;
		int num = OnGetCurrentGroupUpdateIndex(EAOIGroupType.Building);
		if (num >= count)
		{
			num = 0;
		}
		IHomeAOI item = list.get_Item(num);
		OnUpdateItemAOI(item, frameIndex);
		num++;
		m_CurrentGroupUpdateIndex.set_Item(EAOIGroupType.Building, num);
		return false;
	}

	public bool UpdateByFrameWithNPC(int frameIndex)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.NPC);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		if (OnForceUpdateWithNPC())
		{
			return true;
		}
		int count = list.Count;
		int num = OnGetCurrentGroupUpdateIndex(EAOIGroupType.NPC);
		if (num >= count)
		{
			num = 0;
		}
		IHomeAOI item = list.get_Item(num);
		OnUpdateItemAOI(item, frameIndex);
		num++;
		m_CurrentGroupUpdateIndex.set_Item(EAOIGroupType.NPC, num);
		return false;
	}

	public bool UpdateByFrameWithPet(int frameIndex)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Kipo);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		int count = list.Count;
		int num = OnGetCurrentGroupUpdateIndex(EAOIGroupType.Kipo);
		if (num >= count)
		{
			num = 0;
		}
		IHomeAOI item = list.get_Item(num);
		OnUpdateItemAOI(item, frameIndex);
		num++;
		m_CurrentGroupUpdateIndex.set_Item(EAOIGroupType.Kipo, num);
		return false;
	}

	public bool UpdateByFrameWithCrop(int frameIndex)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Crop);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		if (OnForceUpdateWithCrop())
		{
			return true;
		}
		int count = list.Count;
		int num = OnGetCurrentGroupUpdateIndex(EAOIGroupType.Crop);
		if (num >= count)
		{
			num = 0;
		}
		IHomeAOI item = list.get_Item(num);
		OnUpdateItemAOI(item, frameIndex, executeAoi: true);
		num++;
		m_CurrentGroupUpdateIndex.set_Item(EAOIGroupType.Crop, num);
		return false;
	}

	public bool OnForceUpdateWithBuild(bool isForceUpdate = false)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Building);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		Vector3 playerPosition = m_PlayerPosition.GetPlayerPosition();
		float num = playerPosition.x - m_LastPlayerPos.x;
		float num2 = playerPosition.z - m_LastPlayerPos.z;
		if (num * num + num2 * num2 < 2f && !isForceUpdate)
		{
			return false;
		}
		m_LastPlayerPos = playerPosition;
		for (int i = 0; i < list.Count; i++)
		{
			IHomeAOI homeAOI = list.get_Item(i);
			Vector2Int cellPosition = homeAOI.CellPosition;
			homeAOI.CellPosition = GetGridPosition(homeAOI.Position);
			if (homeAOI.CellPosition != cellPosition)
			{
				homeAOI.OnCellChanged(cellPosition, homeAOI.CellPosition);
			}
			homeAOI.DistanceToPlayer = CalculateSquareDistance(homeAOI);
		}
		list.Sort();
		AOIGroupData groupData = GetGroupData(EAOIGroupType.Building);
		int maxTotalCount = groupData.MaxTotalCount;
		int maxCount = groupData.GetEntityData(EAOIEntityType.ProductionBuilding).MaxCount;
		int maxCount2 = groupData.GetEntityData(EAOIEntityType.DecorationBuilding).MaxCount;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			bool flag = false;
			IHomeAOI homeAOI2 = list.get_Item(j);
			if (num5 < maxTotalCount)
			{
				switch (homeAOI2.EntityType)
				{
				case EAOIEntityType.ProductionBuilding:
					if (num3 < maxCount)
					{
						num3++;
						num5++;
						flag = true;
					}
					break;
				case EAOIEntityType.DecorationBuilding:
					if (num4 < maxCount2)
					{
						num4++;
						num5++;
						flag = true;
					}
					break;
				}
			}
			if (flag && homeAOI2.DistanceToPlayer >= (float)homeAOI2.MaxDistanceAOI)
			{
				flag = false;
			}
			if (flag != homeAOI2.IsInAOIRange)
			{
				if (flag)
				{
					homeAOI2.IsInAOIRange = true;
					homeAOI2.OnEnterAOIRange();
				}
				else
				{
					homeAOI2.IsInAOIRange = false;
					homeAOI2.OnExitAOIRange();
					homeAOI2.OnLodLevelChanged(homeAOI2.LodLevel, EAOILodLevel.None);
				}
			}
		}
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.ProductionBuilding, num3);
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.DecorationBuilding, num4);
		return true;
	}

	public bool OnForceUpdateWithNPC(bool isForceUpdate = false)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.NPC);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		double monotonicNowSeconds = TimeUtility.MonotonicNowSeconds;
		if (monotonicNowSeconds - m_LastFrameNpcTime < 0.5 && m_LastFrameNpcTime > 0.0 && !isForceUpdate)
		{
			return false;
		}
		m_LastFrameNpcTime = monotonicNowSeconds;
		for (int i = 0; i < list.Count; i++)
		{
			IHomeAOI homeAOI = list.get_Item(i);
			Vector2Int cellPosition = homeAOI.CellPosition;
			homeAOI.CellPosition = GetGridPosition(homeAOI.Position);
			if (homeAOI.CellPosition != cellPosition)
			{
				homeAOI.OnCellChanged(cellPosition, homeAOI.CellPosition);
			}
			homeAOI.DistanceToPlayer = CalculateSquareDistance(homeAOI);
		}
		list.Sort();
		AOIGroupData groupData = GetGroupData(EAOIGroupType.NPC);
		int maxTotalCount = groupData.MaxTotalCount;
		int maxCount = groupData.GetEntityData(EAOIEntityType.BuildingNPC).MaxCount;
		int maxCount2 = groupData.GetEntityData(EAOIEntityType.WanderingNPC).MaxCount;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			bool flag = false;
			IHomeAOI homeAOI2 = list.get_Item(j);
			if (num3 < maxTotalCount)
			{
				switch (homeAOI2.EntityType)
				{
				case EAOIEntityType.BuildingNPC:
					if (num < maxCount)
					{
						num++;
						num3++;
						flag = true;
					}
					break;
				case EAOIEntityType.WanderingNPC:
					if (num2 < maxCount2)
					{
						num2++;
						num3++;
						flag = true;
					}
					break;
				}
			}
			if (flag && homeAOI2.DistanceToPlayer >= (float)homeAOI2.MaxDistanceAOI)
			{
				flag = false;
			}
			if (flag != homeAOI2.IsInAOIRange)
			{
				if (flag)
				{
					homeAOI2.IsInAOIRange = true;
					homeAOI2.OnEnterAOIRange();
				}
				else
				{
					homeAOI2.IsInAOIRange = false;
					homeAOI2.OnExitAOIRange();
					homeAOI2.OnLodLevelChanged(homeAOI2.LodLevel, EAOILodLevel.None);
				}
			}
		}
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.BuildingNPC, num);
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.WanderingNPC, num2);
		return true;
	}

	public bool OnForceUpdateWithPet(bool isForceUpdate = false)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Kipo);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		if (TimeUtility.NowClient - m_LastFramePetTime < 0.6000000238418579 && m_LastFramePetTime > 0.0 && !isForceUpdate)
		{
			return false;
		}
		m_LastFramePetTime = TimeUtility.NowClient;
		for (int i = 0; i < list.Count; i++)
		{
			IHomeAOI homeAOI = list.get_Item(i);
			Vector2Int cellPosition = homeAOI.CellPosition;
			homeAOI.CellPosition = GetGridPosition(homeAOI.Position);
			if (homeAOI.CellPosition != cellPosition)
			{
				homeAOI.OnCellChanged(cellPosition, homeAOI.CellPosition);
			}
			homeAOI.DistanceToPlayer = CalculateSquareDistance(homeAOI);
		}
		list.Sort();
		AOIGroupData groupData = GetGroupData(EAOIGroupType.Kipo);
		int maxTotalCount = groupData.MaxTotalCount;
		int maxCount = groupData.GetEntityData(EAOIEntityType.WorkingKipo).MaxCount;
		int maxCount2 = groupData.GetEntityData(EAOIEntityType.IdleKipo).MaxCount;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			bool flag = false;
			IHomeAOI homeAOI2 = list.get_Item(j);
			if (num3 < maxTotalCount)
			{
				switch (homeAOI2.EntityType)
				{
				case EAOIEntityType.WorkingKipo:
					if (num < maxCount)
					{
						num++;
						num3++;
						flag = true;
					}
					break;
				case EAOIEntityType.IdleKipo:
					if (num2 < maxCount2)
					{
						num2++;
						num3++;
						flag = true;
					}
					break;
				}
			}
			if (flag && homeAOI2.DistanceToPlayer >= (float)homeAOI2.MaxDistanceAOI)
			{
				flag = false;
			}
			if (flag != homeAOI2.IsInAOIRange)
			{
				if (flag)
				{
					homeAOI2.IsInAOIRange = true;
					homeAOI2.OnEnterAOIRange();
				}
				else
				{
					homeAOI2.IsInAOIRange = false;
					homeAOI2.OnExitAOIRange();
					homeAOI2.OnLodLevelChanged(homeAOI2.LodLevel, EAOILodLevel.None);
				}
			}
		}
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.WorkingKipo, num);
		m_CurrentVisibleCountDic.set_Item(EAOIEntityType.IdleKipo, num2);
		return true;
	}

	public bool OnForceUpdateWithCrop(bool isForceUpdate = false)
	{
		List<IHomeAOI> list = OnGetGroupList(EAOIGroupType.Crop);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		if (!isForceUpdate)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = true;
			IHomeAOI homeAOI = list.get_Item(i);
			if (homeAOI.DistanceToPlayer >= (float)homeAOI.MaxDistanceAOI)
			{
				flag = false;
			}
			if (flag != homeAOI.IsInAOIRange)
			{
				if (flag)
				{
					homeAOI.IsInAOIRange = true;
					homeAOI.OnEnterAOIRange();
				}
				else
				{
					homeAOI.IsInAOIRange = false;
					homeAOI.OnExitAOIRange();
					homeAOI.OnLodLevelChanged(homeAOI.LodLevel, EAOILodLevel.None);
				}
			}
		}
		return true;
	}

	public bool UpdateByFrameWithOther(int frameIndex, EAOIGroupType groupType, bool executeAoi = false)
	{
		List<IHomeAOI> list = OnGetGroupList(groupType);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		int count = list.Count;
		int num = OnGetCurrentGroupUpdateIndex(groupType);
		if (num >= count)
		{
			num = 0;
		}
		IHomeAOI item = list.get_Item(num);
		OnUpdateItemAOI(item, frameIndex, executeAoi);
		num++;
		m_CurrentGroupUpdateIndex.set_Item(groupType, num);
		return true;
	}

	private void OnUpdateItemAOI(IHomeAOI item, int frameIndex, bool executeAoi = false)
	{
		Vector2Int cellPosition = item.CellPosition;
		item.UpdateFrame(frameIndex);
		item.CellPosition = GetGridPosition(item.Position);
		if (item.CellPosition != cellPosition)
		{
			item.OnCellChanged(cellPosition, item.CellPosition);
		}
		bool isInAOIRange = item.IsInAOIRange;
		item.DistanceToPlayer = CalculateSquareDistance(item);
		if (executeAoi)
		{
			if (item.DistanceToPlayer < (float)item.MaxDistanceAOI)
			{
				item.IsInAOIRange = true;
				if (isInAOIRange != item.IsInAOIRange)
				{
					item.OnEnterAOIRange();
				}
			}
			else
			{
				item.IsInAOIRange = false;
				if (isInAOIRange != item.IsInAOIRange)
				{
					item.OnExitAOIRange();
				}
			}
		}
		if (item.IsInAOIRange)
		{
			UpdateObjectLodLevel(item);
		}
	}

	public void RefreshAllGroupsVisibility()
	{
		foreach (EAOIGroupType key in m_GroupDataMap.Keys)
		{
			RefreshGroupVisibility(key);
		}
	}

	public void RefreshGroupVisibility(EAOIGroupType groupType)
	{
	}

	private void UpdateObjectLodLevel(IHomeAOI item)
	{
		if (item != null)
		{
			EAOILodLevel eAOILodLevel = CalculateLodLevelByDistance(item);
			if (item.LodLevel != eAOILodLevel)
			{
				EAOILodLevel lodLevel = item.LodLevel;
				item.LodLevel = eAOILodLevel;
				item.OnLodLevelChanged(lodLevel, eAOILodLevel);
			}
		}
	}

	private EAOILodLevel CalculateLodLevelByDistance(IHomeAOI item)
	{
		if (!item.IsInAOIRange)
		{
			return EAOILodLevel.None;
		}
		Vector2Int playerCellPosition = m_AOIHandler.GetPlayerCellPosition();
		Vector2Int cellPosition = item.CellPosition;
		int a = Mathf.Abs(cellPosition.x - playerCellPosition.x);
		int b = Mathf.Abs(cellPosition.y - playerCellPosition.y);
		int num = Mathf.Max(a, b);
		if (num <= 8)
		{
			return EAOILodLevel.High;
		}
		if (num <= 20)
		{
			return EAOILodLevel.Medium;
		}
		return EAOILodLevel.Low;
	}

	public AOIGroupData GetGroupData(EAOIGroupType groupType)
	{
		m_GroupDataMap.TryGetValue(groupType, out var value);
		return value;
	}

	public bool TryGetValue(int id, out IHomeAOI obj)
	{
		return m_AllObjects.TryGetValue(id, out obj);
	}

	public List<IHomeAOI> GetAll()
	{
		List<IHomeAOI> list = new List<IHomeAOI>(OnGetCount());
		foreach (List<IHomeAOI> value in m_ObjectGroups.Values)
		{
			list.AddRange(value);
		}
		return list;
	}

	public List<IHomeAOI> GetVisibleObjects()
	{
		List<IHomeAOI> list = new List<IHomeAOI>(OnGetCount());
		foreach (List<IHomeAOI> value in m_ObjectGroups.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).IsInAOIRange)
				{
					list.Add(value.get_Item(i));
				}
			}
		}
		return list;
	}

	public List<IHomeAOI> GetVisibleObjects(EAOIGroupType groupType)
	{
		List<IHomeAOI> list = OnGetGroupList(groupType);
		if (list == null)
		{
			return null;
		}
		List<IHomeAOI> list2 = new List<IHomeAOI>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IsInAOIRange)
			{
				list2.Add(list.get_Item(i));
			}
		}
		return list2;
	}

	public List<IHomeAOI> GetVisibleObjects(EAOIEntityType entityType)
	{
		List<IHomeAOI> list = new List<IHomeAOI>(OnGetCount());
		foreach (List<IHomeAOI> value in m_ObjectGroups.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).EntityType == entityType && value.get_Item(i).IsInAOIRange)
				{
					list.Add(value.get_Item(i));
				}
			}
		}
		return list;
	}

	public int CalculateSquareDistance(IHomeAOI obj)
	{
		if (obj == null || m_AOIHandler == null)
		{
			return int.MaxValue;
		}
		Vector2Int playerCellPosition = m_AOIHandler.GetPlayerCellPosition();
		Vector2Int cellPosition = obj.CellPosition;
		int num = cellPosition.x - playerCellPosition.x;
		int num2 = cellPosition.y - playerCellPosition.y;
		return num * num + num2 * num2;
	}

	public Vector2Int GetGridPosition(Vector3 worldPosition)
	{
		int x = Mathf.FloorToInt(worldPosition.x);
		int y = Mathf.FloorToInt(worldPosition.z);
		return new Vector2Int(x, y);
	}

	private int OnGetCount()
	{
		return m_AllObjects.Count;
	}

	private int OnGetVisibleCount()
	{
		int num = 0;
		foreach (IHomeAOI value in m_AllObjects.Values)
		{
			if (value.IsInAOIRange)
			{
				num++;
			}
		}
		return num;
	}

	public int OnGetEntityVisibleCount(EAOIEntityType entityType)
	{
		if (m_CurrentVisibleCountDic == null)
		{
			return 0;
		}
		if (m_CurrentVisibleCountDic.TryGetValue(entityType, out var value))
		{
			return value;
		}
		if (entityType == EAOIEntityType.Plant)
		{
			return OnGetGroupList(EAOIGroupType.Crop)?.Count ?? 0;
		}
		return 0;
	}

	public int OnGetGroupVisibleCount(EAOIGroupType groupType)
	{
		AOIGroupData groupData = GetGroupData(groupType);
		if (groupData == null)
		{
			return 0;
		}
		List<EAOIEntityType> entityTypes = groupData.EntityTypes;
		if (entityTypes == null)
		{
			return 0;
		}
		int num = 0;
		foreach (EAOIEntityType item in entityTypes)
		{
			num += OnGetEntityVisibleCount(item);
		}
		return num;
	}

	public int GetGroupActualVisibleCount(EAOIGroupType groupType)
	{
		int num = 0;
		List<IHomeAOI> list = OnGetGroupList(groupType);
		if (list == null)
		{
			return 0;
		}
		foreach (IHomeAOI item in list)
		{
			if (item.IsInAOIRange)
			{
				num++;
			}
		}
		return num;
	}

	public int GetEntityActualVisibleCount(EAOIGroupType groupType, EAOIEntityType entityType)
	{
		int num = 0;
		List<IHomeAOI> list = OnGetGroupList(groupType);
		if (list == null)
		{
			return 0;
		}
		foreach (IHomeAOI item in list)
		{
			if (item.GroupType == groupType && item.EntityType == entityType && item.IsInAOIRange)
			{
				num++;
			}
		}
		return num;
	}

	public int GetGroupTotalCount(EAOIGroupType groupType)
	{
		return OnGetGroupList(groupType)?.Count ?? 0;
	}

	public int GetEntityTotalCount(EAOIGroupType groupType, EAOIEntityType entityType)
	{
		List<IHomeAOI> list = OnGetGroupList(groupType);
		if (list == null)
		{
			return 0;
		}
		int num = 0;
		foreach (IHomeAOI item in list)
		{
			if (item.EntityType == entityType)
			{
				num++;
			}
		}
		return num;
	}

	public string GetGMDebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== AOI分组系统状态 ===");
		stringBuilder.AppendLine($"总对象: {Count}");
		stringBuilder.AppendLine($"总可见: {VisibleCount}");
		stringBuilder.AppendLine($"最大距离: {m_MaxAOIDistance}m");
		stringBuilder.AppendLine();
		foreach (KeyValuePair<EAOIGroupType, AOIGroupData> item in m_GroupDataMap)
		{
			EAOIGroupType key = item.Key;
			AOIGroupData value = item.Value;
			int groupActualVisibleCount = GetGroupActualVisibleCount(key);
			int groupTotalCount = GetGroupTotalCount(key);
			stringBuilder.AppendLine($"【{key}】");
			stringBuilder.AppendLine($"  分组配额: {groupActualVisibleCount}/{value.MaxTotalCount}");
			stringBuilder.AppendLine($"  注册总数: {groupTotalCount}");
			stringBuilder.AppendLine();
			foreach (AOIEntityData allEntityDatum in value.GetAllEntityData())
			{
				EAOIEntityType entityType = allEntityDatum.EntityType;
				int entityActualVisibleCount = GetEntityActualVisibleCount(key, entityType);
				int entityTotalCount = GetEntityTotalCount(key, entityType);
				stringBuilder.AppendLine($"  ├ {entityType}");
				stringBuilder.AppendLine($"  │   可见: {entityActualVisibleCount}/{allEntityDatum.MaxCount}");
				stringBuilder.AppendLine($"  │   注册: {entityTotalCount}");
				stringBuilder.AppendLine($"  │   优先级: {allEntityDatum.Priority}");
			}
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}
}
