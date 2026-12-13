using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointBorrowUITask(string _1) : UITask(typeof(AppointBorrowUITask).Name)
{
	private AppointBorrowUIController m_mainCtrl;

	private AppointInfo m_appointInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AppointBorrowUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/SearchGodBorrowUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AppointBorrowUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AppointBorrowUIController"),
			m_ctrlName = "AppointBorrowUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AppointBorrowUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AppointBorrowUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as AppointBorrowUITask;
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
			m_mainCtrl.SetButtonClickListener("m_blackBGImage", null);
		}
		AppointBorrowUIController mainCtrl = m_mainCtrl;
		mainCtrl.EventOnItemClick = (Action<AppointBorrowItemCtrl>)Delegate.Remove(mainCtrl.EventOnItemClick, new Action<AppointBorrowItemCtrl>(EventOnItemClick));
		AppointBorrowUIController mainCtrl2 = m_mainCtrl;
		mainCtrl2.EventOnBorrowCb = (Action<AppointBorrowItemCtrl>)Delegate.Remove(mainCtrl2.EventOnBorrowCb, new Action<AppointBorrowItemCtrl>(EventOnBorrowCb));
		Singleton<EventManager>.Instance._0024SNb(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
		Singleton<EventManager>.Instance._0024SNb(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as AppointBorrowUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGImage", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pasteButton", OnPasteButtonCb);
			m_mainCtrl.SetButtonClickListener("m_foodBoxAllocateBtn", OnFoodBoxAllocateBtnClick);
			Singleton<EventManager>.Instance._0024qNb(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
			Singleton<EventManager>.Instance._0024qNb(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
			AppointBorrowUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnItemClick = (Action<AppointBorrowItemCtrl>)Delegate.Combine(mainCtrl.EventOnItemClick, new Action<AppointBorrowItemCtrl>(EventOnItemClick));
			AppointBorrowUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnBorrowCb = (Action<AppointBorrowItemCtrl>)Delegate.Combine(mainCtrl2.EventOnBorrowCb, new Action<AppointBorrowItemCtrl>(EventOnBorrowCb));
		}
	}

	private void EventOnBorrowCb(AppointBorrowItemCtrl _1)
	{
		GameFunctionType funType = _1.m_appointInfoConf.FunctionType;
		bool flag = GameStaticVar.gamePlayer._0024ctd().Contains(funType);
		StartSetUseDailyRewardTime(funType, !flag, delegate
		{
			List<GameFunctionType> list = GameStaticVar.gamePlayer._0024ctd();
			if (GameStaticVar.gamePlayer._0024Ctd() == funType && !list.Contains(funType))
			{
				StartSetPreferDailyRewardTimes(GameFunctionType.GameFunctionType_None);
			}
		});
	}

	private void EventOnItemClick(AppointBorrowItemCtrl _1)
	{
		GameFunctionType functionType = _1.m_appointInfoConf.FunctionType;
		if (functionType == GameStaticVar.gamePlayer._0024Ctd())
		{
			StartSetPreferDailyRewardTimes(GameFunctionType.GameFunctionType_None);
		}
		else if (!GameStaticVar.gamePlayer._0024ctd().Contains(functionType))
		{
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_AppointTip5);
			ConfigDataGameFunctionOpenInfo functionInfo = CommonUtility.GetFunctionInfo(functionType);
			MessageBox.Show(string.Format(format, functionInfo.Name), () =>
			{
				SetPreferDailyRewardTimes(_1.m_appointInfoConf.FunctionType);
			}, () =>
			{
			});
		}
		else
		{
			SetPreferDailyRewardTimes(functionType);
		}
	}

	private void SetPreferDailyRewardTimes(GameFunctionType _1)
	{
		StartSetPreferDailyRewardTimes(_1, delegate
		{
			if (!GameStaticVar.gamePlayer._0024ctd().Contains(_1))
			{
				StartSetUseDailyRewardTime(_1, true);
			}
		});
	}

	private void PlayerContext_OnFishChange()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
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
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnFoodBoxAllocateBtnClick(UIControllerBase _1)
	{
		AppointEnergyUITask.StartUITask(m_currIntent, AppointEnergyUITask.EnergyFromType.FoodBox);
	}

	private void OnPasteButtonCb(UIControllerBase _1)
	{
		AppointEnergyUITask.StartUITask(m_currIntent);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void StartSetUseDailyRewardTime(GameFunctionType _1, bool _1, Action<GameFunctionType> _1 = null)
	{
		AppointSetUseDailyRewardTimesNetTask appointSetUseDailyRewardTimesNetTask = new AppointSetUseDailyRewardTimesNetTask(_1, _1);
		appointSetUseDailyRewardTimesNetTask.EventOnStop += (Task task) =>
		{
			AppointSetUseDailyRewardTimesNetTask appointSetUseDailyRewardTimesNetTask2 = task as AppointSetUseDailyRewardTimesNetTask;
			if (appointSetUseDailyRewardTimesNetTask2.Result == 0)
			{
				Refresh();
				if (_1 != null)
				{
					_1(_1);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointSetUseDailyRewardTimesNetTask2.Result);
			}
		};
		appointSetUseDailyRewardTimesNetTask.Start();
	}

	private void StartSetPreferDailyRewardTimes(GameFunctionType _1, Action<GameFunctionType> _1 = null)
	{
		AppointSetPreferDailyRewardTimesNetTask appointSetPreferDailyRewardTimesNetTask = new AppointSetPreferDailyRewardTimesNetTask(_1);
		appointSetPreferDailyRewardTimesNetTask.EventOnStop += (Task task) =>
		{
			AppointSetPreferDailyRewardTimesNetTask appointSetPreferDailyRewardTimesNetTask2 = task as AppointSetPreferDailyRewardTimesNetTask;
			if (appointSetPreferDailyRewardTimesNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1(_1);
				}
				Refresh();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointSetPreferDailyRewardTimesNetTask2.Result);
			}
		};
		appointSetPreferDailyRewardTimesNetTask.Start();
	}

	private void Refresh()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.Appoint_SetUseDailyRewardTimes);
		StartUpdatePipeLine();
	}
}
