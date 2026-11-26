using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueEntry")]
public class PageRogueEntry : Page, ICheckable
{
	private const string txtCurrency = "txtCurrency";

	private const string txtCurrencyMax = "txtCurrencyMax";

	private const string txtLeftTime = "txtLeftTime";

	private const string lockEnterCycle = "lockEnterCycle";

	private const string unlockEnterCycle = "unlockEnterCycle";

	private const string OnClick_EnterNormal = "btnEnterNormal";

	private const string OnClick_EnterCycle = "btnEnterCycle";

	private const string OnClick_Cultivate = "btnCultivate";

	private const string OnClick_Shop = "btnShop";

	private const string OnClick_Story = "btnStory";

	private const string OnClick_Artifact = "btnArtifact";

	private const string OnClick_POINTS = "btnPoints";

	private const string ANIMATIONENTRY = "anim_entry";

	private const string REDDOT_ILLUSTRATED = "reddotNormal_illustrated";

	private const string REDDOT_STORY = "reddotNormal_story";

	private const string TXT_COMMONDIFF = "txt_commonDiff";

	private const string GO_COMMONFINISH = "go_commonFinish";

	private const string GO_ROTATEFINISH = "go_rotateFinish";

	private const string TXT_CIRCLELEFTTIME = "txt_circleLeftTime";

	private TimerComponent timerComponent;

	private Animation m_animEntry;

	private const int Normal_Level_ID = 101;

	private const int Cycle_Level_ID = 1001201;

	private string str_Notice_System_Notdo;

	private bool isTimeLineInit;

	private bool isAnimInit;

	private bool preIsTop;

	private RogueEntryTimeline m_timeline;

	private LTextMeshProUGUI textMesh;

	private RectTransform m_reddotNormal_illustrated;

	private RectTransform m_reddotNormal_story;

	private LTextMeshProUGUIBinderWrap<string> m_txtCommonDiff;

	private GameObjectBinderWrapBool m_goCommonFinish;

	private GameObjectBinderWrapBool m_goRotateFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtCircleLeftTime;

	private List<int> m_DungeonConditionIds = new List<int>();

	private RogueGlobalData m_RogueGlobalData => AzurWorld.rogueMgr.rogueGlobalData;

	private RogueChallengeData m_roguechallengeData => m_RogueGlobalData.rogueChallengeData;

	private bool cycleUnlock => m_roguechallengeData.IsOnRotate;

