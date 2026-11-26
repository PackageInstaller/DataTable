using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHomeBuildNameComponent : HudSubBaseComponent
{
	private HudSysView m_hudSysView;

	private EntityHandle m_homeObjectEntity;

	private uint m_buildingId;

	private uint m_buildingGuid;

	private uint m_nextLevelBuildingId;

	public GameObject nodeUpgrade;

	private bool m_isNodeUpgradeActive;

	public LTextMeshProUGUI txtName;

	public override void Init(HudSysView hudSysView)
	{
		base.Init(hudSysView);
		m_hudSysView = hudSysView;
		m_homeObjectEntity = ((EntityToken)m_UserToken).owner;
		SetBuildingUpgradeActive(isActive: false);
		m_buildingGuid = (m_homeObjectEntity?.GetEntity<HomeObjectEntity>()?.homeObjectData?.buildGuid).GetValueOrDefault();
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefreshComplete);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeBuildingUpgradeConditionComplete, OnHomeBuildingUpgradeConditionComplete);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.ShowOrHideAllHomeBuildingHud, OnShowOrHideAllHomeBuildingHud);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESyncBagInfo, OnSyncBagInfo);
		RefreshHomeBuildNameHud();
	}

	public override void Reset2Cache()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnSyncBagInfo);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildingUpgradeConditionComplete, OnHomeBuildingUpgradeConditionComplete);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, OnBaseHomeBuildRefreshComplete);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.ShowOrHideAllHomeBuildingHud, OnShowOrHideAllHomeBuildingHud);
		m_nextLevelBuildingId = 0u;
		m_buildingId = 0u;
		m_homeObjectEntity = null;
		m_hudSysView = null;
		base.Reset2Cache();
	}

	private void OnBaseHomeBuildRefreshComplete(EHomeEvents eHomeEvents, VarList varList)
	{
		List<uint> list = varList?.GetObject(0) as List<uint>;
		if (m_buildingGuid != 0 && list.Contains(m_buildingGuid))
		{
			RefreshHomeBuildNameHud();
		}
	}

	private void OnShowOrHideAllHomeBuildingHud(EHomeEvents eHomeEvents, VarList varList)
	{
		bool visible = varList.GetBool(0);
		m_hudSysView?.SetVisible(visible, WorldHudDefine.EHudHideReason.HatchGetPet);
	}

	private void OnHomeBuildingUpgradeConditionComplete(EHomeEvents eHomeEvents, VarList varList)
	{
		if (varList.GetInt(0) == m_buildingId && m_nextLevelBuildingId != 0)
		{
			RefreshNodeUpgrade();
		}
	}

	private void OnSyncBagInfo(EPlayerEvent ePlayerEvent, VarList varList)
	{
		if (m_nextLevelBuildingId != 0)
		{
			RefreshNodeUpgrade();
		}
	}

	private void RefreshHomeBuildNameHud()
	{
		if (m_buildingGuid == 0)
		{
			return;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
		if (buildData == null)
		{
			return;
		}
		uint buildingId = m_buildingId;
		m_buildingId = buildData.buildId;
		m_nextLevelBuildingId = (uint)TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_buildingId).nextLevel;
		if (buildingId != m_buildingId && m_nextLevelBuildingId != 0)
		{
			LuaShitManager.L_HomeManager.DoAction("registerBuildingUpgradeConditionGroupByBuildingId", m_buildingId);
		}
		RefreshNodeUpgrade();
		WorldMapBuildType buildType = buildData.GetBuildType();
		if (buildType == 0)
		{
			m_hudSysView.SetVisible(visible: false);
			return;
		}
		m_hudSysView.SetVisible(visible: true);
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_buildingId);
		if (data.isShowName)
		{
			if (buildType == WorldMapBuildType.WmbtDorm)
			{
				string homeDormName = buildData.GetHomeDormName();
				txtName.text = (string.IsNullOrEmpty(homeDormName) ? data.name.value : homeDormName);
			}
			else
			{
				txtName.text = data.name.value;
			}
		}
		else
		{
			txtName.text = "";
		}
	}

	private void RefreshNodeUpgrade()
	{
		if (m_nextLevelBuildingId == 0)
		{
			if (m_isNodeUpgradeActive)
			{
				SetBuildingUpgradeActive(isActive: false);
			}
		}
		else
		{
			bool buildingUpgradeActive = WorldAdapter.CanBuildUpgrade(m_buildingId);
			SetBuildingUpgradeActive(buildingUpgradeActive);
		}
	}

	private void SetBuildingUpgradeActive(bool isActive)
	{
		nodeUpgrade.SetActive(isActive);
		m_isNodeUpgradeActive = isActive;
	}
}
