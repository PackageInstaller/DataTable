using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamStarItem : UIModule
{
	protected const string ACTIVE_STAR = "active_star";

	protected const string TEXT_DESC = "text_desc";

	protected const string ACTIVE_COMPLETE_BG = "active_complete_bg";

	protected const string ACTIVE_TICK = "active_tick";

	protected const string IMG_REWARD = "img_reward";

	protected const string TEXT_REWARD_COUNT = "text_reward_count";

	protected GameObjectBinderWrapBool m_activeStar;

	protected LTextMeshProUGUIBinderWrap<string> m_textDesc;

	protected GameObjectBinderWrapBool m_activeCompleteBg;

	protected GameObjectBinderWrapBool m_activeTick;

	protected LImageBinderWrap<string> m_imgReward;

	protected LTextMeshProUGUIBinderWrap<string> m_textRewardCount;

	protected const string TMP_CONDITION = "tmp_condition";

	protected LTextMeshProUGUI m_tmpCondition;

	protected CellMultipleTeamStarItemParam m_Param;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tmpCondition = bind.GetComponent<LTextMeshProUGUI>("tmp_condition");
		m_activeStar = new GameObjectBinderWrapBool("active_star", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("text_desc", bind);
		m_activeCompleteBg = new GameObjectBinderWrapBool("active_complete_bg", bind);
		m_activeTick = new GameObjectBinderWrapBool("active_tick", bind);
		m_imgReward = new LImageBinderWrap<string>("img_reward", bind);
		m_textRewardCount = new LTextMeshProUGUIBinderWrap<string>("text_reward_count", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(CellMultipleTeamStarItemParam param)
	{
		if (param != null)
		{
			m_Param = param;
			m_activeTick.Value = m_Param.complete;
			m_activeCompleteBg.Value = m_Param.complete;
			m_activeStar.Value = m_Param.complete;
			m_tmpCondition.style.useGlow = m_Param.complete;
			m_tmpCondition.RefreshStyle();
			m_textDesc.Value = m_Param.desc;
			m_textRewardCount.Value = m_Param.rewardCountStr;
			m_imgReward.Value = m_Param.rewardIcon;
		}
	}
}