	public override void Created()
	{
		timerComponent = AddComponent<TimerComponent>();
		m_animEntry = bind.GetComponent<Animation>("anim_entry");
		m_reddotNormal_illustrated = bind.GetComponent<RectTransform>("reddotNormal_illustrated");
		m_reddotNormal_story = bind.GetComponent<RectTransform>("reddotNormal_story");
		str_Notice_System_Notdo = TDWordsTable.GetValue("notice_system_notdo");
		m_txtCommonDiff = new LTextMeshProUGUIBinderWrap<string>("txt_commonDiff", bind);
		m_goCommonFinish = new GameObjectBinderWrapBool("go_commonFinish", bind);
		m_goRotateFinish = new GameObjectBinderWrapBool("go_rotateFinish", bind);
		m_txtCircleLeftTime = new LTextMeshProUGUIBinderWrap<string>("txt_circleLeftTime", bind);
		m_timeline = AddModule<RogueEntryTimeline>(this);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1401))
		{
			return !AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Rogue, isRefuseReq: true);
		}
		return false;
	}

	private void BindEvents()
	{
		m_roguechallengeData.currentRotateId.Bind(OnRotateIdChanged, this);
	}

	private void UnBindEvents()
	{
		m_roguechallengeData.currentRotateId.Unbind(OnRotateIdChanged, this);
	}

	private void BindRed()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer("RogueEntry_RogueIllustrated", new RedDotRenderConfig(m_reddotNormal_illustrated.gameObject));
		AzurWorld.RedDotMgr.BindRedDotRenderer("RogueEntry_RogueStoryIllustrated", new RedDotRenderConfig(m_reddotNormal_story.gameObject));
	}

	private void UnBindRed()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("RogueEntry_RogueIllustrated_RogueIllustratedReward");
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("RogueEntry_RogueStoryIllustrated");
	}

	public override void OnShow()
	{
		base.OnShow();
		AudioManager.Play("Play_Music_System_RogueLike_Pami");
		RefreshCommonBtnShow();
		RefreshRotateBtnShow();
		if (!isTimeLineInit)
		{
			PlayTimeline();
		}
		if (isAnimInit)
		{
			isAnimInit = false;
			if (m_animEntry != null)
			{
				AnimationState animationState = m_animEntry.get_Item(m_animEntry.clip.name);
				animationState.enabled = true;
				animationState.normalizedTime = 1f;
				m_animEntry.Sample();
				m_animEntry.Stop();
				animationState.enabled = false;
			}
		}
	}

	private void OnRotateIdChanged(int old_id, int new_id)
	{
		RefreshCommonBtnShow();
		RefreshRotateBtnShow();
		CloseRelationUI();
	}

	private void CloseRelationUI()
	{
		if (UIManager.GetPage("pageRogueChallenge") != null)
		{
			UIManager.Close("pageRogueChallenge");
		}
		if (UIManager.GetPage("pageRogueBuffDetail") != null)
		{
			UIManager.Close("pageRogueBuffDetail");
		}
	}

	private void RefreshCommonBtnShow()
	{
		int maxCanChallengeTurn = m_roguechallengeData.GetMaxCanChallengeTurn(ERogueModeType.Common);
		string value = TDWordsTable.GetData("ui_pagePetDuelEntrance_03").words.value;
		m_txtCommonDiff.Value = value + DataConst.Number2Roma.get_Item(maxCanChallengeTurn);
		bool passedAllTurn = m_roguechallengeData.GetPassedAllTurn(ERogueModeType.Common);
		m_goCommonFinish.Value = passedAllTurn;
	}

	private void RefreshRotateBtnShow()
	{
		bind.SetBool("lockEnterCycle", !cycleUnlock);
		bind.SetBool("unlockEnterCycle", cycleUnlock);
		timerComponent.AddTimer("refreshLeftTime", RefreshLeftTime, 1f);
		bool passedAllTurn = m_roguechallengeData.GetPassedAllTurn(ERogueModeType.Common);
		m_goRotateFinish.Value = passedAllTurn;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		bind.SetAction("btnEnterNormal", OnClickEnterNormal);
		bind.SetAction("btnEnterCycle", OnClickEnterCycle);
		bind.SetAction("btnCultivate", OnClickCultivate);
		bind.SetAction("btnShop", OnClickShop);
		bind.SetAction("btnStory", OnClickStory);
		bind.SetAction("btnArtifact", OnClickArtifact);
		bind.SetAction("btnPoints", OnClickPoints);
		RefreshPage();
		PlayTimeline();
		BindRed();
		BindEvents();
	}

	public override void OnHide()
	{
		base.OnHide();
		AudioManager.Play("Stop_Music_System_RogueLike_Pami");
		isAnimInit = true;
		DisposeTimeline();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (preIsTop && !isOnTop && isTimeLineInit)
		{
			DisposeTimeline();
			needCutback = true;
		}
		preIsTop = isOnTop;
	}

	public override void OnClose()
	{
		base.OnClose();
		DisposeTimeline();
		UnBindRed();
		UnBindEvents();
		timerComponent.ClearTimer();
		OnCloseCallback();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
		int num = 0;
		int byTypeScore = AzurWorld.rogueMgr.rogueGlobalData.rogueRewardData.GetByTypeScore(1);
		foreach (KeyValuePair<int, TDRogueHandbookReward> item in TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance())
		{
			TDRogueHandbookReward value = item.Value;
			if (value.type == 3 && value.numrequire > num)
			{
				num = value.numrequire;
			}
		}
		bind.SetString("txtCurrency", ((byTypeScore > num) ? num : byTypeScore).ToString());
		bind.SetString("txtCurrencyMax", $"/{num}");
		RefreshLeftTime(0f);
	}

	private void RefreshLeftTime(float deltaTime)
	{
		string rotateEndTimeStr = m_roguechallengeData.rotateEndTimeStr;
		bind.SetString("txtLeftTime", rotateEndTimeStr);
		m_txtCircleLeftTime.Value = rotateEndTimeStr;
	}

	private void OnClickCultivate()
	{
		UIManager.Open<PageRogueSkillLearn>();
	}

	private void OnClickShop()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(str_Notice_System_Notdo);
	}

	private void OnClickStory()
	{
		UIManager.Open<PageRogueStoryIllustrated>();
	}

	private void OnClickArtifact()
	{
		UIManager.Open<PageRogueDragonIllustrated>();
	}

	private void OnClickPoints()
	{
		UIManager.Open<PageRoguePointsReward>();
	}

	private void OnClickEnterNormal()
	{
		OpenLevelSelectByType(ERogueModeType.Common);
	}

	private void OnClickEnterCycle()
	{
		if (!cycleUnlock)
		{
			string value = TDWordsTable.GetValue("tips_rogue_cycle_lock");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
		else
		{
			OpenLevelSelectByType(ERogueModeType.Rotate);
		}
	}

	private void OpenLevelSelectByType(ERogueModeType type)
	{
		UIManager.Open<PageRogueChallenge>(new PageRogueChallengeOptions
		{
			type = type
		});
	}

	private void PlayTimeline()
	{
		if (!isTimeLineInit)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Entry_01");
			m_timeline.Init(null);
			isTimeLineInit = true;
		}
	}

	private void DisposeTimeline()
	{
		if (isTimeLineInit)
		{
			m_timeline?.Destroy();
			isTimeLineInit = false;
			UISceneManager.SetSceneVisible();
		}
	}
}
