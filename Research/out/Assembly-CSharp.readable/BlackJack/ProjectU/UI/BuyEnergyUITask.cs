using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public sealed class BuyEnergyUITask(string p1) : UITask(typeof(BuyEnergyUITask).Name)
{
	private BuyEnegryUIController m_mainCtrl;

	private FoodBox2EnergyUIController m_foodBox2EnergyCtrl;

	private const int defaultLackFoodCount = 50;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BuyEnegryLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/BuyEnegryUIPrefabPanelNew.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BuyEnegryLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuyEnegryUIController"),
			m_ctrlName = "BuyEnegryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BuyEnegryLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FoodBox2EnergyUIController"),
			m_ctrlName = "FoodBox2EnergyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BuyEnergyUITask StartUITask(int p1 = 50, bool p2 = false)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BuyEnergyUITask).Name);
		uIIntentCustom.SetParam("lack", p1);
		uIIntentCustom.SetParam("fallbackFish", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is BuyEnergyUITask result))
		{
			Debug.LogError("start BuyEnergyUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(p1, p2);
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
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as BuyEnegryUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseCb += BuyEnegryUIController_OnPause;
			m_mainCtrl.EventOnUseItemCb += BuyEnegryUIController_OnUseItem;
			m_mainCtrl.EventOnUseCrystalCb += BuyEnegryUIController_OnUseUseCrystal;
			m_mainCtrl.ActionOnEnergyTabClick = OnEnergyTabClick;
			m_mainCtrl.ActionOnFoodBoxTabClick = OnFoodBoxTabClick;
		}
		m_foodBox2EnergyCtrl = m_uiCtrlArray[1] as FoodBox2EnergyUIController;
		if (m_foodBox2EnergyCtrl != null)
		{
			m_foodBox2EnergyCtrl.ActionOnConfirm = OnConfirmBtnClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseCb -= BuyEnegryUIController_OnPause;
			m_mainCtrl.EventOnUseItemCb -= BuyEnegryUIController_OnUseItem;
			m_mainCtrl.EventOnUseCrystalCb -= BuyEnegryUIController_OnUseUseCrystal;
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		GameStaticVar.playerContext.EventOnRecoverEnergy += OnRecoverEnergy;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.playerContext.EventOnRecoverEnergy -= OnRecoverEnergy;
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("lack");
			int tab = ((GameStaticVar.gamePlayer._0024bJD() > 0) ? 1 : 0);
			m_mainCtrl.UpdateView(structParam);
			m_foodBox2EnergyCtrl.UpdateView(structParam);
			m_mainCtrl.SetTab(tab);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnRecoverEnergy(int p1, int p2, DateTime p3, bool p4)
	{
		m_mainCtrl.UpdateView(m_mainCtrl.m_useItemCount);
		m_foodBox2EnergyCtrl.UpdateView(m_foodBox2EnergyCtrl.SliderValue);
	}

	private void BuyEnegryUIController_OnPause()
	{
		FreshActivityUITask.UpdateFreshActivityRedPoint();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	private void BuyEnegryUIController_OnUseItem(int p1, ItemType p2, int p3)
	{
		if (m_playerContext.GamePlayer._0024Sud(p1, ItemType.ItemType_Item) == 0 || p3 <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_KaoYuNotEnough));
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(p1, p2, p3);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				RepeatedField<int> funParams = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1).FunParams;
				int num = 0;
				if (funParams.Count > 0)
				{
					num = funParams.get_Item(0);
				}
				ShowEnergySueecss(num * p3);
				BuyEnegryUIController_OnPause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	private void BuyEnegryUIController_OnUseUseCrystal()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BuyEnergy))
		{
			return;
		}
		int p = 0;
		m_playerContext.GamePlayer._0024WJD(out p);
		switch (p)
		{
		case 0:
		{
			BuyEnergyNetTask buyEnergyNetTask = new BuyEnergyNetTask();
			buyEnergyNetTask.EventOnStop += (Task task) =>
			{
				BuyEnergyNetTask buyEnergyNetTask2 = task as BuyEnergyNetTask;
				if (buyEnergyNetTask2.Result == 0)
				{
					ShowEnergySueecss(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount));
					BuyEnegryUIController_OnPause();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(buyEnergyNetTask2.Result);
				}
				if (buyEnergyNetTask2.Result != -99)
				{
					UpdateView();
				}
			};
			buyEnergyNetTask.Start();
			break;
		}
		case 2007:
		case 2008:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip3));
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(p);
			break;
		}
	}

	private void OnEnergyTabClick()
	{
		m_mainCtrl.UpdateView(m_mainCtrl.m_useItemCount);
	}

	private void OnFoodBoxTabClick()
	{
		m_foodBox2EnergyCtrl.UpdateView(m_foodBox2EnergyCtrl.SliderValue);
	}

	private void OnConfirmBtnClick(int p1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		int lackCount = uIIntentCustom?.GetStructParam<int>("lack") ?? 50;
		bool fallbackFish = uIIntentCustom?.GetStructParam<bool>("fallbackFish") ?? false;
		new FoodBoxEnergyMoveNetTask(p1).Send((FoodBoxEnergyMoveNetTask foodBoxEnergyMoveNetTask) =>
		{
			if (foodBoxEnergyMoveNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_FoodBoxEnergyExchangeResultTip.GetString(), foodBoxEnergyMoveNetTask.Count));
				if (fallbackFish && foodBoxEnergyMoveNetTask.Count < lackCount)
				{
					m_mainCtrl.UpdateView(lackCount - foodBoxEnergyMoveNetTask.Count);
					m_foodBox2EnergyCtrl.UpdateView(lackCount - foodBoxEnergyMoveNetTask.Count);
					m_mainCtrl.SetTab();
				}
				else
				{
					Stop();
				}
			}
		});
	}

	private void ShowEnergySueecss(int p1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip4), p1));
	}
}
