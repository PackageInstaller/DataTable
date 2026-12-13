using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftUITask(string _1) : UITask(typeof(RiftUITask).Name)
{
	private enum PipeLineStateMaskType
	{

	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftUILayer",
			m_layerResPath = ConstDefine.m_riftResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftUIController"),
			m_ctrlName = "RiftUIController"
		}
	};

	private RiftUIController m_mainCtrl;

	private ConfigDataRiftChapterInfo m_clickRiftChapterInfo;

	private ILBOperationalActivityBase m_challengeActivity;

	private float m_tickCounter;

	private int m_initBookId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RiftUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	public static RiftUITask StartTask(UIIntent _1, int _1, Action _1 = null)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", configDataRiftChapterInfo);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	public static RiftUITask StartTaskWithBookId(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftUITask).Name);
		uIIntentReturnable.SetParam("bookId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_quitBtn", null);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", null);
			m_mainCtrl.SetButtonClickListener("m_mainButton", null);
			m_mainCtrl.SetButtonClickListener("m_TianDiCollectButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeActivityButton", null);
			m_mainCtrl.EventOnToggleChange -= OnToggleChange;
		}
		UnRegisterUIEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnNewIntent(_1, _1);
	}

	private void InitDataFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_clickRiftChapterInfo = uIIntentReturnable.GetClassParam<ConfigDataRiftChapterInfo>("ConfigDataRiftChapterInfo");
			m_initBookId = uIIntentReturnable.GetStructParam<int>("bookId");
			if (m_clickRiftChapterInfo == null)
			{
				m_clickRiftChapterInfo = RiftUtils.GetLastSelectChapter();
			}
		}
	}

	private void SaveUIStateToIntent()
	{
		if (m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", m_clickRiftChapterInfo);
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
		m_challengeActivity = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_RiftChallenge);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			list.Add(item.Value.ChapterBGPrefabName);
		}
		foreach (KeyValuePair<int, ConfigDataRiftBookInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo())
		{
			list.Add(item2.Value.LogoImage);
			list.Add(item2.Value.LogoDarkImage);
		}
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as RiftUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_quitBtn", OnQuitCb);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnExplainBtnCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_TianDiCollectButton", OnTianDiCollectButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeActivityButton", OnChallengeActivityButtonClick);
			m_mainCtrl.EventOnToggleChange += OnToggleChange;
		}
		RegisterUIEvent();
	}

	private void RegisterUIEvent()
	{
		m_mainCtrl.EventOnSelectRiftChapter += RiftLevelUIController_OnSelectRiftChapter;
		m_mainCtrl.EventOnChangeRiftChapter += RiftUIController_OnChgSectionInfo;
	}

	private void UnRegisterUIEvent()
	{
		m_mainCtrl.EventOnSelectRiftChapter -= RiftLevelUIController_OnSelectRiftChapter;
		m_mainCtrl.EventOnChangeRiftChapter -= RiftUIController_OnChgSectionInfo;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, UIProcessEnd);
		}
		m_mainCtrl.UpdateView(m_clickRiftChapterInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (m_initBookId > 0 && m_mainCtrl != null)
		{
			m_mainCtrl.SetSelectBook(m_initBookId);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_tickCounter -= Time.unscaledDeltaTime;
			if (m_tickCounter < 0.01f)
			{
				m_tickCounter = 1f;
				m_mainCtrl.UpdateChallengeActivity(m_challengeActivity);
			}
		}
	}

	private void OnToggleChange(int _1)
	{
		m_tickCounter = -0.1f;
	}

	private void OnChallengeActivityButtonClick(UIControllerBase _1)
	{
		if (m_challengeActivity != null)
		{
			OperateActivityUITask.StartTask(m_currIntent, m_challengeActivity, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
				Pause();
			});
		}
	}

	private void OnQuitCb(UIControllerBase _1)
	{
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
		m_clickRiftChapterInfo = null;
		Stop();
		ReturnPrevUITask();
	}

	private void OnExplainBtnCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Rift);
	}

	private void RiftLevelUIController_OnSelectRiftChapter(ConfigDataRiftChapterInfo _1)
	{
		m_clickRiftChapterInfo = _1;
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024yrD(_1.ID, out _2))
		{
			UnLockHintUITask.StartByRiftChapter(_1.ID);
			return;
		}
		ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Normal, _1);
		ConfigDataRiftChapterInfo riftChapterInfo2 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Difficult, _1);
		ConfigDataRiftChapterInfo riftChapterInfo3 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Hard, _1);
		ConfigDataRiftChapterInfo lastSelectChapter = RiftUtils.GetLastSelectChapter();
		if (lastSelectChapter != null && (lastSelectChapter == riftChapterInfo || lastSelectChapter == riftChapterInfo3 || lastSelectChapter == riftChapterInfo2))
		{
			m_clickRiftChapterInfo = lastSelectChapter;
		}
		SaveUIStateToIntent();
		RiftMapUITask.StartTask(m_currIntent, m_clickRiftChapterInfo);
		Pause();
	}

	private void RiftLevelUIController_OnLoadAllResCompleted()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(RiftMapUITask));
		if (uITaskBase != null)
		{
			Pause();
			uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		}
	}

	private void RiftUIController_OnChgSectionInfo(ConfigDataRiftChapterInfo _1)
	{
		m_clickRiftChapterInfo = _1;
	}

	private void UIProcessEnd(UIProcess _1, bool _1)
	{
		if (_1)
		{
			NewEventHintUIUtil.ShowRiftNewEvent(m_clickRiftChapterInfo);
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnTianDiCollectButtonClick(UIControllerBase _1)
	{
		TianDiJiUITask.StartUITask(m_currIntent);
	}
}
