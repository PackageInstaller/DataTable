using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XunTianJiEnterUITask : UITask
{
	private XunTianJiEnterUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XunTianJiEnterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XunTianJi_ABS/XunTianJiMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XunTianJiEnterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XunTianJiEnterUIController"),
			m_ctrlName = "XunTianJiEnterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool UpdateRedPoint()
	{
		return false;
	}

	public static bool HasNewChapter()
	{
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataTianDiCollectXunTianJiInfo().Keys)
		{
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(key);
			if (configDataUnrealSeaSetting != null)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(configDataUnrealSeaSetting.ActivityID);
				if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static float GetProcess()
	{
		int  = 0;
		int _2 = 0;
		GameStaticVar.gamePlayer._0024WcD(30200, out , out _2);
		if ( != 0)
		{
			return (float)_2 / (float);
		}
		return 0f;
	}

	public static bool IsOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TianDiCollect);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XunTianJiEnter, _1))
		{
			result = false;
		}
		return result;
	}

	public XunTianJiEnterUITask(string _1)
		: base(typeof(XunTianJiEnterUITask).Name)
	{
	}

	public static XunTianJiEnterUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XunTianJiEnterUITask).Name);
		XunTianJiEnterUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as XunTianJiEnterUITask;
		if (obj == null)
		{
			Debug.LogError("start XunTianJiEnterUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnItemClick -= OnItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XunTianJiEnterUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnItemClick += OnItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XunTianJiEnterUITask.OnBackButtonClick");
		UIProcess showOrCloseUIProcess = m_mainCtrl.GetShowOrCloseUIProcess(_1: false);
		if (showOrCloseUIProcess != null)
		{
			PlayUIProcess(showOrCloseUIProcess, _1: true, delegate
			{
				ReturnPrevUITask();
				Pause();
			});
		}
		else
		{
			ReturnPrevUITask();
			Pause();
		}
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("XunTianJiEnterUITask.OnDescButtonClick");
	}

	private void OnItemClick(int _1)
	{
		Debug.Log("XunTianJiEnterUITask.OnItemClick");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(_1) != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(configDataUnrealSeaSetting.ActivityID);
			if (iLBOperationalActivityBase == null)
			{
				UnRealSeaManualUITask_V5.StartUITask(configDataUnrealSeaSetting.ActivityID, 0, m_currIntent);
				Pause();
			}
			else if (!iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			else if (m_currIntent is UIIntentReturnable && ((UIIntentReturnable)m_currIntent).PrevTaskIntent.TargetTaskName == typeof(UnRealSeaManualUITask).Name)
			{
				OnBackButtonClick(null);
			}
			else
			{
				UnRealSeaManualUITask.StartUITask(configDataUnrealSeaSetting.ActivityID, 0, m_currIntent);
				Pause();
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
