using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellPetDuelCondition : UIModule
{
	private const string IMG_REWARD = "img_reward";

	private const string TOGGLE_FINISH = "toggle_Finish";

	private const string TXT_REWARD_NUM = "txt_rewardNum";

	private const string TXT_TASK_DES = "txt_taskDes";

	private const string COLOR_TXT_REWARD = "color_txtReward";

	private const string ALPHA_BG = "alpha_bg";

	private const string GO_BG2 = "go_bg2";

	private const string COLOR_TXT_DES = "color_txtDes";

	private LImageBinderWrap<string> m_imgReward;

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtTaskDes;

	private LTextMeshProUGUIBinderWrapColor m_colorTxtReward;

	private LImageBinderWrapFloat m_alphaBg;

	private GameObjectBinderWrapBool m_goBg2;

	private LTextMeshProUGUIBinderWrapColor m_colorTxtDes;

	private static readonly Color s_colorRewardUndone = Color.white;

	private static readonly Color s_colorRewardDone = new Color(1f, 191f / 255f, 53f / 255f, 1f);

	private static readonly Color s_colorDescUndone = new Color(1f, 1f, 1f, 0.8f);

	private static readonly Color s_colorDescDone = Color.white;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgReward = new LImageBinderWrap<string>("img_reward", bind);
		m_toggleFinish = new LToggleBinderWrapBool("toggle_Finish", bind);
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_txtTaskDes = new LTextMeshProUGUIBinderWrap<string>("txt_taskDes", bind);
		m_colorTxtReward = new LTextMeshProUGUIBinderWrapColor("color_txtReward", bind);
		m_alphaBg = new LImageBinderWrapFloat("alpha_bg", bind);
		m_goBg2 = new GameObjectBinderWrapBool("go_bg2", bind);
		m_colorTxtDes = new LTextMeshProUGUIBinderWrapColor("color_txtDes", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(CellPetDuelConditionData data, int index)
	{
		m_toggleFinish.Value = data.finished;
		m_goBg2.Value = data.finished;
		m_alphaBg.Value = (data.finished ? 0.8f : 0.5f);
		m_colorTxtReward.Value = (data.finished ? s_colorRewardDone : s_colorRewardUndone);
		m_colorTxtDes.Value = (data.finished ? s_colorDescDone : s_colorDescUndone);
		if (TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().HasKey(data.conditionId))
		{
			string text = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(data.conditionId).descShow.value ?? string.Empty;
			text = ((!text.Contains("{time}")) ? StringTool.Format(text, data.conditionParam.ToString()) : text.Replace("{time}", data.conditionParam.ToString()));
			m_txtTaskDes.Value = text;
		}
		else
		{
			m_txtTaskDes.Value = string.Empty;
		}
		m_imgReward.Value = data.rewardIcon ?? string.Empty;
		m_txtRewardNum.Value = data.rewardNum.ToString();
	}

	public void setDataContent(CellPetDuelConditionData data, int index)
	{
		SetDataContent(data, index);
	}
}
