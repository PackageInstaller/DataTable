using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianDiJiUITask(string p1) : UITask(typeof(TianDiJiUITask).Name)
{
	private TianDiJiUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TianDiJiUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RiftPrefab_ABS/TianDiJiUIPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiJiUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiJiUIController"),
			m_ctrlName = "TianDiJiUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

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
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TianDiCollect, p1))
		{
			result = false;
		}
		return result;
	}

	public static bool HasNewChapter()
	{
		return (byte)(0u | (YiJianLuHelper.HasNewChapter() ? 1u : 0u) | (XunTianJiEnterUITask.HasNewChapter() ? 1u : 0u)) != 0;
	}

	public static TianDiJiUITask StartUITask(UIIntent p1)
	{
		if (!IsOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(TianDiJiUITask).Name);
		TianDiJiUITask obj = UIManager.Instance.StartUITask(p2, p2: true) as TianDiJiUITask;
		if (obj == null)
		{
			Debug.LogError("start TianDiJiUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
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
			m_mainCtrl = m_uiCtrlArray[0] as TianDiJiUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
			m_mainCtrl.EventOnItemClick += OnItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		new GamePloEntryNetTask(GamePlotUtil.GetEntryIdByStorySumItemId(30200)).Send((GamePloEntryNetTask p1) =>
		{
			if (p1.Result == 0 && State == TaskState.Running && !(m_mainCtrl == null))
			{
				m_mainCtrl.UpdatePanel();
			}
		});
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnItemClick(TianDiCollectFunType p1)
	{
		Debug.Log("TianDiJiUITask.OnItemClick");
		if (!IsTianDiCollectFunOpen(p1, p2: true))
		{
			return;
		}
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		bool flag = false;
		switch (p1)
		{
		case TianDiCollectFunType.TianDiCollectFunType_SwordCompetition:
			YiJianLuMainUITask.StartTask(uIIntentReturnable.PrevTaskIntent);
			flag = true;
			break;
		case TianDiCollectFunType.TianDiCollectFunType_XunTianJi:
			if (XunTianJiEnterUITask.IsOpen(p1: true))
			{
				XunTianJiEnterUITask.StartUITask(uIIntentReturnable.PrevTaskIntent);
				flag = true;
			}
			break;
		case TianDiCollectFunType.TianDiCollectFunType_GodDemonStory:
			if (ShenMoBookEntryUITask.IsOpen(p1: true))
			{
				ShenMoBookEntryUITask.StartUITask(uIIntentReturnable.PrevTaskIntent);
				flag = true;
			}
			break;
		}
		if (flag)
		{
			Pause();
			UIManager.Instance.FindUITaskWithName(uIIntentReturnable.PrevTaskIntent.TargetTaskName)?.Pause();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("TianDiJiUITask.OnBackButtonClick");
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

	private bool IsTianDiCollectFunOpen(TianDiCollectFunType p1, bool p2 = false)
	{
		ConfigDataTianDiCollectInfo configDataTianDiCollectInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectInfo((int)p1);
		if (configDataTianDiCollectInfo == null)
		{
			return false;
		}
		int p3 = 0;
		if (GameStaticVar.gamePlayer._0024cQD(configDataTianDiCollectInfo.UnLockCondition, out p3))
		{
			return true;
		}
		if (p2)
		{
			TipWindowUITask.ShowTipWindow(configDataTianDiCollectInfo.UnlockDesc);
		}
		return false;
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
