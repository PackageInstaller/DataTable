using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageDieDieLeFinish")]
public class PageDieDieLeFinish : Page, IEscSystem, IUISystem
{
	private const string ACTIVE_START1_NODE_FINISH = "star1_finish";

	private const string ACTIVE_START1_NODE_UNFINISH = "star1_unfinish";

	private const string ACTIVE_START2_NODE_FINISH = "star2_finish";

	private const string ACTIVE_START2_NODE_UNFINISH = "star2_unfinish";

	private const string ACTIVE_START3_NODE_FINISH = "star3_finish";

	private const string ACTIVE_START3_NODE_UNFINISH = "star3_unfinish";

	private const string ACTIVE_BOX1_NODE = "box1";

	private const string ACTIVE_BOX2_NODE = "box2";

	private const string ACTIVE_BOX3_NODE = "box3";

	private const string Anima_BOX1_NODE = "Animabox1";

	private const string Anima_BOX2_NODE = "Animabox2";

	private const string Anima_BOX3_NODE = "Animabox3";

	private const string MODULE_DIEDIELE_SCORE = "moduleDieDieLeScore";

	private const string CLOSE_BTN = "closeBtn";

	private const string RESTART_BTN = "restartBtn";

	private const string TXT_CURRENT_SCORE = "txt_currentScore";

	private const string TXT_HIGHEST_SCORE = "txt_highestScore";

	private const string TXT_COMPLETION_COUNT = "txt_completionCount";

	private const string Anima_OPEN = "m_anima1";

	private const string Anima_Kibo = "m_anima2";

	private const string ANIM_REWARD_FAILURE_COPPER = "anim_pagediedieleScoreBoard_failure";

	private const string ANIM_REWARD_FAILURE_SILVER = "anim_pagediedieleScoreBoard_failure1";

	private const string ANIM_REWARD_FAILURE_GOLD = "anim_pagediedieleScoreBoard_failure2";

	private const string ANIM_REWARD_SUCCESS_COPPER = "anim_pagediedieleScoreBoard_copper2_1";

	private const string ANIM_REWARD_SUCCESS_SILVER = "anim_pagediedieleScoreBoard_copper2_2";

	private const string ANIM_REWARD_SUCCESS_GOLD = "anim_pagediedieleScoreBoard_copper2_3";

	private GameObjectBinderWrapBool m_activeStarNode1;

	private GameObjectBinderWrapBool m_activeStarNode1_unfinish;

	private GameObjectBinderWrapBool m_activeStarNode2;

	private GameObjectBinderWrapBool m_activeStarNode2_unfinish;

	private GameObjectBinderWrapBool m_activeStarNode3;

	private GameObjectBinderWrapBool m_activeStarNode3_unfinish;

	private GameObjectBinderWrapBool m_activeBoxNode1;

	private GameObjectBinderWrapBool m_activeBoxNode2;

	private GameObjectBinderWrapBool m_activeBoxNode3;

	private GameObjectBinderWrapBool m_moduleDieDieLeScoreRoot;

	private Animation box1Animation;

	private Animation box2Animation;

	private Animation box3Animation;

	private LButtonBinderWrap<UnityAction> m_closeBtn;

	private LButtonBinderWrap<UnityAction> m_restartBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrentScore;

	private LTextMeshProUGUIBinderWrap<string> m_txtHighestScore;

	private LTextMeshProUGUIBinderWrap<string> m_txtCompletionCount;

	private bool onExitState;

	private int totalScore;

	private Action closeCallback;

	private Action restartCallback;

	private bool m_IsActionTriggered;

	private uint scoreResultData;

	private bool m_IsUnlimitedMode;

	private int m_CurrentScore;

	private int m_HighestScore;

	private int m_SuccessfulCount;

	private int m_TargetCount;

	private bool m_ShowRewardBox = true;

	private DieDieLeAnimationSequenceController anima1;

	private DieDieLeAnimationSequenceController anima2;

	private Animation _animation;

	private Animation _animation2;

	private const string FirstClipName = "anim_pagediedieleFinishi_in2";

	private const string SecondClipName = "anim_pagediedieleFinishi_loop";

	private const string FirstClipKiboName = "anim_pagediedieleFinishi_kibo_in";

	private const string SecondClipKiboName = "anim_pagediedieleFinishi_kibo_loop";

	private uint[] minScore;

