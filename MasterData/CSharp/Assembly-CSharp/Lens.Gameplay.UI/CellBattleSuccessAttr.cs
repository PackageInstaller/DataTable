using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattleSuccessAttr : UIModule
{
	protected const string TXT_BEFORE = "txt_before";

	protected const string TXT_CURR = "txt_curr";

	protected const string TEXT_INFO = "text_info";

	protected const string TXT_RANK = "txt_rank";

	protected const string IMG_LOGO = "img_logo";

	protected const string IMG_RANK = "img_rank";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBefore;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurr;

	protected LTextMeshProUGUIBinderWrap<string> m_textInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRank;

	protected LImageBinderWrap<string> m_imgLogo;

	protected LImageBinderWrap<string> m_imgRank;

	protected const string CELL_LEVEL_CONDITION = "cellLevelCondition";

	protected Animation m_cellLevelCondition;

	private Dictionary<int, string> m_rate_to_icon_map = new Dictionary<int, string>
	{
		{ 1, "ScenarioIcon/tex_cul101010_common_word_d.PNG" },
		{ 2, "ScenarioIcon/tex_cul101010_common_word_c.PNG" },
		{ 3, "ScenarioIcon/tex_cul101010_common_word_b.PNG" },
		{ 4, "ScenarioIcon/tex_cul101010_common_word_a.PNG" },
		{ 5, "ScenarioIcon/tex_cul101010_common_word_s.PNG" },
		{ 6, "ScenarioIcon/tex_cul101010_common_word_ss.PNG" }
	};

	private Dictionary<int, string> m_rate_to_icon_map_qiandai = new Dictionary<int, string>
	{
		{ 1, "ScenarioIcon/tex_cul104001_common_word_d.PNG" },
		{ 2, "ScenarioIcon/tex_cul104001_common_word_c.PNG" },
		{ 3, "ScenarioIcon/tex_cul104001_common_word_b.PNG" },
		{ 4, "ScenarioIcon/tex_cul104001_common_word_a.PNG" },
		{ 5, "ScenarioIcon/tex_cul104001_common_word_s.PNG" },
		{ 6, "ScenarioIcon/tex_cul104001_common_word_ss.PNG" },
		{ 7, "ScenarioIcon/tex_cul104001_common_word_sss.PNG" }
	};

	private TimerComponent m_Timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellLevelCondition = bind.GetComponent<Animation>("cellLevelCondition");
		m_txtBefore = new LTextMeshProUGUIBinderWrap<string>("txt_before", bind);
		m_txtCurr = new LTextMeshProUGUIBinderWrap<string>("txt_curr", bind);
		m_textInfo = new LTextMeshProUGUIBinderWrap<string>("text_info", bind);
		m_txtRank = new LTextMeshProUGUIBinderWrap<string>("txt_rank", bind);
		m_imgLogo = new LImageBinderWrap<string>("img_logo", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public void Init(int Rank, string name, string before, string after, string icon)
	{
		SetRank(Rank);
		SetName(name);
		SetBefore(before);
		SetCurr(after);
		SetIcon(icon);
	}

	public void Init(string before, string after, string name, string icon)
	{
		SetName(name);
		SetBefore(before);
		SetCurr(after);
		SetIcon(icon);
	}

	public void InitAttr(int index, int beforeRank, int afterRank, float duration)
	{
		SetRank(beforeRank);
		if (afterRank != beforeRank)
		{
			m_Timer.AddTimerOnce($"CellBattleSuccessAttrDelay Update {index}", (float t) =>
			{
				SetRank(afterRank);
			}, 0.733f + duration * (float)index);
		}
	}

	public void PlayOpenAnimationWithTime(int index, bool isup, float duration)
	{
		SetActive(isActive: false);
		m_Timer.AddTimerOnce("CellBattleSuccessAttrOpen", (float d) =>
		{
			PlayConditionAnim(isup);
		}, duration * (float)index);
	}

	private void PlayConditionAnim(bool isup)
	{
		SetActive(isActive: true);
		if (isup)
		{
			m_cellLevelCondition?.Play("anim_scenario_battle_success_cell_up");
			m_Timer.AddTimerOnce("CellBattleSuccessAttrOpen", (float t) =>
			{
				AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Achievement");
			}, 0.3f);
		}
		else
		{
			m_cellLevelCondition?.Play("anim_scenario_battle_success_cell_in");
		}
	}

	private void SetRank(int rank)
	{
		if (((AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002) ? m_rate_to_icon_map_qiandai : m_rate_to_icon_map).TryGetValue(rank, out var value))
		{
			m_imgRank.Value = value;
		}
	}

	private void SetName(string name)
	{
		m_textInfo.Value = name;
	}

	private void SetIcon(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgLogo.Value = icon;
		}
	}

	private void SetBefore(string before)
	{
		m_txtBefore.Value = before;
	}

	private void SetCurr(string curr)
	{
		m_txtCurr.Value = curr;
	}
}
