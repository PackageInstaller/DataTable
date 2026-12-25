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

public class RiftUITask(string p1) : UITask(typeof(RiftUITask).Name)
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

	public static RiftUITask StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(RiftUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	public static RiftUITask StartTask(UIIntent p1, int p2, Action p3 = null)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p2);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", configDataRiftChapterInfo);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	public static RiftUITask StartTaskWithBookId(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftUITask).Name);
		uIIntentReturnable.SetParam("bookId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is RiftUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable)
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
		m_challengeActivity = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_RiftChallenge);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, UIProcessEnd);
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

	private void OnToggleChange(int p1)
	{
		m_tickCounter = -0.1f;
	}

	private void OnChallengeActivityButtonClick(UIControllerBase p1)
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

	private void OnQuitCb(UIControllerBase p1)
	{
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
		m_clickRiftChapterInfo = null;
		Stop();
		ReturnPrevUITask();
	}

	private void OnExplainBtnCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Rift);
	}

	private void RiftLevelUIController_OnSelectRiftChapter(ConfigDataRiftChapterInfo p1)
	{
		m_clickRiftChapterInfo = p1;
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024RXD(p1.ID, out p2))
		{
			UnLockHintUITask.StartByRiftChapter(p1.ID);
			return;
		}
		ConfigDataRiftChapterInfo riftChapterInfo = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Normal, p1);
		ConfigDataRiftChapterInfo riftChapterInfo2 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Difficult, p1);
		ConfigDataRiftChapterInfo riftChapterInfo3 = RiftUtils.GetRiftChapterInfo(RiftChapterDifficult.RiftChapterDifficult_Hard, p1);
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

	private void RiftUIController_OnChgSectionInfo(ConfigDataRiftChapterInfo p1)
	{
		m_clickRiftChapterInfo = p1;
	}

	private void UIProcessEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			NewEventHintUIUtil.ShowRiftNewEvent(m_clickRiftChapterInfo);
		}
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnTianDiCollectButtonClick(UIControllerBase p1)
	{
		TianDiJiUITask.StartUITask(m_currIntent);
	}
}
