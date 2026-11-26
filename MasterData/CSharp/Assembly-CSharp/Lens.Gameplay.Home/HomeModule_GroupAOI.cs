using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_GroupAOI : BaseHomeModule, IAOIHandler, IPlayerPositionProvider
{
	private int m_CurFrameIndex;

	private GameObject m_DebugPanelObject;

	private HomeAOIGroupDebugPanel m_DebugPanel;

	private int m_MaxAOIDistance = 125;

	private Vector2Int m_PlayerCellPosition = Vector2Int.zero;

	private AOIGroupedCollection m_AOICollection;

	private int m_LastFrameIndex = -1;

	private int m_ItemIndex;

	protected override string MODULE_NAME => "GroupAOI";

	public bool IsShowAOIRange { get; set; }

	public bool IsUseAOIRange { get; private set; }

	public int MaxAOIDistance
	{
		get
		{
			return m_MaxAOIDistance;
		}
		set
		{
			if (value <= 0)
			{
				MJLog.LogError("AOI最大距离必须大于0", ELogModule.Home);
				return;
			}
			m_MaxAOIDistance = value;
			if (m_AOICollection != null)
			{
				m_AOICollection.MaxAOIDistance = value;
			}
		}
	}

	protected override void OnInitialize()
	{
		IsUseAOIRange = true;
	}

	protected override void OnInitHomeScene()
	{
		List<AOIGroupConfig> groupConfigs = CreateDefaultGroupConfigs();
		int maxDistance = AzurWorld.HomeMgr.ConfigModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_AOI_1", 125);
		Initialize(groupConfigs, maxDistance);
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
		ClearAOIData();
		OnDestroyHomeAOIPanel();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene && IsUseAOIRange)
		{
			m_CurFrameIndex++;
			OnUpdateAOI(m_CurFrameIndex);
			UpdatePlayerPosition();
		}
	}

	protected override void OnDispose()
	{
		OnDestroyHomeAOIPanel();
	}

	protected override void OnRegisterSceneEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Closed, OnEventMessagerPageClosed);
	}

	protected override void OnUnregisterSceneEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnEventMessagerPageClosed);
	}

	private void OnEventMessagerPageClosed(EUIStatus id, VarList args)
	{
		_ = args.GetString(0) != "pageOption";
	}

	public void Initialize(List<AOIGroupConfig> groupConfigs, int maxDistance = 125)
	{
		m_MaxAOIDistance = maxDistance;
		m_AOICollection = new AOIGroupedCollection(this, this, groupConfigs, maxDistance);
		foreach (AOIGroupConfig groupConfig in groupConfigs)
		{
			AOIEntityConfig[] entities = groupConfig.Entities;
			for (int i = 0; i < entities.Length; i++)
			{
				_ = entities[i];
			}
		}
	}

	private void ClearAOIData()
	{
		m_AOICollection?.Clear();
	}

	public AOIGroupedCollection GetCollection()
	{
		return m_AOICollection;
	}

	public void UpdatePlayerPosition()
	{
		Vector2Int cellPosition = GetCellPosition(GetPlayerPosition());
		if (cellPosition != m_PlayerCellPosition)
		{
			_ = m_PlayerCellPosition;
			m_PlayerCellPosition = cellPosition;
		}
		DrawAOIRangeDebug();
	}

	public void RegisterObject(IHomeAOI homeAoiObject)
	{
		if (homeAoiObject == null)
		{
			MJLog.LogError("无法注册无效的AOI对象", ELogModule.Home);
			return;
		}
		m_ItemIndex++;
		homeAoiObject.ObjectId = m_ItemIndex;
		if (m_AOICollection.TryGetValue(homeAoiObject.ObjectId, out var _))
		{
			MJLog.LogError("AOI对象已存在：{0}", homeAoiObject.ObjectId, ELogModule.Home);
			return;
		}
		homeAoiObject.AOIHandler = this;
		Vector2Int cellPosition = GetCellPosition(homeAoiObject.Position);
		homeAoiObject.CellPosition = cellPosition;
		m_AOICollection.AddItem(homeAoiObject);
		homeAoiObject.MaxDistanceAOI = m_MaxAOIDistance * m_MaxAOIDistance;
	}

	public void UnregisterObject(IHomeAOI homeAoiObject, bool needExitAOI = true)
	{
		if (homeAoiObject == null)
		{
			MJLog.LogError("无法注销无效的AOI对象", ELogModule.Home);
		}
		else if (m_AOICollection != null)
		{
			m_AOICollection.RemoveItem(homeAoiObject, needExitAOI);
		}
	}

	public void OnForceRefreshByGroupType(EAOIGroupType groupType)
	{
		UpdatePlayerPosition();
		m_AOICollection.OnForceRefreshByGroupType(groupType);
	}

	public List<IHomeAOI> GetObjectsInAOIRange()
	{
		return m_AOICollection?.GetVisibleObjects() ?? new List<IHomeAOI>();
	}

	public List<IHomeAOI> GetVisibleObjects(EAOIGroupType groupType)
	{
		return m_AOICollection?.GetVisibleObjects(groupType) ?? new List<IHomeAOI>();
	}

	public List<IHomeAOI> GetVisibleObjects(EAOIEntityType entityType)
	{
		return m_AOICollection?.GetVisibleObjects(entityType) ?? new List<IHomeAOI>();
	}

	public Vector2Int GetCellPosition(Vector3 worldPosition)
	{
		int x = Mathf.FloorToInt(worldPosition.x);
		int y = Mathf.FloorToInt(worldPosition.z);
		return new Vector2Int(x, y);
	}

	private void OnUpdateAOI(int frameIndex)
	{
		if (frameIndex != m_LastFrameIndex)
		{
			m_LastFrameIndex = frameIndex;
			m_AOICollection?.UpdateByFrame(frameIndex);
		}
	}

	public bool IsInAOIRange(Vector3 position)
	{
		Vector2Int cellPosition = GetCellPosition(position);
		return IsInAOIRange(cellPosition);
	}

	public bool IsInAOIRange(Vector2Int cellPosition)
	{
		Vector3 playerPosition = GetPlayerPosition();
		float x = (float)cellPosition.x + 0.5f;
		float y = playerPosition.y;
		float z = (float)cellPosition.y + 0.5f;
		return Vector3.Distance(b: new Vector3(x, y, z), a: playerPosition) <= (float)m_MaxAOIDistance;
	}

	public void RefreshAllGroupsVisibility()
	{
		m_AOICollection?.RefreshAllGroupsVisibility();
	}

	private void DrawAOIRangeDebug()
	{
		_ = IsShowAOIRange;
	}

	private void DrawCellOutline(Vector2Int cell, float y, Color color)
	{
	}

	public bool ShouldEnterAOIRange(IHomeAOI obj)
	{
		return IsInAOIRange(obj.CellPosition);
	}

	public bool ShouldExitAOIRange(IHomeAOI obj)
	{
		return !IsInAOIRange(obj.CellPosition);
	}

	public void HandleEnterAOIRange(IHomeAOI obj)
	{
		obj.OnEnterAOIRange();
	}

	public void HandleExitAOIRange(IHomeAOI obj)
	{
		obj.OnExitAOIRange();
	}

	public Vector2Int GetPlayerCellPosition()
	{
		return m_PlayerCellPosition;
	}

	public int GetCurrentAOIRange()
	{
		return m_MaxAOIDistance;
	}

	public Vector3 GetPlayerPosition()
	{
		if (EntityManager.ControllingEntity != null)
		{
			return EntityManager.ControllingEntity.entity.transform.position;
		}
		return Vector3.zero;
	}

	public Vector3 GetPlayerRotation()
	{
		if (EntityManager.ControllingEntity != null)
		{
			return EntityManager.ControllingEntity.entity.transform.rotation.eulerAngles;
		}
		return Vector3.zero;
	}

	public List<AOIGroupConfig> CreateDefaultGroupConfigs()
	{
		List<AOIGroupConfig> list = new List<AOIGroupConfig>();
		HomeModule_Config configModule = AzurWorld.HomeMgr.ConfigModule;
		int maxTotalCount = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_GROUP_1", 60);
		int maxCount = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_2", 40);
		int maxCount2 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_1", 40);
		int priority = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_2", 0);
		int priority2 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_1", 0);
		list.Add(new AOIGroupConfig(EAOIGroupType.Building, maxTotalCount, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.DecorationBuilding, EAOIGroupType.Building, priority2, maxCount2),
			new AOIEntityConfig(EAOIEntityType.ProductionBuilding, EAOIGroupType.Building, priority, maxCount)
		}));
		int maxTotalCount2 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_GROUP_2", 50);
		int maxCount3 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_3", 50);
		int priority3 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_3", 0);
		list.Add(new AOIGroupConfig(EAOIGroupType.Crop, maxTotalCount2, new AOIEntityConfig[1]
		{
			new AOIEntityConfig(EAOIEntityType.Plant, EAOIGroupType.Crop, priority3, maxCount3)
		}));
		int maxTotalCount3 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_GROUP_3", 4);
		int maxCount4 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_6", 3);
		int maxCount5 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_ELIMINATE_4", 2);
		int priority4 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_6", 1);
		int priority5 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_4", 0);
		list.Add(new AOIGroupConfig(EAOIGroupType.NPC, maxTotalCount3, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WanderingNPC, EAOIGroupType.NPC, priority4, maxCount4),
			new AOIEntityConfig(EAOIEntityType.BuildingNPC, EAOIGroupType.NPC, priority5, maxCount5)
		}));
		int num = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_KIBO_AOI_MAX_COUNT", 10);
		int maxCount6 = num;
		int maxCount7 = num;
		int priority6 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_7", 0);
		int priority7 = configModule.OnGetPlatConfigIntValue("HOME_PERFORMANCE_SETPASS_PRIORITY_8", 2);
		list.Add(new AOIGroupConfig(EAOIGroupType.Kipo, num, new AOIEntityConfig[2]
		{
			new AOIEntityConfig(EAOIEntityType.WorkingKipo, EAOIGroupType.Kipo, priority6, maxCount6),
			new AOIEntityConfig(EAOIEntityType.IdleKipo, EAOIGroupType.Kipo, priority7, maxCount7)
		}));
		return list;
	}

	public void SetGroupQuota(EAOIGroupType groupType, int maxCount)
	{
		if (m_AOICollection == null)
		{
			MJLog.LogError("AOI系统未初始化", ELogModule.Home);
		}
		else if (m_AOICollection.GetGroupData(groupType) == null)
		{
			MJLog.LogError("未找到分组：{0}", groupType, ELogModule.Home);
		}
		else
		{
			RefreshAllGroupsVisibility();
		}
	}

	public string GetDetailedAOIInfo()
	{
		if (m_AOICollection == null)
		{
			return "AOI系统未初始化";
		}
		return m_AOICollection.GetGMDebugInfo();
	}

	public string GetPerformanceReport()
	{
		if (m_AOICollection == null)
		{
			return "AOI系统未初始化";
		}
		return AOIGroupedDebugHelper.GetPerformanceReport(m_AOICollection);
	}

	public void GM_SetGroupMaxCount(EAOIGroupType groupType, int maxCount)
	{
		if (m_AOICollection == null)
		{
			MJLog.LogError("AOI系统未初始化", ELogModule.Home);
			return;
		}
		AOIGroupData groupData = m_AOICollection.GetGroupData(groupType);
		if (groupData == null)
		{
			MJLog.LogError("未找到分组：{0}", groupType, ELogModule.Home);
			return;
		}
		_ = groupData.MaxTotalCount;
		groupData.SetMaxTotalCount(maxCount);
		m_AOICollection.RefreshGroupVisibility(groupType);
	}

	public void GM_SetEntityMaxCount(EAOIGroupType groupType, EAOIEntityType entityType, int maxCount)
	{
		if (m_AOICollection == null)
		{
			MJLog.LogError("AOI系统未初始化", ELogModule.Home);
			return;
		}
		AOIGroupData groupData = m_AOICollection.GetGroupData(groupType);
		if (groupData == null)
		{
			MJLog.LogError("未找到分组：{0}", groupType, ELogModule.Home);
			return;
		}
		AOIEntityData entityData = groupData.GetEntityData(entityType);
		if (entityData == null)
		{
			MJLog.LogError("分组 {0} 中未找到个体类型：{1}", groupType, entityType, ELogModule.Home);
			return;
		}
		_ = entityData.MaxCount;
		groupData.SetEntityMaxCount(entityType, maxCount);
		m_AOICollection.RefreshGroupVisibility(groupType);
	}

	public string GM_GetAllQuotaInfo()
	{
		if (m_AOICollection == null)
		{
			return "AOI系统未初始化";
		}
		string text = "=== AOI 配额信息 ===\n\n";
		foreach (EAOIGroupType value in Enum.GetValues(typeof(EAOIGroupType)))
		{
			AOIGroupData groupData = m_AOICollection.GetGroupData(value);
			if (groupData == null)
			{
				continue;
			}
			int groupActualVisibleCount = m_AOICollection.GetGroupActualVisibleCount(value);
			int groupTotalCount = m_AOICollection.GetGroupTotalCount(value);
			text = text + $"【{value}】总上限: {groupData.MaxTotalCount}, " + $"当前可见: {groupActualVisibleCount}, 注册总数: {groupTotalCount}\n";
			foreach (AOIEntityData allEntityDatum in groupData.GetAllEntityData())
			{
				int entityActualVisibleCount = m_AOICollection.GetEntityActualVisibleCount(value, allEntityDatum.EntityType);
				int entityTotalCount = m_AOICollection.GetEntityTotalCount(value, allEntityDatum.EntityType);
				text = text + $"  - {allEntityDatum.EntityType}: 上限={allEntityDatum.MaxCount}, " + $"可见={entityActualVisibleCount}, 注册={entityTotalCount}, " + $"优先级={allEntityDatum.Priority}\n";
			}
			text += "\n";
		}
		return text;
	}

	public void OnOpenHomeAOIPanel()
	{
		if (m_DebugPanel != null)
		{
			m_DebugPanel.showPanel = true;
			m_DebugPanel.ForceUpdate();
			return;
		}
		m_DebugPanelObject = new GameObject("HomeGroupAOI_DebugPanel");
		m_DebugPanelObject.transform.SetParent(AzurWorld.HomeMgr.root);
		m_DebugPanel = m_DebugPanelObject.AddComponent<HomeAOIGroupDebugPanel>();
		m_DebugPanel.showPanel = true;
		m_DebugPanel.panelPosition = new Vector2(10f, 10f);
		m_DebugPanel.panelWidth = 400f;
		m_DebugPanel.panelMaxWidthRatio = 0.66f;
		m_DebugPanel.panelMinWidthRatio = 0.33f;
		m_DebugPanel.updateInterval = 0.5f;
		m_DebugPanel.ForceUpdate();
	}

	public void OnCloseHomeAOIPanel()
	{
		if (m_DebugPanel != null)
		{
			m_DebugPanel.showPanel = false;
		}
	}

	public void OnToggleHomeAOIPanel()
	{
		if (m_DebugPanel == null)
		{
			OnOpenHomeAOIPanel();
		}
		else
		{
			m_DebugPanel.TogglePanel();
		}
	}

	public void OnDestroyHomeAOIPanel()
	{
		if (m_DebugPanelObject != null)
		{
			UnityEngine.Object.Destroy(m_DebugPanelObject);
			m_DebugPanelObject = null;
			m_DebugPanel = null;
		}
	}

	public void OnSetAOIPanelState(HomeAOIGroupDebugPanel.PanelState state)
	{
		if (m_DebugPanel == null)
		{
			OnOpenHomeAOIPanel();
		}
		if (m_DebugPanel != null)
		{
			m_DebugPanel.SetPanelState(state);
		}
	}

	public HomeAOIGroupDebugPanel GetDebugPanel()
	{
		return m_DebugPanel;
	}
}
