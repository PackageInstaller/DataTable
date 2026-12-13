using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouMainUITask(string _1) : UITask(typeof(XiYouMainUITask).Name)
{
	public enum XiYouShowState
	{
		Open,
		Formation,
		Show,
		ShowClose,
		ShowEnd,
		NotOpen
	}

	private XiYouMainUIController m_mainCtrl;

	private ILBOperationalActivityBase m_activityInfo;

	private XiYouShowState m_showState = XiYouShowState.Formation;

	private XiYouPlotUIController m_plotUIController;

	protected bool m_isDraging;

	private XiYouUnitShowInfo m_unitShowInfo;

	private ConfigDataUnrealSeaInfo m_curSeaInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouMainUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouPlotUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouMainUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouMainUIController"),
			m_ctrlName = "XiYouMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouMainUI",
			m_attachPath = "./Root/Main/CurtainGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouPlotUIController"),
			m_ctrlName = "XiYouPlotUIController"
		}
	};

	public bool m_isPlayShow;

	public XiYouShowState ShowState => m_showState;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected bool IsDraging
	{
		get
		{
			return m_isDraging;
		}
		set
		{
			_ = m_isDraging;
			m_isDraging = value;
		}
	}

	public static XiYouMainUITask StartUITask(UIIntent _1, XiYouShowState _1 = XiYouShowState.Open)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouMainUITask).Name);
		uIIntentReturnable.SetParam("XiYouShowState", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as XiYouMainUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		XiYouUtils.ClearInfo();
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		base.OnStop();
	}

	protected override void OnPause()
	{
		m_mainCtrl.CleanCache();
		XiYouUtils.ClearInfo();
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		base.OnPause();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClick -= EventOnClick;
			m_mainCtrl.EventOnDragBeginInFormation -= EventOnDragBegin;
			m_mainCtrl.EventOnDragEndInFormation -= EventOnDragEnd;
		}
		Singleton<EventManager>.Instance._0024tNb<DramaEventArgs>(EventID.DramaEventStart, OnShowText);
		Singleton<EventManager>.Instance._0024SNb(EventID.DramaEventEnd, OnHideText);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouMainUIController;
		}
		if (m_uiCtrlArray.Length != 1)
		{
			m_plotUIController = m_uiCtrlArray[1] as XiYouPlotUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leftButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_openingButton", OnStartOpenClick);
			m_mainCtrl.SetButtonClickListener("m_rightButton", OnReviewClick);
			m_mainCtrl.SetButtonClickListener("m_startPerformingButton", OnStartShowClick);
			m_mainCtrl.EventOnClick += EventOnClick;
			m_mainCtrl.EventOnDragBeginInFormation += EventOnDragBegin;
			m_mainCtrl.EventOnDragEndInFormation += EventOnDragEnd;
		}
		m_mainCtrl.SetBelongTask(this);
		Singleton<EventManager>.Instance._0024QNb<DramaEventArgs>(EventID.DramaEventStart, OnShowText);
		Singleton<EventManager>.Instance._0024qNb(EventID.DramaEventEnd, OnHideText);
	}

	private void OnShowText(DramaEventArgs _1)
	{
		m_mainCtrl.SetWenBenText(_1.m_param1);
	}

	private void OnHideText()
	{
		m_mainCtrl.SetWenBenText(0);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick(Time.deltaTime);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_activityInfo = XiYouUtils.GetActivityInfo();
		m_curSeaInfo = XiYouUtils.GetGetCurSeaInfo();
		m_unitShowInfo = XiYouUtils.GetCurXiYOuUnitInfo();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.ClearCharActor();
		m_mainCtrl.SetInfo(m_curSeaInfo, m_unitShowInfo);
		SetState(m_showState);
		m_mainCtrl.UpdatePanel();
		XiYouUtils.RecordStoryRedPoint();
		XiYouUtils.UpdateRedPoint();
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnReviewClick(UIControllerBase _1)
	{
		if (!m_isPlayShow)
		{
			XiYouStoryLineReviewUITask.StartUITask(m_currIntent);
		}
	}

	protected void OnStartOpenClick(UIControllerBase _1)
	{
		StartOpenShow();
	}

	protected void OnStartShowClick(UIControllerBase _1)
	{
		StartShow();
	}

	private void OnEnterSection(XiYouUnitShowInfo _1)
	{
		if (_1.m_lineSectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.m_lineSectionId).DialogId, DialogCallType.Normal, delegate
			{
				OnDlgEnd(_1.m_lineSectionId);
			});
			OnDialogShow();
		}
		else
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.m_lineSectionId);
			StartLevel(ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel));
		}
	}

	public void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityInfo._0024pIe(), _1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnDialogShow()
	{
	}

	private void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		m_mainCtrl.CleanCache();
		m_showState = XiYouShowState.Open;
		StartUpdatePipeLine();
	}

	public static void StartLevel(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.BattleSceneId))
		{
			if (!XiYouUtils.IsActivityOpen())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZiD(_1.EnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				new UnRealSeaBattleReqNetTask(XiYouUtils.GetActivityInfo()._0024pIe(), _1).Start();
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_showState = uIIntentCustom.GetStructParam<XiYouShowState>("XiYouShowState");
		}
		if (XiYouUtils.GetCurXiYOuUnitInfo() == null)
		{
			m_showState = XiYouShowState.NotOpen;
		}
		else if (XiYouUtils.GetCurXiYOuUnitInfo().m_isCaiDan)
		{
			if (LocalUserConfig.Instance.Data.XiYouEnter == 2)
			{
				m_showState = XiYouShowState.ShowEnd;
			}
			else
			{
				m_showState = XiYouShowState.Show;
			}
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XiYouPYX_BGM_Slow");
	}

	public void SetState(XiYouShowState _1)
	{
		m_showState = _1;
		m_isPlayShow = false;
		m_mainCtrl.m_openingButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_startPerformingButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_dragingRoot.SetActiveSafely(_1: true);
		m_mainCtrl.m_plotDescriptionPanel.SetActiveSafely(_1: false);
		m_mainCtrl.m_onlyDialogue.SetActiveSafely(_1: false);
		m_mainCtrl.m_layoutGroup.SetActiveSafely(_1: false);
		m_mainCtrl.m_explainButton.SetActiveSafely(_1: true);
		m_mainCtrl.m_rightButton.SetActiveSafely(_1: true);
		m_mainCtrl.m_leftButton.SetActiveSafely(_1: true);
		m_mainCtrl.ClearTimeSpine();
		if (m_showState == XiYouShowState.Formation)
		{
			m_mainCtrl.m_layoutGroup.SetActiveSafely(_1: true);
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Show");
			m_mainCtrl.m_main.SetToUIStateExtra("PlaceShow", true);
			m_mainCtrl.m_plotDescriptionPanel.SetActiveSafely(_1: false);
			m_mainCtrl.m_startPerformingButton.SetActiveSafely(_1: true);
			m_mainCtrl.UpdateSpine();
			if (m_unitShowInfo != null && m_unitShowInfo.m_xiYouShowConf != null)
			{
				m_mainCtrl.ShowDescPanel(m_unitShowInfo.m_xiYouShowConf.Content, m_unitShowInfo.m_xiYouShowConf.ContentSound, _1: false);
			}
		}
		else if (m_showState == XiYouShowState.Open)
		{
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Close", true);
			m_mainCtrl.m_openingButton.SetActiveSafely(_1: true);
			m_mainCtrl.m_dragingRoot.SetActiveSafely(_1: false);
		}
		else if (m_showState == XiYouShowState.Show)
		{
			AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Show", true);
			m_mainCtrl.m_main.SetToUIStateExtra("Interpretation", true);
			m_mainCtrl.m_dragingRoot.SetActiveSafely(_1: true);
			OnHideText();
			m_mainCtrl.SetSpineActive(_1: false);
			m_mainCtrl.m_rightButton.SetActiveSafely(_1: false);
			m_mainCtrl.m_leftButton.SetActiveSafely(_1: false);
			m_mainCtrl.m_explainButton.SetActiveSafely(_1: false);
			m_isPlayShow = true;
			m_mainCtrl.CreateTimeLineSpine();
			AudioPlayUtility.PlayUISound("Stop_UIENV");
			AudioPlayUtility.PlayUISound("UI_XiYou_YanYiKaiChang");
			ConfigDataUnrealSeaXiYouShow xiYouShowConf = m_unitShowInfo.m_xiYouShowConf;
			PlayShowDrama(xiYouShowConf, () =>
			{
				OnShowDramaEnd();
			});
		}
		else if (m_showState == XiYouShowState.ShowClose)
		{
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Close");
			m_mainCtrl.m_startPerformingButton.SetActiveSafely(_1: false);
			m_mainCtrl.m_openingButton.SetActiveSafely(_1: false);
			m_mainCtrl.m_dragingRoot.SetActiveSafely(_1: false);
		}
		else if (m_showState == XiYouShowState.ShowEnd)
		{
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Show", true);
			m_mainCtrl.m_main.SetToUIStateExtra("Interpretation", true);
			m_mainCtrl.m_dragingRoot.SetActiveSafely(_1: true);
			OnHideText();
			m_mainCtrl.SetSpineActive(_1: false);
			CreateShowEndSpine();
		}
		else if (m_showState == XiYouShowState.NotOpen)
		{
			int nextSeaInfoId = XiYouUtils.GetNextSeaInfoId();
			m_mainCtrl.m_curtainGroup.SetToUIStateExtra("Close", true);
			m_plotUIController.UpdatePanel(nextSeaInfoId);
			if (m_curSeaInfo == null || m_unitShowInfo == null)
			{
				m_mainCtrl.ShowNextSeaInfo(nextSeaInfoId);
			}
			m_mainCtrl.m_openingButton.SetActiveSafely(_1: false);
		}
	}

	public void StartOpenShow()
	{
		if (m_unitShowInfo != null)
		{
			SetState(XiYouShowState.Formation);
		}
	}

	public void StartShow()
	{
		if (!CanShow())
		{
			AudioPlayUtility.PlayUISound("UI_XiYou_YanYi_ZhunBeiShiBai");
		}
		else
		{
			SetState(XiYouShowState.Show);
		}
	}

	private void OnShowDramaEnd()
	{
		PlayerSettingUITask.SetSpeed(LocalUserConfig.Instance.Data.SpeedUp);
		if (m_unitShowInfo.m_isCaiDan)
		{
			m_isPlayShow = false;
			if (m_unitShowInfo.m_lineSectionId == ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_XiYouShowCloseId))
			{
				LocalUserConfig.Instance.Data.XiYouEnter = 1;
				LocalUserConfig.Instance.Save();
				SetState(XiYouShowState.ShowClose);
				Singleton<TimerManager>.Instance.Start(1f, () =>
				{
					Pause();
					ReturnPrevUITask();
				});
			}
			else
			{
				LocalUserConfig.Instance.Data.XiYouEnter = 2;
				LocalUserConfig.Instance.Save();
				SetState(XiYouShowState.ShowEnd);
			}
		}
		else
		{
			SetState(XiYouShowState.ShowClose);
			Singleton<TimerManager>.Instance.Start(1f, () =>
			{
				m_isPlayShow = false;
				OnEnterSection(m_unitShowInfo);
			});
		}
	}

	private void CreateShowEndSpine()
	{
		m_mainCtrl.CreateTimeLineSpine();
		if (m_mainCtrl.m_timelineSpine != null)
		{
			m_mainCtrl.m_timelineSpine.Play("Caidan_2", null, 0f, _1: true);
		}
	}

	private void PlayShowDrama(ConfigDataUnrealSeaXiYouShow _1, Action _1)
	{
		Singleton<DramaSpineManager>.Instance.RefreshAllContainersData();
		Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.Global);
		XiYouUtils.LoadXiYouDrama(_1, m_mainCtrl.m_spineTimeLineDummy.transform).Register().Start(_1);
	}

	public void StartReviewShow(ConfigDataUnrealSeaInfo _1, LineSectionInfo _1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		m_unitShowInfo = XiYouUtils.GetCurXiYOuUnitInfoById(_1, _1);
		m_curSeaInfo = _1;
		m_mainCtrl.SetInfo(_1, m_unitShowInfo);
		m_mainCtrl.UpdatePanel();
		SetState(XiYouShowState.Formation);
	}

	private void EventOnClick(int _1)
	{
	}

	private void EventOnDragBegin(int _1)
	{
	}

	private void EventOnDragEnd(Vector2 _1)
	{
	}

	private bool CanShow()
	{
		XiYouUnitShowInfo unitShowInfo = m_unitShowInfo;
		Dictionary<int, int> selIds = m_mainCtrl.m_selIds;
		for (int i = 0; i < unitShowInfo.m_xiYouShowConf.SectionShow.Count; i++)
		{
			SectionShow sectionShow = unitShowInfo.m_xiYouShowConf.SectionShow.get_Item(i);
			int value = 0;
			if (!selIds.TryGetValue(sectionShow.PosIndex, out value) || value != sectionShow.ItemId)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiyouFormationTip2);
				return false;
			}
		}
		return true;
	}
}
