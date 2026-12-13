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

public class FarmUITask(string _1) : UITask(typeof(FarmUITask).Name)
{
	private PlantHomeBuilding m_plantBuilding;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FarmUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/TillTheLandUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FarmUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FarmUIController"),
			m_ctrlName = "FarmUIController"
		}
	};

	private FarmUIController m_uiCtrl;

	private float m_totalTime;

	private HomeUpgradeBtnUIController m_btnCtrl;

	private static readonly float m_interval = 0.5f;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(FarmUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FarmUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (Time.time > m_totalTime && m_uiCtrl != null)
		{
			m_totalTime = Time.time + m_interval;
			m_uiCtrl.UpdateAllLands(GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as FarmUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_backButton", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClicked);
			m_uiCtrl.SetButtonClickListener("m_harvestButton", OnHarvestAllButtonClicked);
			m_uiCtrl.EventOnConfirmPlantClicked += OnConfirmPlantRequest;
			m_uiCtrl.EventOnCancelPlantSeedButtonClicked += OnCancelPlantSeedRequest;
			m_uiCtrl.EventOnHarvestCropButtonClicked += OnCompletePlantSeedRequest;
			m_uiCtrl.EventOnFertilizeSeedButtonClicked += OnCompleteSeedeventRequest;
			m_uiCtrl.EventOnPlantAllLandWithOneSeed += OnPlantAllEmptyLandWithOneSeed;
		}
		m_btnCtrl = HomeUpgradeBtnUIController.CreateItemIcon(m_uiCtrl.m_buttonDummy.transform, m_currIntent, HomeBuildingType.HomeBuildingType_Plant, null);
		Singleton<EventManager>.Instance._0024QNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, OnHomeBuildingUpgrade);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024tNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, OnHomeBuildingUpgrade);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		m_plantBuilding = GameStaticVar.gamePlayer._0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		m_uiCtrl.UpdateView(m_plantBuilding);
		m_btnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_Plant);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnPlantAllEmptyLandWithOneSeed(int _1)
	{
		FarmBatchPlantNetTask farmBatchPlantNetTask = new FarmBatchPlantNetTask(m_plantBuilding.Id, _1);
		farmBatchPlantNetTask.EventOnStop += (Task task) =>
		{
			FarmBatchPlantNetTask farmBatchPlantNetTask2 = task as FarmBatchPlantNetTask;
			if (farmBatchPlantNetTask2.Result == 0)
			{
				m_uiCtrl.CloseSeedList();
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(farmBatchPlantNetTask2.Result);
			}
		};
		farmBatchPlantNetTask.Start();
	}

	private void OnHarvestAllButtonClicked(UIControllerBase _1)
	{
		if (!GameStaticVar.gamePlayer._0024DBe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip17);
			return;
		}
		if (!FarmUtility.FarmAnyLandSatisfyFilter(LandStateType.Ripe))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip18);
			return;
		}
		FarmBatchCompleteNetTask farmBatchCompleteNetTask = new FarmBatchCompleteNetTask(m_plantBuilding.Id);
		farmBatchCompleteNetTask.EventOnStop += (Task task) =>
		{
			FarmBatchCompleteNetTask farmBatchCompleteNetTask2 = task as FarmBatchCompleteNetTask;
			if (farmBatchCompleteNetTask2.Result == 0)
			{
				foreach (KeyValuePair<int, List<BagItem>> reward in farmBatchCompleteNetTask2.m_rewards)
				{
					m_uiCtrl.DisplayCertainLandHarvestRemind(reward.Key, reward.Value.get_Item(0));
				}
				return;
			}
			CommonUtility.ShowErrorCodeStringInfo(farmBatchCompleteNetTask2.Result);
		};
		farmBatchCompleteNetTask.Start();
	}

	private void OnExplainButtonClicked(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomePlant);
	}

	private void OnConfirmPlantRequest(int _1, int _1)
	{
		FarmStartPlantNetTask farmStartPlantNetTask = new FarmStartPlantNetTask(m_plantBuilding.Id, _1, _1);
		farmStartPlantNetTask.EventOnStop += (Task task) =>
		{
			FarmStartPlantNetTask farmStartPlantNetTask2 = task as FarmStartPlantNetTask;
			if (farmStartPlantNetTask2.Result == 0)
			{
				m_uiCtrl.CloseSeedList();
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(farmStartPlantNetTask2.Result);
			}
		};
		farmStartPlantNetTask.Start();
	}

	private void OnCancelPlantSeedRequest(int _1)
	{
		MessageBox.Show(StringTableId.StringTableId_StringTable_FarmCancelPlantTip, () =>
		{
			FarmCancelPlaneNetTask farmCancelPlaneNetTask = new FarmCancelPlaneNetTask(m_plantBuilding.Id, _1);
			farmCancelPlaneNetTask.EventOnStop += (Task task) =>
			{
				FarmCancelPlaneNetTask farmCancelPlaneNetTask2 = task as FarmCancelPlaneNetTask;
				if (farmCancelPlaneNetTask2.Result == 0)
				{
					m_uiCtrl.CloseTimeDisplay();
					if (farmCancelPlaneNetTask2.m_returnItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(farmCancelPlaneNetTask2.m_returnItems);
					}
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(farmCancelPlaneNetTask2.Result);
				}
			};
			farmCancelPlaneNetTask.Start();
		}, null);
	}

	private void OnCompletePlantSeedRequest(int _1)
	{
		FarmCompletePlantNetTask farmCompletePlantNetTask = new FarmCompletePlantNetTask(m_plantBuilding.Id, _1);
		farmCompletePlantNetTask.EventOnStop += (Task task) =>
		{
			FarmCompletePlantNetTask farmCompletePlantNetTask2 = task as FarmCompletePlantNetTask;
			if (farmCompletePlantNetTask2.Result == 0)
			{
				if (farmCompletePlantNetTask2.m_reward.Count > 0)
				{
					m_uiCtrl.DisplayCertainLandHarvestRemind(farmCompletePlantNetTask2.m_landIndex, farmCompletePlantNetTask2.m_reward.get_Item(0));
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(farmCompletePlantNetTask2.Result);
			}
		};
		farmCompletePlantNetTask.Start();
	}

	private void OnCompleteSeedeventRequest(int _1, int _1)
	{
		FarmCompleteSeedEventNetTask netTask = new FarmCompleteSeedEventNetTask(_1, _1);
		Debug.LogWarningFormat("landIndex : {0}, seedEventId: {1}", _1, _1);
		netTask.EventOnStop += (Task task) =>
		{
			if ((task as FarmCompleteSeedEventNetTask).Result == 0)
			{
				m_uiCtrl.DisplayCertainLandYieldUp(_1, _1);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	private void OnHomeBuildingUpgrade(HomeBuildingType _1)
	{
		m_btnCtrl.UpdateStatus();
	}
}
