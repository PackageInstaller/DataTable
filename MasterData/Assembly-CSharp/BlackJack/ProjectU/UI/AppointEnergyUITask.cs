using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointEnergyUITask(string _1) : UITask(typeof(AppointEnergyUITask).Name)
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

	public static AppointEnergyUITask StartUITask(UIIntent _1, EnergyFromType _1 = EnergyFromType.Fish)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AppointEnergyUITask).Name);
		uIIntentReturnable.SetParam("EnergyFromType", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as AppointEnergyUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		ShowOrHideLayer(_1: false, m_layerArray[0]);
		ShowOrHideLayer(_1: false, m_layerArray[1]);
		if (m_energyFromType == EnergyFromType.Fish)
		{
			ShowOrHideLayer(_1: true, m_layerArray[0]);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
			m_mainCtrl.UpdatePanel();
		}
		else if (m_energyFromType == EnergyFromType.FoodBox)
		{
			ShowOrHideLayer(_1: true, m_layerArray[1]);
			m_foodBoxCtrl.UpdateView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		StartAddEnergyFish(m_mainCtrl.m_curLevel - m_mainCtrl.m_originLevel);
	}

	private void OnFoodBoxConfirmBtnClick(int _1)
	{
		if (_1 == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_AppointTip4));
			return;
		}
		new AppointAddEnergyFoodBoxNetTask(_1).Send((AppointAddEnergyFoodBoxNetTask appointAddEnergyFoodBoxNetTask) =>
		{
			if (appointAddEnergyFoodBoxNetTask.Result == 0)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.Appoint_ChgFish);
				Stop();
			}
		});
	}

	private void OnFoodBoxCloseBtnClick()
	{
		m_foodBoxCtrl.Close(Stop);
	}

	private void OnRecoverEnergy(int _1, int _1, DateTime _1, bool _1)
	{
		if (_1)
		{
			UpdateView();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_energyFromType = uIIntentCustom.GetStructParam<EnergyFromType>("EnergyFromType");
		}
	}

	private void StartAddEnergyFish(int _1)
	{
		if (_1 == 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_AppointTip4));
			return;
		}
		AppointAddEnergyFishNetTask appointAddEnergyFishNetTask = new AppointAddEnergyFishNetTask(_1);
		appointAddEnergyFishNetTask.EventOnStop += (Task task) =>
		{
			AppointAddEnergyFishNetTask appointAddEnergyFishNetTask2 = task as AppointAddEnergyFishNetTask;
			if (appointAddEnergyFishNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024RNb(EventID.Appoint_ChgFish);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointAddEnergyFishNetTask2.Result);
			}
		};
		appointAddEnergyFishNetTask.Start();
	}
}
