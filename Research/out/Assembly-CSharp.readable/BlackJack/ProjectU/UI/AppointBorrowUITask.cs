using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointBorrowUITask(string p1) : UITask(typeof(AppointBorrowUITask).Name)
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

	public static AppointBorrowUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(AppointBorrowUITask).Name);
		return UIManager.Instance.StartUITask(p2) as AppointBorrowUITask;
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
			m_mainCtrl.SetButtonClickListener("m_blackBGImage", null);
		}
		AppointBorrowUIController mainCtrl = m_mainCtrl;
		mainCtrl.EventOnItemClick = (Action<AppointBorrowItemCtrl>)Delegate.Remove(mainCtrl.EventOnItemClick, new Action<AppointBorrowItemCtrl>(EventOnItemClick));
		AppointBorrowUIController mainCtrl2 = m_mainCtrl;
		mainCtrl2.EventOnBorrowCb = (Action<AppointBorrowItemCtrl>)Delegate.Remove(mainCtrl2.EventOnBorrowCb, new Action<AppointBorrowItemCtrl>(EventOnBorrowCb));
		Singleton<EventManager>.Instance._0024Yob(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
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
			Singleton<EventManager>.Instance._0024wob(EventID.Appoint_ChgFish, PlayerContext_OnFishChange);
			Singleton<EventManager>.Instance._0024wob(EventID.Appoint_SetUseDailyRewardTimes, PlayerContext_OnFishChange);
			AppointBorrowUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnItemClick = (Action<AppointBorrowItemCtrl>)Delegate.Combine(mainCtrl.EventOnItemClick, new Action<AppointBorrowItemCtrl>(EventOnItemClick));
			AppointBorrowUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnBorrowCb = (Action<AppointBorrowItemCtrl>)Delegate.Combine(mainCtrl2.EventOnBorrowCb, new Action<AppointBorrowItemCtrl>(EventOnBorrowCb));
		}
	}

	private void EventOnBorrowCb(AppointBorrowItemCtrl p1)
	{
		GameFunctionType funType = p1.m_appointInfoConf.FunctionType;
		bool flag = GameStaticVar.gamePlayer._0024eud().Contains(funType);
		StartSetUseDailyRewardTime(funType, !flag, (GameFunctionType gameFunctionType) =>
		{
			List<GameFunctionType> list = GameStaticVar.gamePlayer._0024eud();
			if (GameStaticVar.gamePlayer._0024Eud() == funType && !list.Contains(funType))
			{
				StartSetPreferDailyRewardTimes(GameFunctionType.GameFunctionType_None);
			}
		});
	}

	private void EventOnItemClick(AppointBorrowItemCtrl p1)
	{
		GameFunctionType functionType = p1.m_appointInfoConf.FunctionType;
		if (functionType == GameStaticVar.gamePlayer._0024Eud())
		{
			StartSetPreferDailyRewardTimes(GameFunctionType.GameFunctionType_None);
		}
		else if (!GameStaticVar.gamePlayer._0024eud().Contains(functionType))
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_AppointTip5);
			ConfigDataGameFunctionOpenInfo functionInfo = CommonUtility.GetFunctionInfo(functionType);
			MessageBox.Show(string.Format(format, functionInfo.Name), () =>
			{
				SetPreferDailyRewardTimes(p1.m_appointInfoConf.FunctionType);
			}, () =>
			{
			});
		}
		else
		{
			SetPreferDailyRewardTimes(functionType);
		}
	}

	private void SetPreferDailyRewardTimes(GameFunctionType p1)
	{
		StartSetPreferDailyRewardTimes(p1, (GameFunctionType gameFunctionType) =>
		{
			if (!GameStaticVar.gamePlayer._0024eud().Contains(p1))
			{
				StartSetUseDailyRewardTime(p1, p2: true);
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
		m_appointInfo = GameStaticVar.gamePlayer._0024Cud();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_appointInfo);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnFoodBoxAllocateBtnClick(UIControllerBase p1)
	{
		AppointEnergyUITask.StartUITask(m_currIntent, AppointEnergyUITask.EnergyFromType.FoodBox);
	}

	private void OnPasteButtonCb(UIControllerBase p1)
	{
		AppointEnergyUITask.StartUITask(m_currIntent);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void StartSetUseDailyRewardTime(GameFunctionType p1, bool p2, Action<GameFunctionType> p3 = null)
	{
		AppointSetUseDailyRewardTimesNetTask appointSetUseDailyRewardTimesNetTask = new AppointSetUseDailyRewardTimesNetTask(p1, p2);
		appointSetUseDailyRewardTimesNetTask.EventOnStop += (Task task) =>
		{
			AppointSetUseDailyRewardTimesNetTask appointSetUseDailyRewardTimesNetTask2 = task as AppointSetUseDailyRewardTimesNetTask;
			if (appointSetUseDailyRewardTimesNetTask2.Result == 0)
			{
				Refresh();
				if (p3 != null)
				{
					p3(p1);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(appointSetUseDailyRewardTimesNetTask2.Result);
			}
		};
		appointSetUseDailyRewardTimesNetTask.Start();
	}

	private void StartSetPreferDailyRewardTimes(GameFunctionType p1, Action<GameFunctionType> p2 = null)
	{
		AppointSetPreferDailyRewardTimesNetTask appointSetPreferDailyRewardTimesNetTask = new AppointSetPreferDailyRewardTimesNetTask(p1);
		appointSetPreferDailyRewardTimesNetTask.EventOnStop += (Task task) =>
		{
			AppointSetPreferDailyRewardTimesNetTask appointSetPreferDailyRewardTimesNetTask2 = task as AppointSetPreferDailyRewardTimesNetTask;
			if (appointSetPreferDailyRewardTimesNetTask2.Result == 0)
			{
				if (p2 != null)
				{
					p2(p1);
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
		Singleton<EventManager>.Instance._0024bOb(EventID.Appoint_SetUseDailyRewardTimes);
		StartUpdatePipeLine();
	}
}
