using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ULRCollectUnLockUITask(string _1) : UITask(typeof(ULRCollectUnLockUITask).Name)
{
	private ULRCollectUnLockUIController m_mainCtrl;

	private ULRBoxInfo m_boxInfo;

	private ConfigDataULRBoxOtherInfo m_confBoxOther;

	private ULRCollectUnLock3DUICtrl m_playerSkin3DCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectUnLockUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/GiftBoxUnlockedUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ULRCollectUnLockUI3DUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/Collection3DPrefab.prefab",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectUnLockUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectUnLockUIController"),
			m_ctrlName = "ULRCollectUnLockUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectUnLockUI3DUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectUnLock3DUICtrl"),
			m_ctrlName = "ULRCollectUnLock3DUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	public static ULRCollectUnLockUITask StartUITask(ULRBoxInfo _1, UIIntent _1, Action _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ULRCollectUnLockUITask).Name);
		uIIntentReturnable.SetParam("ULRBoxInfo", _1);
		uIIntentReturnable.SetParam("ActionOnClose", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as ULRCollectUnLockUITask;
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectUnLockUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_goButton", OnGotoCb);
		}
		m_playerSkin3DCtrl = m_uiCtrlArray[1] as ULRCollectUnLock3DUICtrl;
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_boxInfo, m_confBoxOther);
		m_playerSkin3DCtrl.UpdateModel(m_confBoxOther);
		m_playerSkin3DCtrl.AdjustActorPos(m_mainCtrl.m_linshiImage.gameObject);
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		Stop();
		if (EventOnClose != null)
		{
			Action action = EventOnClose;
			EventOnClose = null;
			action();
		}
	}

	private void OnGotoCb(UIControllerBase _1)
	{
		Stop();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ULRBox))
		{
			UIIntent uIIntent = null;
			if (WorldMapUITask.Instance != null)
			{
				uIIntent = WorldMapUITask.Instance.CurrentIntent;
				WorldMapUITask.Instance.Pause();
			}
			ULRCollectMainUITask.StartUITask(m_boxInfo, uIIntent);
			if (EventOnClose != null)
			{
				Action action = EventOnClose;
				EventOnClose = null;
				action();
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_boxInfo = uIIntentCustom.GetClassParam<ULRBoxInfo>("ULRBoxInfo");
			EventOnClose = uIIntentCustom.GetClassParam<Action>("ActionOnClose");
			m_confBoxOther = m_boxInfo._0024uMb();
			uIIntentCustom.SetParam("ActionOnClose", null);
		}
	}
}
