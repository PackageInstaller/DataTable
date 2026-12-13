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

	public static CaveRaidSelectUITask StartTask(UIIntent _1, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CaveRaidSelectUITask).Name);
		uIIntentReturnable.SetParam("needLoadEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is CaveRaidSelectUITask result))
		{
			Debug.LogError("start CaveRaidSelectUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidSelectUITask(string _1)
		: base(_1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_needLoadEnd = _1.GetStructParam<bool>("needLoadEnd");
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
		GameStaticVar.gamePlayer._0024jkd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		GameStaticVar.gamePlayer._0024Jkd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnSeasonRefresh(DateTime _1)
	{
		if (State == TaskState.Running)
		{
			UpdateState(_1: false);
		}
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateState(_1: false);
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
			UpdateState(_1: true);
		}
		else
		{
			UpdateState(_1: false);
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
			StartCaveRaid(_1: true);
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
			int num = GameStaticVar.gamePlayer._0024VdD();
			string empty = string.Empty;
			empty = ((num > m_selectedInfo.dangerLevel) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidSelectItemConfirm) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidSelectItemConfirmDanger));
			MessageBox.Show(string.Format(empty, m_selectedInfo.level, m_selectedInfo.maxLevel), () =>
			{
				new MountainGetNodesNetTask(m_selectedInfo.id).Start(() =>
				{
					m_mainCtrl.UpdateResourceGroup();
					StartCaveRaid(_1: false);
				});
			}, null);
			break;
		}
		}
	}

	private void OnItemCtrlClicked(CaveRaidInfo _1)
	{
		if (!_1.isUnlocked)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidSelectItemLocked));
		}
		else if (m_curState == MountainSeasonState.NotStart)
		{
			m_selectedInfo = _1;
			m_mainCtrl.Select(m_selectedInfo);
		}
		else if (m_selectedInfo != _1)
		{
			string empty = string.Empty;
			empty = ((m_curState != MountainSeasonState.Working) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidSelectItemCompleted) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidSelectItemRunning));
			TipWindowUITask.ShowTipWindow(empty);
		}
	}

	private void UpdateState(bool _1)
	{
		m_openedGroupInfo = Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_Mountain) as CaveRaidGroupInfo;
		m_openedGroupInfo.UpdateState();
		if (_1)
		{
			m_selectedInfo = null;
		}
		m_curState = GameStaticVar.gamePlayer._0024CTd();
		int num = GameStaticVar.gamePlayer._0024Ytd();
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

	private void StartCaveRaid(bool _1)
	{
		if (m_canClick)
		{
			m_canClick = false;
			Action action = () =>
			{
				Pause();
				CaveRaidScrollUITask.StartTask(m_currIntent, _1, null);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}
}
