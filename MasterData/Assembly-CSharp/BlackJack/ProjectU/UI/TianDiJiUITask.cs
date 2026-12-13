using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianDiJiUITask(string _1) : UITask(typeof(TianDiJiUITask).Name)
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

	public static bool IsOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_TianDiCollect);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TianDiCollect, _1))
		{
			result = false;
		}
		return result;
	}

	public static bool HasNewChapter()
	{
		return (byte)(0u | (YiJianLuHelper.HasNewChapter() ? 1u : 0u) | (XunTianJiEnterUITask.HasNewChapter() ? 1u : 0u)) != 0;
	}

	public static TianDiJiUITask StartUITask(UIIntent _1)
	{
		if (!IsOpen(_1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TianDiJiUITask).Name);
		TianDiJiUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as TianDiJiUITask;
		if (obj == null)
		{
			Debug.LogError("start TianDiJiUITask failed.");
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
		new GamePloEntryNetTask(GamePlotUtil.GetEntryIdByStorySumItemId(30200)).Send((GamePloEntryNetTask gamePloEntryNetTask) =>
		{
			if (gamePloEntryNetTask.Result == 0 && State == TaskState.Running && !(m_mainCtrl == null))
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnItemClick(TianDiCollectFunType _1)
	{
		Debug.Log("TianDiJiUITask.OnItemClick");
		if (!IsTianDiCollectFunOpen(_1, _1: true))
		{
			return;
		}
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		bool flag = false;
		switch (_1)
		{
		case TianDiCollectFunType.TianDiCollectFunType_SwordCompetition:
			YiJianLuMainUITask.StartTask(uIIntentReturnable.PrevTaskIntent);
			flag = true;
			break;
		case TianDiCollectFunType.TianDiCollectFunType_XunTianJi:
			if (XunTianJiEnterUITask.IsOpen(_1: true))
			{
				XunTianJiEnterUITask.StartUITask(uIIntentReturnable.PrevTaskIntent);
				flag = true;
			}
			break;
		case TianDiCollectFunType.TianDiCollectFunType_GodDemonStory:
			if (ShenMoBookEntryUITask.IsOpen(_1: true))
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("TianDiJiUITask.OnBackButtonClick");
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

	private bool IsTianDiCollectFunOpen(TianDiCollectFunType _1, bool _1 = false)
	{
		ConfigDataTianDiCollectInfo configDataTianDiCollectInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectInfo((int)_1);
		if (configDataTianDiCollectInfo == null)
		{
			return false;
		}
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024kkD(configDataTianDiCollectInfo.UnLockCondition, out _2))
		{
			return true;
		}
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(configDataTianDiCollectInfo.UnlockDesc);
		}
		return false;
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
