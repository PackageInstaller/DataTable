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
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID);
				if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static float GetProcess()
	{
		int p = 0;
		int p2 = 0;
		GameStaticVar.gamePlayer._0024YdD(30200, out p, out p2);
		if (p != 0)
		{
			return (float)p2 / (float)p;
		}
		return 0f;
	}

	public static bool IsOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TianDiCollect);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XunTianJiEnter, p1))
		{
			result = false;
		}
		return result;
	}

	public XunTianJiEnterUITask(string p1)
		: base(typeof(XunTianJiEnterUITask).Name)
	{
	}

	public static XunTianJiEnterUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(XunTianJiEnterUITask).Name);
		XunTianJiEnterUITask obj = UIManager.Instance.StartUITask(p2, p2: true) as XunTianJiEnterUITask;
		if (obj == null)
		{
			Debug.LogError("start XunTianJiEnterUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XunTianJiEnterUITask.OnBackButtonClick");
		UIProcess showOrCloseUIProcess = m_mainCtrl.GetShowOrCloseUIProcess(p1: false);
		if (showOrCloseUIProcess != null)
		{
			PlayUIProcess(showOrCloseUIProcess, p2: true, (UIProcess uIProcess, bool flag) =>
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

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("XunTianJiEnterUITask.OnDescButtonClick");
	}

	private void OnItemClick(int p1)
	{
		Debug.Log("XunTianJiEnterUITask.OnItemClick");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(p1) != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID);
			if (iLBOperationalActivityBase == null)
			{
				UnRealSeaManualUITask_V5.StartUITask(configDataUnrealSeaSetting.ActivityID, 0, m_currIntent);
				Pause();
			}
			else if (!iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
