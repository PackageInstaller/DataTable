using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellEntrustTaskCondition : UIModule
{
	protected const string TOGGLE_FINISH = "toggle_finish";

	protected const string TXT_CONDITION = "txt_condition";

	protected const string IMG_REWARD = "img_reward";

	protected const string TXT_ITEM_NUM = "txt_itemNum";

	protected const string GO_REWARD = "go_reward";

	protected const string GO_BG_REWARD_FINISH_IMG = "go_bgRewardFinishImg";

	protected const string GO_LINE = "go_line";

	protected const string ACTIVE_SEL_BG = "active_sel_bg";

	protected const string COLOR_CONDITION = "color_condition";

	protected const string COLOR_REWARD_NUM = "color_rewardNum";

	protected LToggleBinderWrapBool m_toggleFinish;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCondition;

	protected LImageBinderWrap<string> m_imgReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	protected GameObjectBinderWrapBool m_goReward;

	protected GameObjectBinderWrapBool m_goBgRewardFinishImg;

	protected GameObjectBinderWrapBool m_goLine;

	protected GameObjectBinderWrapBool m_activeSelBg;

	protected LTextMeshProUGUIBinderWrapColor m_colorCondition;

	protected LTextMeshProUGUIBinderWrapColor m_colorRewardNum;

	protected const string CELL_ENTRUST_TASK_CONDITION = "cellEntrustTaskCondition";

	protected LStatusCtrl m_cellEntrustTaskCondition;

	private Color FinishColor = new Color32(216, 117, 0, byte.MaxValue);

	private Color NormalColor = new Color32(95, 89, 82, byte.MaxValue);

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellEntrustTaskCondition = bind.GetComponent<LStatusCtrl>("cellEntrustTaskCondition");
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtCondition = new LTextMeshProUGUIBinderWrap<string>("txt_condition", bind);
		m_imgReward = new LImageBinderWrap<string>("img_reward", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_itemNum", bind);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_goBgRewardFinishImg = new GameObjectBinderWrapBool("go_bgRewardFinishImg", bind);
		m_goLine = new GameObjectBinderWrapBool("go_line", bind);
		m_activeSelBg = new GameObjectBinderWrapBool("active_sel_bg", bind);
		m_colorCondition = new LTextMeshProUGUIBinderWrapColor("color_condition", bind);
		m_colorRewardNum = new LTextMeshProUGUIBinderWrapColor("color_rewardNum", bind);
	}

	public override void Created()
	{
		m_cellEntrustTaskCondition.Bind(bind);
	}

	public void SetConditionData(string des, RewardData rewardData, bool finish, bool showLine)
	{
		m_txtCondition.Value = des;
		m_toggleFinish.Value = finish;
		m_goBgRewardFinishImg.Value = finish;
		m_activeSelBg.Value = finish;
		m_goLine.Value = showLine;
		m_cellEntrustTaskCondition.ChangeStatus(finish ? 1 : 0);
		m_imgReward.Value = AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId).icon;
		m_txtItemNum.Value = rewardData.itemNum.ToString();
	}
}
