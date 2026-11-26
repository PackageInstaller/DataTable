using Azur.Gameplay.CommonCounter;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableScoreboard : UIModule
{
	protected const string SCOREBOARD_ACTIVE = "scoreboard_active";

	protected GameObjectBinderWrapBool m_scoreboardActive;

	protected const string NUMBER_L = "number_l";

	protected const string NUMBER_R = "number_r";

	protected const string PRE_MINIGAME_SCOREBOARD = "pre_minigame_Scoreboard";

	protected ComboTextController m_numberL;

	protected ComboTextController m_numberR;

	protected Animation m_preMinigameScoreboard;

	private const string ANIM_SCOREBOARD_IN = "anim_minigame_scoreboard_in";

	private const string ANIM_SCOREBOARD_OUT = "anim_minigame_scoreboard_out";

	private const string ANIM_LEFT_CHANGE = "anim_minigame_scorechange_left_change";

	private const string ANIM_RIGHT_CHANGE = "anim_minigame_scorechange_right_change";

	private bool m_Visible;

	private int m_LeftValue;

	private int m_RightValue;

	private PlayableScoreboardUIOptions scoreboardUIOptions => options as PlayableScoreboardUIOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_numberL = bind.GetComponent<ComboTextController>("number_l");
		m_numberR = bind.GetComponent<ComboTextController>("number_r");
		m_preMinigameScoreboard = bind.GetComponent<Animation>("pre_minigame_Scoreboard");
		m_scoreboardActive = new GameObjectBinderWrapBool("scoreboard_active", bind);
	}

	public override void Created()
	{
		m_numberL.Init();
		m_numberR.Init();
	}

	public override void Destroy()
	{
		m_Visible = false;
		base.Destroy();
	}

	public override void OnShow()
	{
		RefreshVisible();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (!(newOptions is PlayableScoreboardUIOptions playableScoreboardUIOptions))
		{
			return;
		}
		if (options != null)
		{
			ClassManager.Free(options);
			options = null;
		}
		base.SetOptions(newOptions);
		if (playableScoreboardUIOptions.updateLeftOnly)
		{
			m_numberL.SetNumber(playableScoreboardUIOptions.leftValue);
			PlayScoreboardAnim("anim_minigame_scorechange_left_change");
			return;
		}
		if (playableScoreboardUIOptions.updateRightOnly)
		{
			m_numberR.SetNumber(playableScoreboardUIOptions.rightValue);
			PlayScoreboardAnim("anim_minigame_scorechange_right_change");
			return;
		}
		if (!playableScoreboardUIOptions.visible)
		{
			m_Visible = false;
			RefreshVisible();
			return;
		}
		m_Visible = true;
		if (playableScoreboardUIOptions.initData)
		{
			m_scoreboardActive.Value = false;
			m_LeftValue = playableScoreboardUIOptions.leftValue;
			m_RightValue = playableScoreboardUIOptions.rightValue;
			m_numberL.Init(m_LeftValue);
			m_numberR.Init(m_RightValue);
			EUIStatus eUIStatus = status;
			if (eUIStatus == EUIStatus.Showed || eUIStatus == EUIStatus.Opened)
			{
				RefreshUIDisplay();
			}
		}
		RefreshVisible();
	}

	private void RefreshVisible()
	{
		bool flag = scoreboardUIOptions != null && m_Visible;
		if (m_scoreboardActive.Value != flag)
		{
			m_scoreboardActive.Value = flag;
			PlayScoreboardAnim(flag ? "anim_minigame_scoreboard_in" : "anim_minigame_scoreboard_out");
		}
	}

	private void RefreshUIDisplay()
	{
		m_numberL.SetNumber(m_LeftValue);
		m_numberR.SetNumber(m_RightValue);
	}

	private void PlayScoreboardAnim(string animName)
	{
		if (m_preMinigameScoreboard != null)
		{
			m_preMinigameScoreboard.Stop();
			m_preMinigameScoreboard.Play(animName);
		}
	}
}
