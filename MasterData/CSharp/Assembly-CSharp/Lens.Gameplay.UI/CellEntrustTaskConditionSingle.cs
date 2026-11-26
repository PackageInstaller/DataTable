using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellEntrustTaskConditionSingle : UIModule
{
	protected const string TOGGLE_FINISH = "toggle_finish";

	protected const string TXT_CONDITION = "txt_condition";

	protected const string IMG_REWARD = "img_reward";

	protected const string TXT_ITEM_NUM = "txt_itemNum";

	protected const string GO_REWARD = "go_reward";

	protected const string GO_BG_REWARD_FINISH_IMG = "go_bgRewardFinishImg";

	protected const string TOOGLE_CONDITION = "toogle_condition";

	protected LToggleBinderWrapBool m_toggleFinish;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCondition;

	protected LImageBinderWrap<string> m_imgReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	protected GameObjectBinderWrapBool m_goReward;

	protected GameObjectBinderWrapBool m_goBgRewardFinishImg;

	protected LToggleBinderWrapBool m_toogleCondition;

	protected const string TRANS_REWARD_NUM = "trans_RewardNum";

	protected const string TRANS_CONDITION = "trans_Condition";

	protected LStatusCtrl m_transRewardNum;

	protected LStatusCtrl m_transCondition;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transRewardNum = bind.GetComponent<LStatusCtrl>("trans_RewardNum");
		m_transCondition = bind.GetComponent<LStatusCtrl>("trans_Condition");
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtCondition = new LTextMeshProUGUIBinderWrap<string>("txt_condition", bind);
		m_imgReward = new LImageBinderWrap<string>("img_reward", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_itemNum", bind);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_goBgRewardFinishImg = new GameObjectBinderWrapBool("go_bgRewardFinishImg", bind);
		m_toogleCondition = new LToggleBinderWrapBool("toogle_condition", bind);
	}

	public override void Created()
	{
	}

	public void SetConditionData(string des, RewardData rewardData, bool finish)
	{
		m_txtCondition.Value = des;
		m_toggleFinish.Value = finish;
		m_goBgRewardFinishImg.Value = finish;
		m_toogleCondition.Value = finish;
		m_imgReward.Value = AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId).icon;
		m_txtItemNum.Value = rewardData.itemNum.ToString();
		m_transRewardNum.ChangeStatus(finish ? 1 : 0);
		m_transCondition.ChangeStatus(finish ? 1 : 0);
	}
}
