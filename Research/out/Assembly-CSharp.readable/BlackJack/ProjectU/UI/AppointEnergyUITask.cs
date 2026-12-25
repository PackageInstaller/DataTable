using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointEnergyUITask(string p1) : UITask(typeof(AppointEnergyUITask).Name)
{
	public enum EnergyFromType
	{
		Fish,
		FoodBox
	}

	private AppointEnergyUIController m_mainCtrl;

	private FoodBoxAppointEnergyUIController m_foodBoxCtrl;

	private EnergyFromType m_energyFromType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "AppointEnergyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/SearchGodFishAllocationUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FoodBoxAppointEnergyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/FoodBoxDistributionPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AppointEnergyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AppointEnergyUIController"),
			m_ctrlName = "AppointEnergyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FoodBoxAppointEnergyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FoodBoxAppointEnergyUIController"),
			m_ctrlName = "FoodBoxAppointEnergyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AppointEnergyUITask StartUITask(UIIntent p1, EnergyFromType p2 = EnergyFromType.Fish)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(AppointEnergyUITask).Name);
		uIIntentReturnable.SetParam("EnergyFromType", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as AppointEnergyUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as AppointEnergyUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		}
		m_foodBoxCtrl = m_uiCtrlArray[1] as FoodBoxAppointEnergyUIController;
		if (m_foodBoxCtrl != null)
		{
			m_foodBoxCtrl.ActionOnConfirm = OnFoodBoxConfirmBtnClick;
			m_foodBoxCtrl.ActionOnClose = OnFoodBoxCloseBtnClick;
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		GameStaticVar.playerContext.EventOnRecoverEnergy += OnRecoverEnergy;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.playerContext.EventOnRecoverEnergy -= OnRecoverEnergy;
		base.UnregisterPlayerContextEvents();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		ShowOrHideLayer(p1: false, m_layerArray[0]);
		ShowOrHideLayer(p1: false, m_layerArray[1]);
		if (m_energyFromType == EnergyFromType.Fish)
		{
			ShowOrHideLayer(p1: true, m_layerArray[0]);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
			m_mainCtrl.UpdatePanel();
		}
		else if (m_energyFromType == EnergyFromType.FoodBox)
		{
			ShowOrHideLayer(p1: true, m_layerArray[1]);
			m_foodBoxCtrl.UpdateView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		StartAddEnergyFish(m_mainCtrl.m_curLevel - m_mainCtrl.m_originLevel);
	}

	private void OnFoodBoxConfirmBtnClick(int p1)
	{
		if (p1 == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_AppointTip4));
			return;
		}
		new AppointAddEnergyFoodBoxNetTask(p1).Send((AppointAddEnergyFoodBoxNetTask appointAddEnergyFoodBoxNetTask) =>
		{
			if (appointAddEnergyFoodBoxNetTask.Result == 0)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Appoint_ChgFish);
				Stop();
			}
		});
	}

	private void OnFoodBoxCloseBtnClick()
	{
		m_foodBoxCtrl.Close(Stop);
	}

	private void OnRecoverEnergy(int p1, int p2, DateTime p3, bool p4)
	{
		if (p4)
		{
			UpdateView();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_energyFromType = uIIntentCustom.GetStructParam<EnergyFromType>("EnergyFromType");
		}
	}

	private void StartAddEnergyFish(int p1)
	{
		if (p1 == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_AppointTip4));
			return;
		}
		AppointAddEnergyFishNetTask appointAddEnergyFishNetTask = new AppointAddEnergyFishNetTask(p1);
		appointAddEnergyFishNetTask.EventOnStop += (Task task) =>
		{
			AppointAddEnergyFishNetTask appointAddEnergyFishNetTask2 = task as AppointAddEnergyFishNetTask;
			if (appointAddEnergyFishNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024bOb(EventID.Appoint_ChgFish);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointAddEnergyFishNetTask2.Result);
			}
		};
		appointAddEnergyFishNetTask.Start();
	}
}
