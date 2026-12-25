using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSelectUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidSelectUILayer",
			m_layerResPath = ConstDefine.m_caveRaidSelectResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidSelectUIController"),
			m_ctrlName = "CaveRaidSelectUIController"
		}
	};

	private CaveRaidSelectUIController m_mainCtrl;

	private CaveRaidGroupInfo m_openedGroupInfo;

	private CaveRaidInfo m_selectedInfo;

	private MountainSeasonState m_curState;

	private bool m_needLoadEnd;

	private bool m_canClick;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidSelectUITask StartTask(UIIntent p1, bool p2 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CaveRaidSelectUITask).Name);
		uIIntentReturnable.SetParam("needLoadEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CaveRaidSelectUITask result))
		{
			Debug.LogError("start CaveRaidSelectUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidSelectUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_needLoadEnd = p1.GetStructParam<bool>("needLoadEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidSelectUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = OnReturnBtnClicked;
			m_mainCtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
			m_mainCtrl.actionOnStartBtnClicked = OnStartBtnClicked;
			m_mainCtrl.actionOnClicked = OnItemCtrlClicked;
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = null;
			m_mainCtrl.actionOnExplainBtnClicked = null;
			m_mainCtrl.actionOnStartBtnClicked = null;
			m_mainCtrl.actionOnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 50);
	}

	private void RegisterListener()
	{
		GameStaticVar.gamePlayer._0024oPd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		GameStaticVar.gamePlayer._0024OPd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnSeasonRefresh(DateTime p1)
	{
		if (State == TaskState.Running)
		{
			UpdateState(p1: false);
		}
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateState(p1: false);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim(() =>
			{
				m_canClick = true;
			});
			UpdateState(p1: true);
		}
		else
		{
			UpdateState(p1: false);
		}
		if (m_needLoadEnd)
		{
			m_needLoadEnd = false;
			LoadingUITask.StopLoadingUITask();
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			Pause();
			ReturnPrevUITask();
		}
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Mountain);
	}

	private void OnStartBtnClicked()
	{
		switch (m_curState)
		{
		case MountainSeasonState.Completed:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CaveRaidSelectItemCompleted);
			break;
		case MountainSeasonState.Working:
			StartCaveRaid(p1: true);
			break;
		case MountainSeasonState.NotStart:
		{
			if (m_selectedInfo == null || !m_selectedInfo.isUnlocked)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CaveRaidSelectItemLocked);
				break;
			}
			if (CaveRaidSweepTipUITask.CanSweepLevel(m_selectedInfo.level))
			{
				CaveRaidSweepTipUITask.StartTask(m_selectedInfo.id, m_currIntent);
				break;
			}
			int num = GameStaticVar.gamePlayer._0024wjD();
			string empty = string.Empty;
			empty = ((num > m_selectedInfo.dangerLevel) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidSelectItemConfirm) : ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidSelectItemConfirmDanger));
			MessageBox.Show(string.Format(empty, m_selectedInfo.level, m_selectedInfo.maxLevel), () =>
			{
				new MountainGetNodesNetTask(m_selectedInfo.id).Start(() =>
				{
					m_mainCtrl.UpdateResourceGroup();
					StartCaveRaid(p1: false);
				});
			}, null);
			break;
		}
		}
	}

	private void OnItemCtrlClicked(CaveRaidInfo p1)
	{
		if (!p1.isUnlocked)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidSelectItemLocked));
		}
		else if (m_curState == MountainSeasonState.NotStart)
		{
			m_selectedInfo = p1;
			m_mainCtrl.Select(m_selectedInfo);
		}
		else if (m_selectedInfo != p1)
		{
			string empty = string.Empty;
			empty = ((m_curState != MountainSeasonState.Working) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidSelectItemCompleted) : ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidSelectItemRunning));
			TipWindowUITask.ShowTipWindow(empty);
		}
	}

	private void UpdateState(bool p1)
	{
		m_openedGroupInfo = Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_Mountain) as CaveRaidGroupInfo;
		m_openedGroupInfo.UpdateState();
		if (p1)
		{
			m_selectedInfo = null;
		}
		m_curState = GameStaticVar.gamePlayer._0024Ozd();
		int num = GameStaticVar.gamePlayer._0024Kzd();
		if (m_curState != MountainSeasonState.NotStart && ConfigDataLoader.Instance.GetConfigDataMountainInfo(num) != null)
		{
			for (int i = 0; i < m_openedGroupInfo.itemInfoList.Count; i++)
			{
				if (m_openedGroupInfo.itemInfoList.get_Item(i) is CaveRaidInfo caveRaidInfo && caveRaidInfo.id == num)
				{
					m_selectedInfo = caveRaidInfo;
				}
			}
		}
		if (m_selectedInfo == null)
		{
			for (int num2 = m_openedGroupInfo.itemInfoList.Count - 1; num2 >= 0; num2--)
			{
				if (m_openedGroupInfo.itemInfoList.get_Item(num2) is CaveRaidInfo { isOpened: not false, isUnlocked: not false } caveRaidInfo2)
				{
					m_selectedInfo = caveRaidInfo2;
					break;
				}
			}
		}
		m_mainCtrl.UpdateView(m_openedGroupInfo, m_selectedInfo, m_curState);
	}

	private void StartCaveRaid(bool p1)
	{
		if (m_canClick)
		{
			m_canClick = false;
			Action p2 = () =>
			{
				Pause();
				CaveRaidScrollUITask.StartTask(m_currIntent, p1, null);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, p2);
		}
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}
}
