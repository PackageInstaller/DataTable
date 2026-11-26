using Azur.Gameplay.CommonSettle;
using Cysharp.Threading.Tasks;
using Lens.Framework.Utility;
using UnityEngine;

namespace Azur.Gameplay.UI.CommonSettle.CountCloud;

public class ModulePlayableCountCloudSettleDetail : ModulePlayableCommonSettleDetail
{
	protected const string BOX1 = "box1";

	protected const string BOX2 = "box2";

	protected const string BOX3 = "box3";

	protected GameObjectBinderWrapBool m_box1;

	protected GameObjectBinderWrapBool m_box2;

	protected GameObjectBinderWrapBool m_box3;

	protected const string ANIMABOX1 = "Animabox1";

	protected const string ANIMABOX2 = "Animabox2";

	protected const string ANIMABOX3 = "Animabox3";

	protected const string CELL_CUR_SCORE_SINGLE = "cell_cur_score_single";

	protected const string CELL_MAX_SCORE_SINGLE = "cell_max_score_single";

	protected const string CELL_MAX_SCORE = "cell_max_score";

	protected const string CELL_CUR_SCORE = "cell_cur_score";

	protected Animation m_animabox1;

	protected Animation m_animabox2;

	protected Animation m_animabox3;

	protected ComboSingleTextController m_cellCurScoreSingle;

	protected ComboSingleTextController m_cellMaxScoreSingle;

	protected ComboSingleTextController m_cellMaxScore;

	protected ComboSingleTextController m_cellCurScore;

	private const string boxCompleteAnim1 = "anim_pagediedieleScoreBoard_copper2_1";

	private const string boxCompleteAnim2 = "anim_pagediedieleScoreBoard_copper2_2";

	private const string boxCompleteAnim3 = "anim_pagediedieleScoreBoard_copper2_3";

	private const string boxFailureAnim = "anim_pagediedieleScoreBoard_failure";

	private const string boxFailureAnim1 = "anim_pagediedieleScoreBoard_failure1";

	private const string boxFailureAnim2 = "anim_pagediedieleScoreBoard_failure2";

	public override void BindComponent()
	{
		base.BindComponent();
		m_animabox1 = bind.GetComponent<Animation>("Animabox1");
		m_animabox2 = bind.GetComponent<Animation>("Animabox2");
		m_animabox3 = bind.GetComponent<Animation>("Animabox3");
		m_cellCurScoreSingle = bind.GetComponent<ComboSingleTextController>("cell_cur_score_single");
		m_cellMaxScoreSingle = bind.GetComponent<ComboSingleTextController>("cell_max_score_single");
		m_cellMaxScore = bind.GetComponent<ComboSingleTextController>("cell_max_score");
		m_cellCurScore = bind.GetComponent<ComboSingleTextController>("cell_cur_score");
		m_box1 = new GameObjectBinderWrapBool("box1", bind);
		m_box2 = new GameObjectBinderWrapBool("box2", bind);
		m_box3 = new GameObjectBinderWrapBool("box3", bind);
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableCommonSettleDetailUIOptions)
		{
			base.SetOptions(newOptions);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (options is PlayableCommonSettleDetailUIOptions playableCommonSettleDetailUIOptions)
		{
			Refresh(playableCommonSettleDetailUIOptions.Data);
		}
	}

	private void Refresh(PlayableCommonSettleDetailData data)
	{
		if (data.ShowScore)
		{
			RefreshScore(data.CurScore, data.MaxScore);
			RangeEnumerator enumerator = (..3).GetEnumerator();
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				bool complete = current < data.StarCount;
				SetBoxState(current, complete).Forget();
			}
		}
	}

	public override void Created()
	{
	}

	private void RefreshScore(int current, int max)
	{
		SetCurrentScore(current);
		SetMaxScore(max);
	}

	private void SetCurrentScore(int value)
	{
		if (value >= 10)
		{
			m_cellCurScore.SetNumber(value / 10);
			m_cellCurScoreSingle.SetNumber(value % 10);
		}
		else
		{
			m_cellCurScore.SetNumber(0);
			m_cellCurScoreSingle.SetNumber(value);
		}
	}

	private void SetMaxScore(int value)
	{
		if (value >= 10)
		{
			m_cellMaxScoreSingle.SetNumber(value % 10);
			m_cellMaxScore.SetNumber(value / 10);
		}
		else
		{
			m_cellMaxScoreSingle.SetNumber(0);
			m_cellMaxScore.SetNumber(value);
		}
	}

	private async UniTask SetBoxState(int index, bool complete)
	{
		switch (index)
		{
		case 0:
			m_box1.Value = complete;
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			m_animabox1.Play(complete ? "anim_pagediedieleScoreBoard_copper2_1" : "anim_pagediedieleScoreBoard_failure");
			break;
		case 1:
			m_box2.Value = complete;
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			m_animabox2.Play(complete ? "anim_pagediedieleScoreBoard_copper2_2" : "anim_pagediedieleScoreBoard_failure1");
			break;
		case 2:
			m_box3.Value = complete;
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			m_animabox3.Play(complete ? "anim_pagediedieleScoreBoard_copper2_3" : "anim_pagediedieleScoreBoard_failure2");
			break;
		}
	}
}
