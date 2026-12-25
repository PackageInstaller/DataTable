using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointCancelUITask(string p1) : UITask(typeof(AppointCancelUITask).Name)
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

	public static AppointCancelUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(AppointCancelUITask).Name);
		return UIManager.Instance.StartUITask(p2) as AppointCancelUITask;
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

	private void PlayerContextOnEventOnAppointCompleteNtf(AppointCompleteInfo p1)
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
		m_appointInfo = GameStaticVar.gamePlayer._0024Cud();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_appointInfo);
		AppointUtils.RecordRound();
		AppointUtils.UpdateRedPoint();
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnCancelClick(UIControllerBase p1)
	{
		if (m_appointInfo.State == AppointState.Running)
		{
			int p2 = 0;
			if (!GameStaticVar.gamePlayer._0024uhD(out p2))
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			else
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AppointTip3), StartCancel, () =>
				{
				});
			}
		}
		else
		{
			Reset();
		}
	}

	private void ReturnMain(int p1, int p2)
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
		Singleton<EventManager>.Instance._0024bOb(EventID.Appoint_StateChg);
		AppointUtils.ResetRecordRound();
		AppointUtils.UpdateRedPoint();
		int num = m_mainCtrl.ShowAddProgress(p1, p2);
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
		int preLv = GameStaticVar.gamePlayer._0024wjD();
		int preExp = GameStaticVar.gamePlayer._0024xjD();
		AppointResetNetTask appointResetNetTask = new AppointResetNetTask();
		appointResetNetTask.EventOnStop += (Task p1) =>
		{
			AppointResetNetTask appointResetNetTask2 = p1 as AppointResetNetTask;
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
		appointCancelNetTask.EventOnStop += (Task p1) =>
		{
			AppointCancelNetTask appointCancelNetTask2 = p1 as AppointCancelNetTask;
			if (appointCancelNetTask2.Result == 0)
			{
				ReturnMain(GameStaticVar.gamePlayer._0024wjD(), GameStaticVar.gamePlayer._0024xjD());
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointCancelNetTask2.Result);
			}
		};
		appointCancelNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
