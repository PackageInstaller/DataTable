using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BuildingUpgradePopUpUITask(string _1) : UITask(_1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeUpdateUILayer",
			m_layerResPath = ConstDefine.m_homeUpdateUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeUpdateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuildingUpgradePopupUIController"),
			m_ctrlName = "BuildingUpgradePopupUIController"
		}
	};

	private static readonly string s_typeKey = "type";

	private BuildingUpgradePopupUIController m_controller;

	private HomeBuildingType m_buildingType;

	private HomeUpgradeLevelCtrl m_btnCtrl;

	private float m_currTime;

	private static readonly float m_interval = 0.5f;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(HomeBuildingType _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BuildingUpgradePopUpUITask).Name);
		uIIntentCustom.SetParam(s_typeKey, _1);
		if (UIManager.Instance.StartUITask(uIIntentCustom, true) == null)
		{
			Debug.LogError("BuildingUpdatePopUpUITask :: StartUITask has failed");
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (Time.time > m_currTime)
		{
			m_currTime = Time.time + m_interval;
			HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(m_buildingType);
			if (m_controller != null && homeBuilding.IsInLevelUp())
			{
				m_controller.RefreshTime(m_buildingType);
			}
			if (m_controller != null && homeBuilding.IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024NTd()))
			{
				ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingLevelInfo(homeBuilding.GetLevel());
				m_controller.ChangeState(homeBuilding, configDataHomeBuildingLevelInfo);
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetParamsFromIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		GetParamsFromIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { ConstDefine.m_homeCommonUpgradeBtnUIResPath };
	}

	private void OnBackBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnUpgradeBtnClicked(UIControllerBase _1)
	{
		Pause();
		BuildingUpgradeDescUITask.StartUITask(CurrentIntent, m_buildingType);
	}

	private void OnEmptyBgClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnConfirmCompleteUpgrade(UIControllerBase _1)
	{
		BuildingUpgradeCompleteNetTask buildingUpgradeCompleteNetTask = new BuildingUpgradeCompleteNetTask(HomeUpgradeUtility.FindBuildingCfgByType(m_buildingType).ID);
		buildingUpgradeCompleteNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is BuildingUpgradeCompleteNetTask buildingUpgradeCompleteNetTask2))
			{
				Debug.LogError("BuildingUpgradeCancelNetTask is null");
			}
			else if (buildingUpgradeCompleteNetTask2.IsNetworkError)
			{
				Debug.LogError("BuildingUpgradeCancelNetTask.IsNetworkError");
			}
			else if (buildingUpgradeCompleteNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024VNb(EventID.HomeBuilding_Upgrade, m_buildingType);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(buildingUpgradeCompleteNetTask2.Result);
			}
		};
		buildingUpgradeCompleteNetTask.Start();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as BuildingUpgradePopupUIController;
		m_controller.SetButtonClickListener("m_closeButton", OnBackBtnClicked);
		m_controller.SetButtonClickListener("m_upgradeButton", OnUpgradeBtnClicked);
		m_controller.SetButtonClickListener("m_checkButton", OnUpgradeBtnClicked);
		m_controller.SetButtonClickListener("m_emptyBg", OnEmptyBgClicked);
		m_controller.SetButtonClickListener("m_updateCompeleteButton", OnConfirmCompleteUpgrade);
		m_btnCtrl = HomeUpgradeLevelCtrl.CreateUpgradeLevelCtrl(m_controller.m_homeCommonUpgradeDummy.transform, m_currIntent, _1: true);
	}

	protected override void UpdateView()
	{
		ConfigDataHomeBuildingInfo configDataHomeBuildingInfo = HomeUpgradeUtility.FindBuildingCfgByType(m_buildingType);
		ConfigDataHomeBuildingLevelInfo levelConfInfo = configDataHomeBuildingInfo.GetLevelConfInfo(GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(m_buildingType).GetLevel());
		m_controller.UpdateView(configDataHomeBuildingInfo, levelConfInfo, m_buildingType, m_currIntent);
		m_btnCtrl.UpdateStatus(m_buildingType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
	}

	private void GetParamsFromIntent(UIIntentCustom _1)
	{
		m_buildingType = _1.GetStructParam<HomeBuildingType>(s_typeKey);
		Debug.Log("BuildingUpgradePopUpUITask :: cur buildingType : {0}", m_buildingType);
	}
}