	private List<int> starAudioDelayIdList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeStarNode1 = new GameObjectBinderWrapBool("star1_finish", bind);
		m_activeStarNode1_unfinish = new GameObjectBinderWrapBool("star1_unfinish", bind);
		m_activeStarNode2 = new GameObjectBinderWrapBool("star2_finish", bind);
		m_activeStarNode2_unfinish = new GameObjectBinderWrapBool("star2_unfinish", bind);
		m_activeStarNode3 = new GameObjectBinderWrapBool("star3_finish", bind);
		m_activeStarNode3_unfinish = new GameObjectBinderWrapBool("star3_unfinish", bind);
		m_activeBoxNode1 = new GameObjectBinderWrapBool("box1", bind);
		m_activeBoxNode2 = new GameObjectBinderWrapBool("box2", bind);
		m_activeBoxNode3 = new GameObjectBinderWrapBool("box3", bind);
		m_moduleDieDieLeScoreRoot = new GameObjectBinderWrapBool("moduleDieDieLeScore", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_restartBtn = new LButtonBinderWrap<UnityAction>("restartBtn", bind);
		m_txtCurrentScore = new LTextMeshProUGUIBinderWrap<string>("txt_currentScore", bind);
		m_txtHighestScore = new LTextMeshProUGUIBinderWrap<string>("txt_highestScore", bind);
		m_txtCompletionCount = new LTextMeshProUGUIBinderWrap<string>("txt_completionCount", bind);
		_animation = bind.GetComponent<Animation>("m_anima1");
		_animation2 = bind.GetComponent<Animation>("m_anima2");
		box1Animation = bind.GetComponent<Animation>("Animabox1");
		box2Animation = bind.GetComponent<Animation>("Animabox2");
		box3Animation = bind.GetComponent<Animation>("Animabox3");
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (!(options is PageDieDieLeData pageDieDieLeData))
		{
			MJLog.LogError("[PageDieDieLeFinish] 传入参数为空或类型错误", ELogModule.Playable);
			return;
		}
		closeCallback = pageDieDieLeData.OnClose;
		restartCallback = pageDieDieLeData.OnRestart;
		m_IsUnlimitedMode = pageDieDieLeData.IsUnlimitedMode;
		m_CurrentScore = pageDieDieLeData.CurrentScore;
		m_HighestScore = pageDieDieLeData.HighestScore;
		m_SuccessfulCount = pageDieDieLeData.SuccessfulCount;
		m_TargetCount = pageDieDieLeData.TargetCount;
		m_ShowRewardBox = pageDieDieLeData.ShowRewardBox;
		totalScore = pageDieDieLeData.TotalScore;
		scoreResultData = pageDieDieLeData.ScoreResultData;
		uint[] scoreRuleList = pageDieDieLeData.ScoreRuleList;
		minScore = scoreRuleList ?? Array.Empty<uint>();
	}

	public override void Created()
	{
		m_closeBtn.Add = OnClickCloseBtn;
		m_restartBtn.Add = OnClickRestartBtn;
	}

	public override void OnOpen()
	{
		GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Complete");
		m_IsActionTriggered = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		PlayAnimation();
		SetStarShow();
		RefreshSettlementDisplay();
	}

	public void SetStarShow()
	{
		m_moduleDieDieLeScoreRoot.Value = m_ShowRewardBox;
		m_activeBoxNode1.Value = m_ShowRewardBox;
		m_activeBoxNode2.Value = m_ShowRewardBox;
		m_activeBoxNode3.Value = m_ShowRewardBox;
		bool[] allStarDoneStates = GetAllStarDoneStates(totalScore);
		bool[] allStarDoneStates2 = GetAllStarDoneStates((int)scoreResultData);
		if (allStarDoneStates[0] || allStarDoneStates2[0])
		{
			if (m_ShowRewardBox)
			{
				box1Animation?.Play("anim_pagediedieleScoreBoard_copper2_1");
			}
			m_activeStarNode1_unfinish.Value = !allStarDoneStates[0];
			m_activeStarNode1.Value = allStarDoneStates[0];
		}
		else
		{
			m_activeStarNode1.Value = false;
			m_activeStarNode1_unfinish.Value = true;
			if (m_ShowRewardBox)
			{
				box1Animation?.Play("anim_pagediedieleScoreBoard_failure");
			}
		}
		if (allStarDoneStates[1] || allStarDoneStates2[1])
		{
			if (m_ShowRewardBox)
			{
				box2Animation?.Play("anim_pagediedieleScoreBoard_copper2_2");
			}
			m_activeStarNode2.Value = allStarDoneStates[1];
			m_activeStarNode2_unfinish.Value = !allStarDoneStates[1];
		}
		else
		{
			m_activeStarNode2.Value = false;
			m_activeStarNode2_unfinish.Value = true;
			if (m_ShowRewardBox)
			{
				box2Animation?.Play("anim_pagediedieleScoreBoard_failure1");
			}
		}
		if (allStarDoneStates[2] || allStarDoneStates2[2])
		{
			if (m_ShowRewardBox)
			{
				box3Animation?.Play("anim_pagediedieleScoreBoard_copper2_3");
			}
			m_activeStarNode3.Value = allStarDoneStates[2];
			m_activeStarNode3_unfinish.Value = !allStarDoneStates[2];
		}
		else
		{
			m_activeStarNode3.Value = false;
			m_activeStarNode3_unfinish.Value = true;
			if (m_ShowRewardBox)
			{
				box3Animation?.Play("anim_pagediedieleScoreBoard_failure2");
			}
		}
		int num = 0;
		for (int i = 0; i < allStarDoneStates.Length; i++)
		{
			if (allStarDoneStates[i] || allStarDoneStates2[i])
			{
				num++;
			}
		}
		DelayPlayGetStarAudio(num);
	}

