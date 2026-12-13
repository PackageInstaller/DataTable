using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeDescUITask(string _1) : UITask(_1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeUpdateDescUILayer",
			m_layerResPath = ConstDefine.m_buildingUpdateUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeUpdateDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuildingUpgradeDescUIController"),
			m_ctrlName = "BuildingUpdatePopupUIController"
		}
	};

	private static readonly string s_typeKey = "Type";

	private BuildingUpgradeDescUIController m_controller;

	private int m_buildingId;

	private float m_currTime;

	private static readonly float m_interval = 0.5f;

	private HomeBuildingType m_buildingType;

	private ConfigDataHomeBuildingInfo m_cfgData;

	private ConfigDataHomeBuildingLevelInfo m_cfgLevelData;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, HomeBuildingType _1)
	{
		if (_1 != null && _1.TargetTaskName == typeof(BuildingUpgradeDescUITask).Name)
		{
			Debug.Log("BuildingUpgradeDescUITask : Jump from the same task to same task");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BuildingUpgradeDescUITask).Name);
		uIIntentReturnable.SetParam(s_typeKey, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (Time.time > m_currTime)
		{
			m_currTime = Time.time + m_interval;
			bool flag = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(m_buildingType).IsLevelUpTimeEnd(GameStaticVar.gamePlayer._0024NTd());
			if (m_controller != null && !flag)
			{
				m_controller.RefreshUpdateSection(m_buildingType);
			}
			if (m_controller != null)
			{
				m_controller.RefreshUpdateState(m_buildingType);
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_buildingType = (_1 as UIIntentCustom).GetStructParam<HomeBuildingType>(s_typeKey);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		m_buildingType = (_1 as UIIntentCustom).GetStructParam<HomeBuildingType>(s_typeKey);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as BuildingUpgradeDescUIController;
		m_controller.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
		m_controller.SetButtonClickListener("m_upgradeButton", OnUpgradeBtnClicked);
		m_controller.SetButtonClickListener("m_giveUpButton", OnUpgradeCancelBtnClicked);
		m_controller.SetButtonClickListener("m_updateCompleteButton", OnCompleteBuildingUpgrade);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
		m_cfgData = HomeUpgradeUtility.FindBuildingCfgByType(m_buildingType);
		m_buildingId = m_cfgData.ID;
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(m_buildingType);
		if (homeBuilding.IsBuildingLevelMax())
		{
			OnUpgradeToMaxLevel();
			return;
		}
		int level = homeBuilding.GetLevel();
		m_cfgLevelData = m_cfgData.GetLevelConfInfo(level);
		ConfigDataHomeBuildingLevelInfo levelConfInfo = m_cfgData.GetLevelConfInfo(level + 1);
		m_controller.UpdateView(m_buildingType, m_cfgData, m_cfgLevelData, levelConfInfo, m_currIntent);
	}

	public void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	public void OnUpgradeToMaxLevel()
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			BuildingMaxLevelReminderUITask.StartUITask(ReturnPrevUITask().CurrentIntent, m_buildingType);
		});
	}

	public void OnUpgradeBtnClicked(UIControllerBase _1)
	{
		if (!HomeUpgradeUtility.IsNeedMaterialSufficient(m_cfgLevelData.Materials, out var _2))
		{
			ItemGetApproachUITask.StartUITask(_2.ItemType, _2.ItemId, m_currIntent, _2.Count);
			return;
		}
		BuildingUpgradeNetTask buildingUpgradeNetTask = new BuildingUpgradeNetTask(m_buildingId);
		buildingUpgradeNetTask.EventOnStop += (Task task) =>
		{
			BuildingUpgradeNetTask buildingUpgradeNetTask2 = task as BuildingUpgradeNetTask;
			if (task == null)
			{
				Debug.LogError("BuildingUpgradeNetTask is null");
			}
			else if (buildingUpgradeNetTask2.IsNetworkError)
			{
				Debug.LogError("BuildignUpgradeNetTask.IsNetworkError");
			}
			else if (buildingUpgradeNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.HomeBuilding_Upgrade, m_buildingType);
				PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
				{
					Pause();
					ReturnPrevUITask();
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(buildingUpgradeNetTask2.Result);
			}
		};
		buildingUpgradeNetTask.Start();
	}

	public void OnUpgradeCancelBtnClicked(UIControllerBase _1)
	{
		if (!GameStaticVar.gamePlayer._0024Bbe(m_buildingId, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else if (HomeUpgradeUtility.IsMaterialOverLimitAfterCancelUpgrade(m_cfgLevelData.Materials))
		{
			MessageBox.Show(StringTableId.StringTableId_StringTable_HomeWareMax1, () =>
			{
				ConfirmCallBack();
			}, null);
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_StringTable_HomeWareMax2, () =>
			{
				ConfirmCallBack();
			}, null);
		}
	}

	public void OnCompleteBuildingUpgrade(UIControllerBase _1)
	{
		BuildingUpgradeCompleteNetTask buildingUpgradeCompleteNetTask = new BuildingUpgradeCompleteNetTask(m_buildingId);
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

	private BuildingUpgradeCancelNetTask ConstructCancelNetTask(int _1)
	{
		BuildingUpgradeCancelNetTask buildingUpgradeCancelNetTask = new BuildingUpgradeCancelNetTask(_1);
		buildingUpgradeCancelNetTask.EventOnStop += (Task task) =>
		{
			BuildingUpgradeCancelNetTask buildingUpgradeCancelNetTask2 = task as BuildingUpgradeCancelNetTask;
			if (task == null)
			{
				Debug.LogError("BuildingUpgradeCancelNetTask is null");
			}
			else if (buildingUpgradeCancelNetTask2.IsNetworkError)
			{
				Debug.LogError("BuildingUpgradeCancelNetTask.IsNetworkError");
			}
			else if (buildingUpgradeCancelNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024VNb(EventID.HomeBuilding_Upgrade, m_buildingType);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(buildingUpgradeCancelNetTask2.Result);
			}
		};
		return buildingUpgradeCancelNetTask;
	}

	private void ConfirmCallBack()
	{
		if (!GameStaticVar.gamePlayer._0024Bbe(m_buildingId, out var _))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeUpgradeHasCompleted);
		}
		else
		{
			ConstructCancelNetTask(m_buildingId).Start();
		}
	}
}
