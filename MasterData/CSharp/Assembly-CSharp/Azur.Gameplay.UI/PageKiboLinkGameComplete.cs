using System.Collections.Generic;
using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Core.Play;
using Lens.Framework;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboLinkGameComplete")]
public class PageKiboLinkGameComplete : Page, IEscSystem, IUISystem
{
	private const string QUIT_BTN_ON_CLICK = "quitBtnOnClick";

	private const string Anima_Open = "m_anima1";

	private const string Anima_Kibo = "m_anima2";

	private const string STAR1_FINISH = "star1_finish";

	private const string STAR1_UNFINISH = "star1_unfinish";

	private const string STAR2_FINISH = "star2_finish";

	private const string STAR2_UNFINISH = "star2_unfinish";

	private const string STAR3_FINISH = "star3_finish";

	private const string STAR3_UNFINISH = "star3_unfinish";

	private const string BOX1 = "box1";

	private const string BOX2 = "box2";

	private const string BOX3 = "box3";

	private const string ANIM_BOX1 = "Animabox1";

	private const string ANIM_BOX2 = "Animabox2";

	private const string ANIM_BOX3 = "Animabox3";

	private const string FirstClipName = "anim_pagediedieleFinishi_in";

	private const string SecondClipName = "anim_pagediedieleFinishi_loop";

	private const string FirstClipKiboName = "anim_pagediedieleFinishi_kibo_in";

	private const string SecondClipKiboName = "anim_pagediedieleFinishi_kibo_loop";

	private Animation _animation;

	private Animation _animation2;

	private AnimationSequenceController anima1;

	private AnimationSequenceController anima2;

	private LButtonBinderWrap<UnityAction> m_quitBtnOnClick;

	private GameObjectBinderWrapBool m_star1Finish;

	private GameObjectBinderWrapBool m_star1Unfinish;

	private GameObjectBinderWrapBool m_star2Finish;

	private GameObjectBinderWrapBool m_star2Unfinish;

	private GameObjectBinderWrapBool m_star3Finish;

	private GameObjectBinderWrapBool m_star3Unfinish;

	private GameObjectBinderWrapBool m_box1;

	private GameObjectBinderWrapBool m_box2;

	private GameObjectBinderWrapBool m_box3;

	private Animation m_boxAnim1;

	private Animation m_boxAnim2;

	private Animation m_boxAnim3;

	private UnityAction m_completeAction;

	private int m_starCount;

	private int m_prevStarCount;

	private List<int> m_starAudioDelayIdList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_quitBtnOnClick = new LButtonBinderWrap<UnityAction>("quitBtnOnClick", bind);
		_animation = bind.GetComponent<Animation>("m_anima1");
		_animation2 = bind.GetComponent<Animation>("m_anima2");
		m_star1Finish = new GameObjectBinderWrapBool("star1_finish", bind);
		m_star1Unfinish = new GameObjectBinderWrapBool("star1_unfinish", bind);
		m_star2Finish = new GameObjectBinderWrapBool("star2_finish", bind);
		m_star2Unfinish = new GameObjectBinderWrapBool("star2_unfinish", bind);
		m_star3Finish = new GameObjectBinderWrapBool("star3_finish", bind);
		m_star3Unfinish = new GameObjectBinderWrapBool("star3_unfinish", bind);
		m_box1 = new GameObjectBinderWrapBool("box1", bind);
		m_box2 = new GameObjectBinderWrapBool("box2", bind);
		m_box3 = new GameObjectBinderWrapBool("box3", bind);
		m_boxAnim1 = bind.GetComponent<Animation>("Animabox1");
		m_boxAnim2 = bind.GetComponent<Animation>("Animabox2");
		m_boxAnim3 = bind.GetComponent<Animation>("Animabox3");
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		m_quitBtnOnClick.Remove = OnQuitButtonClicked;
		m_quitBtnOnClick.Add = OnQuitButtonClicked;
		base.OnOpen();
		PlayAnimation();
		GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Complete");
		SetStarShow();
	}

	public override void OnHide()
	{
		base.OnHide();
		anima1.Cleanup();
		anima2.Cleanup();
		StopStarAudioDelay();
	}

	public override void SetOptions(UIOptions newOptions)
	{
		if (newOptions is PlayableCommonSettleUIOptions playableCommonSettleUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			m_completeAction = playableCommonSettleUIOptions.SuccessAction;
			m_starCount = playableCommonSettleUIOptions.StarCount;
			m_prevStarCount = playableCommonSettleUIOptions.PrevStarCount;
		}
	}

	public void OnEsc()
	{
		OnQuitButtonClicked();
	}

	private void OnQuitButtonClicked()
	{
		m_completeAction?.Invoke();
		UIManager.Close(name);
	}

	private bool IsStarDone(int starIndex, int starCount)
	{
		return starIndex < starCount;
	}

	private void SetStarShow()
	{
		for (int i = 0; i < 3; i++)
		{
			bool flag = IsStarDone(i, m_starCount);
			bool flag2 = IsStarDone(i, m_prevStarCount);
			bool show = flag | flag2;
			bool playAnim = flag && !flag2;
			SetStarState(i, flag);
			SetBoxState(i, show, playAnim);
		}
		DelayPlayGetStarAudio(m_starCount);
	}

	private void SetStarState(int index, bool isFinish)
	{
		switch (index)
		{
		case 0:
			m_star1Finish.Value = isFinish;
			m_star1Unfinish.Value = !isFinish;
			break;
		case 1:
			m_star2Finish.Value = isFinish;
			m_star2Unfinish.Value = !isFinish;
			break;
		case 2:
			m_star3Finish.Value = isFinish;
			m_star3Unfinish.Value = !isFinish;
			break;
		}
	}

	private void SetBoxState(int index, bool show, bool playAnim)
	{
		GameObjectBinderWrapBool gameObjectBinderWrapBool;
		Animation animation;
		switch (index)
		{
		default:
			return;
		case 0:
			gameObjectBinderWrapBool = m_box1;
			animation = m_boxAnim1;
			break;
		case 1:
			gameObjectBinderWrapBool = m_box2;
			animation = m_boxAnim2;
			break;
		case 2:
			gameObjectBinderWrapBool = m_box3;
			animation = m_boxAnim3;
			break;
		}
		gameObjectBinderWrapBool.Value = show;
		if (playAnim && (bool)animation)
		{
			animation.Play();
		}
	}

	private void DelayPlayGetStarAudio(int starCount)
	{
		if (starCount <= 0)
		{
			return;
		}
		StopStarAudioDelay();
		m_starAudioDelayIdList = new List<int>();
		float num = 0.8f;
		for (int i = 0; i < starCount; i++)
		{
			num += 0.3f;
			int item = TimerMgr.instance.Once((float _) =>
			{
				GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Star");
			}, num);
			m_starAudioDelayIdList.Add(item);
		}
	}

	private void StopStarAudioDelay()
	{
		if (m_starAudioDelayIdList == null)
		{
			return;
		}
		foreach (int starAudioDelayId in m_starAudioDelayIdList)
		{
			if (starAudioDelayId != -1)
			{
				TimerMgr.instance.Stop(starAudioDelayId);
			}
		}
		m_starAudioDelayIdList = null;
	}

	private void PlayAnimation()
	{
		anima1 = new AnimationSequenceController(_animation, "anim_pagediedieleFinishi_in", "anim_pagediedieleFinishi_loop");
		anima2 = new AnimationSequenceController(_animation2, "anim_pagediedieleFinishi_kibo_in", "anim_pagediedieleFinishi_kibo_loop");
		anima1.PlaySequence();
		anima2.PlaySequence();
	}
}