	private void OnClickRestartBtn()
	{
		if (!m_IsActionTriggered)
		{
			m_IsActionTriggered = true;
			restartCallback?.Invoke();
		}
	}

	private void RefreshSettlementDisplay()
	{
		m_txtCurrentScore.Value = m_CurrentScore.ToString();
		m_txtHighestScore.Value = m_HighestScore.ToString();
		if (m_IsUnlimitedMode)
		{
			m_txtCompletionCount.Value = m_SuccessfulCount.ToString();
		}
		else
		{
			m_txtCompletionCount.Value = $"{Math.Min(m_SuccessfulCount, m_TargetCount)}/{m_TargetCount}";
		}
	}

	private void DelayPlayGetStarAudio(int starCount)
	{
		if (starCount == 0)
		{
			return;
		}
		StopStarAudioDelay();
		starAudioDelayIdList = new List<int>();
		float num = 0.8f;
		for (int i = 0; i < starCount; i++)
		{
			num += 0.3f;
			int item = TimerMgr.instance.Once((float d) =>
			{
				GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Star");
			}, num);
			starAudioDelayIdList.Add(item);
		}
	}

	private void StopStarAudioDelay()
	{
		if (starAudioDelayIdList == null)
		{
			return;
		}
		foreach (int starAudioDelayId in starAudioDelayIdList)
		{
			if (starAudioDelayId != -1)
			{
				TimerMgr.instance.Stop(starAudioDelayId);
			}
		}
		starAudioDelayIdList = null;
	}

	private bool[] GetAllStarDoneStates(int score)
	{
		if (minScore == null || minScore.Length < 3)
		{
			MJLog.LogError("[PageDieDieLeFinish] 星级分数配置不足3项", ELogModule.Playable);
			return new bool[3];
		}
		bool flag = score >= minScore[0];
		bool flag2 = score >= minScore[1];
		bool flag3 = score >= minScore[2];
		return new bool[3] { flag, flag2, flag3 };
	}

	private void PlayAnimation()
	{
		anima1 = new DieDieLeAnimationSequenceController(_animation, "anim_pagediedieleFinishi_in2", "anim_pagediedieleFinishi_loop");
		anima2 = new DieDieLeAnimationSequenceController(_animation2, "anim_pagediedieleFinishi_kibo_in", "anim_pagediedieleFinishi_kibo_loop");
		anima2.PlaySequence();
		anima1.PlaySequence();
	}

	private void OnClickCloseBtn()
	{
		if (!m_IsActionTriggered)
		{
			m_IsActionTriggered = true;
			closeCallback?.Invoke();
			UIManager.Close(UIPageName.pageDieDieLeFinish);
		}
	}

	public override void OnHide()
	{
		anima1.Cleanup();
		anima2.Cleanup();
		StopStarAudioDelay();
	}

	public override void OnClose()
	{
		if (!m_IsActionTriggered)
		{
			m_IsActionTriggered = true;
			closeCallback?.Invoke();
		}
		closeCallback = null;
		restartCallback = null;
		base.OnClose();
	}

	private bool CheckRewardIsDone(int id, int score)
	{
		if (score >= 100)
		{
			return true;
		}
		if (score >= 80 && id <= 2)
		{
			return true;
		}
		if (score >= 60 && id <= 1)
		{
			return true;
		}
		return false;
	}

	public void OnEsc()
	{
		OnExitShortCut();
	}

	private void OnExitShortCut()
	{
		OnClickCloseBtn();
	}
}
