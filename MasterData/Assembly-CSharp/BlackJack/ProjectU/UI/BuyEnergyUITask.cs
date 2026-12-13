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

public sealed class BuyEnergyUITask(string _1) : UITask(typeof(BuyEnergyUITask).Name)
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

	public static BuyEnergyUITask StartUITask(int _1 = 50, bool _1 = false)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BuyEnergyUITask).Name);
		uIIntentCustom.SetParam("lack", _1);
		uIIntentCustom.SetParam("fallbackFish", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is BuyEnergyUITask result))
		{
			Debug.LogError("start BuyEnergyUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(_1, _1);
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		GameStaticVar.playerContext.EventOnRecoverEnergy += OnRecoverEnergy;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.playerContext.EventOnRecoverEnergy -= OnRecoverEnergy;
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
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
			int tab = ((GameStaticVar.gamePlayer._0024ziD() > 0) ? 1 : 0);
			m_mainCtrl.UpdateView(structParam);
			m_foodBox2EnergyCtrl.UpdateView(structParam);
			m_mainCtrl.SetTab(tab);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnRecoverEnergy(int _1, int _1, DateTime _1, bool _1)
	{
		m_mainCtrl.UpdateView(m_mainCtrl.m_useItemCount);
		m_foodBox2EnergyCtrl.UpdateView(m_foodBox2EnergyCtrl.SliderValue);
	}

	private void BuyEnegryUIController_OnPause()
	{
		FreshActivityUITask.UpdateFreshActivityRedPoint();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void BuyEnegryUIController_OnUseItem(int _1, ItemType _1, int _1)
	{
		if (m_playerContext.GamePlayer._0024Qtd(_1, ItemType.ItemType_Item) == 0 || _1 <= 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_KaoYuNotEnough));
			return;
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(_1, _1, _1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				RepeatedField<int> funParams = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).FunParams;
				int num = 0;
				if (funParams.Count > 0)
				{
					num = funParams.get_Item(0);
				}
				ShowEnergySueecss(num * _1);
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
		int  = 0;
		m_playerContext.GamePlayer._0024UID(out );
		switch ()
		{
		case 0:
		{
			BuyEnergyNetTask buyEnergyNetTask = new BuyEnergyNetTask();
			buyEnergyNetTask.EventOnStop += (Task task) =>
			{
				BuyEnergyNetTask buyEnergyNetTask2 = task as BuyEnergyNetTask;
				if (buyEnergyNetTask2.Result == 0)
				{
					ShowEnergySueecss(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount));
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
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BuyEnergyTip3));
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo();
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

	private void OnConfirmBtnClick(int _1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		int lackCount = uIIntentCustom?.GetStructParam<int>("lack") ?? 50;
		bool fallbackFish = uIIntentCustom?.GetStructParam<bool>("fallbackFish") ?? false;
		new FoodBoxEnergyMoveNetTask(_1).Send((FoodBoxEnergyMoveNetTask foodBoxEnergyMoveNetTask) =>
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

	private void ShowEnergySueecss(int _1)
	{
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BuyEnergyTip4), _1));
	}
}
