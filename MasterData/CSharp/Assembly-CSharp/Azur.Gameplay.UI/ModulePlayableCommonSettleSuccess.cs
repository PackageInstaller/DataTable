using System.Collections.Generic;
using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Core.Play;
using Lens.Framework.Utility;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModulePlayableCommonSettleSuccess : UIModule
{
	protected const string STAR_ROOT = "star_root";

	protected const string STAR1_FINISH = "star1_finish";

	protected const string STAR2_FINISH = "star2_finish";

	protected const string STAR3_FINISH = "star3_finish";

	protected GameObjectBinderWrapBool m_starRoot;

	protected GameObjectBinderWrapBool m_star1Finish;

	protected GameObjectBinderWrapBool m_star2Finish;

	protected GameObjectBinderWrapBool m_star3Finish;

	protected const string M_ANIMA2 = "m_anima2";

	protected const string M_ANIMA1 = "m_anima1";

	protected RectTransform m_transDefault;

	protected RectTransform m_transRealistic;

	protected Animation m_mAnima2;

	protected Animation m_mAnima1;

	private const string DefaultStarAudioName = "Play_SFX_World_GPO_Puzzle_TTDDL_Star";

	private const string DefaultSuccessAudioName = "Play_SFX_World_GPO_Puzzle_TTDDL_Complete";

	private const string FirstClipName = "anim_pagediedieleFinishi_in";

	private const string SecondClipName = "anim_pagediedieleFinishi_loop";

	private const string FirstClipKiboName = "anim_pagediedieleFinishi_kibo_in";

	private const string SecondClipKiboName = "anim_pagediedieleFinishi_kibo_loop";

	private const float CompleteAudioDelayTime = 0.2f;

	private List<int> m_audioDelayIds;

	private int m_completeAudioDelayId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transDefault = bind.GetComponent<RectTransform>("trans_default");
		m_transRealistic = bind.GetComponent<RectTransform>("trans_realistic");
		m_mAnima2 = bind.GetComponent<Animation>("m_anima2");
		m_mAnima1 = bind.GetComponent<Animation>("m_anima1");
		m_starRoot = new GameObjectBinderWrapBool("star_root", bind);
		m_star1Finish = new GameObjectBinderWrapBool("star1_finish", bind);
		m_star2Finish = new GameObjectBinderWrapBool("star2_finish", bind);
		m_star3Finish = new GameObjectBinderWrapBool("star3_finish", bind);
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableCommonSettleSuccessUIOptions playableCommonSettleSuccessUIOptions)
		{
			base.SetOptions(newOptions);
			if (status == EUIStatus.Showed)
			{
				Show(playableCommonSettleSuccessUIOptions.Data, playableCommonSettleSuccessUIOptions.Style);
			}
		}
	}

	private void Show(PlayableCommonSettleSuccessData data, EPlayableSettleStyle style)
	{
		bool flag = style == EPlayableSettleStyle.Realistic;
		m_transDefault.gameObject.SetActive(!flag);
		m_transRealistic.gameObject.SetActive(value: false);
		m_transRealistic.gameObject.SetActive(flag);
		m_starRoot.Value = !flag && data.ShowStar;
		if (!flag && data.ShowStar)
		{
			RangeEnumerator enumerator = (..3).GetEnumerator();
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				bool isFinish = current < data.StarCount;
				SetStarState(current, isFinish);
			}
		}
		if (!flag)
		{
			PlayAnimation(m_mAnima1, "anim_pagediedieleFinishi_in", "anim_pagediedieleFinishi_loop");
			PlayAnimation(m_mAnima2, "anim_pagediedieleFinishi_kibo_in", "anim_pagediedieleFinishi_kibo_loop");
		}
		if (data.PlaySettleAudio)
		{
			PlayAudio(data, !flag);
		}
		else
		{
			StopAudio();
		}
	}

	public override void Created()
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		if (options is PlayableCommonSettleSuccessUIOptions playableCommonSettleSuccessUIOptions)
		{
			Show(playableCommonSettleSuccessUIOptions.Data, playableCommonSettleSuccessUIOptions.Style);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		Hide();
	}

	public override void Destroy()
	{
		Hide();
		base.Destroy();
	}

	private void Hide()
	{
		m_transRealistic.gameObject.SetActive(value: false);
		m_starRoot.Value = false;
		m_mAnima1?.Stop();
		m_mAnima2?.Stop();
		StopAudio();
	}

	private void SetStarState(int index, bool isFinish)
	{
		switch (index)
		{
		case 0:
			m_star1Finish.Value = isFinish;
			break;
		case 1:
			m_star2Finish.Value = isFinish;
			break;
		case 2:
			m_star3Finish.Value = isFinish;
			break;
		}
	}

	private static void PlayAnimation(Animation animation, string first, string loop)
	{
		if (!(animation == null))
		{
			animation.Stop();
			animation.Play(first);
			animation.PlayQueued(loop, QueueMode.CompleteOthers, PlayMode.StopSameLayer);
		}
	}

	private void PlayAudio(PlayableCommonSettleSuccessData data, bool playStarAudio)
	{
		StopAudio();
		string startAudio = (string.IsNullOrEmpty(data.CompleteAudioName) ? "Play_SFX_World_GPO_Puzzle_TTDDL_Complete" : data.CompleteAudioName);
		if (!string.IsNullOrEmpty(startAudio))
		{
			m_completeAudioDelayId = TimerMgr.instance.Once((float _) =>
			{
				GameAudioManager.PlaySound(startAudio);
			}, 0.2f);
		}
		int num = (playStarAudio ? Mathf.Min(data.StarCount, 3) : 0);
		if (num <= 0)
		{
			return;
		}
		string[] array = new string[3] { data.Star1AudioName, data.Star2AudioName, data.Star3AudioName };
		m_audioDelayIds = new List<int>(num);
		float num2 = 0.8f;
		RangeEnumerator enumerator = (0..num).GetEnumerator();
		while (enumerator.MoveNext())
		{
			int current = enumerator.Current;
			bool flag = current == num - 1;
			num2 += (flag ? 0.5f : 0.3f);
			string audioName = (string.IsNullOrEmpty(array[current]) ? "Play_SFX_World_GPO_Puzzle_TTDDL_Star" : array[current]);
			m_audioDelayIds.Add(TimerMgr.instance.Once((float _) =>
			{
				GameAudioManager.PlaySound(audioName);
			}, num2));
		}
	}

	private void StopAudio()
	{
		if (m_completeAudioDelayId != -1)
		{
			TimerMgr.instance.Stop(m_completeAudioDelayId);
			m_completeAudioDelayId = -1;
		}
		if (m_audioDelayIds == null)
		{
			return;
		}
		foreach (int audioDelayId in m_audioDelayIds)
		{
			if (audioDelayId != -1)
			{
				TimerMgr.instance.Stop(audioDelayId);
			}
		}
		m_audioDelayIds = null;
	}
}
