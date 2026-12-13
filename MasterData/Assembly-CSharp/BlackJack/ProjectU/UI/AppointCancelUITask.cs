using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointCancelUITask(string _1) : UITask(typeof(AppointCancelUITask).Name)
{
	private AppointCancelUIController m_mainCtrl;

	private AppointInfo m_appointInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AppointCancelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/SearchGodStopDelegationUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AppointCancelUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AppointCancelUIController"),
			m_ctrlName = "AppointCancelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AppointCancelUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AppointCancelUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as AppointCancelUITask;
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
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
		}
		m_playerContext.EventOnAppointCompleteNtf -= PlayerContextOnEventOnAppointCompleteNtf;
		base.OnStop();
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as AppointCancelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pasteButton", OnCancelClick);
			m_mainCtrl.SetButtonClickListener("m_sureButton", OnCancelClick);
		}
		m_playerContext.EventOnAppointCompleteNtf += PlayerContextOnEventOnAppointCompleteNtf;
	}

	private void PlayerContextOnEventOnAppointCompleteNtf(AppointCompleteInfo _1)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null && AppointUtils.IsAppointRunning())
		{
			m_mainCtrl.ShowTimes();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_appointInfo = GameStaticVar.gamePlayer._0024Atd();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(m_appointInfo);
		AppointUtils.RecordRound();
		AppointUtils.UpdateRedPoint();
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnCancelClick(UIControllerBase _1)
	{
		if (m_appointInfo.State == AppointState.Running)
		{
			int _2 = 0;
			if (!GameStaticVar.gamePlayer._0024sgD(out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_AppointTip3), StartCancel, () =>
				{
				});
			}
		}
		else
		{
			Reset();
		}
	}

	private void ReturnMain(int _1, int _1)
	{
		Action closeDelegate = () =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				AppointMainUITask.StartUITask((m_currIntent as UIIntentReturnable).PrevTaskIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(AppointMainUITask));
					Stop();
				});
			});
		};
		Singleton<EventManager>.Instance._0024vNb(EventID.Appoint_StateChg);
		AppointUtils.ResetRecordRound();
		AppointUtils.UpdateRedPoint();
		int num = m_mainCtrl.ShowAddProgress(_1, _1);
		if (num >= 0)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
			Singleton<TimerManager>.Instance.Start((float)(num + 1) * 0.2f, () =>
			{
				closeDelegate();
				LockUITask.HideLockUI();
			});
		}
		else
		{
			closeDelegate();
		}
	}

	private void Reset()
	{
		int preLv = GameStaticVar.gamePlayer._0024uiD();
		int preExp = GameStaticVar.gamePlayer._0024viD();
		AppointResetNetTask appointResetNetTask = new AppointResetNetTask();
		appointResetNetTask.EventOnStop += (Task task) =>
		{
			AppointResetNetTask appointResetNetTask2 = task as AppointResetNetTask;
			if (appointResetNetTask2.Result == 0)
			{
				ReturnMain(preLv, preExp);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointResetNetTask2.Result);
			}
		};
		appointResetNetTask.Start();
	}

	private void StartCancel()
	{
		AppointCancelNetTask appointCancelNetTask = new AppointCancelNetTask();
		appointCancelNetTask.EventOnStop += (Task task) =>
		{
			AppointCancelNetTask appointCancelNetTask2 = task as AppointCancelNetTask;
			if (appointCancelNetTask2.Result == 0)
			{
				ReturnMain(GameStaticVar.gamePlayer._0024uiD(), GameStaticVar.gamePlayer._0024viD());
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointCancelNetTask2.Result);
			}
		};
		appointCancelNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
