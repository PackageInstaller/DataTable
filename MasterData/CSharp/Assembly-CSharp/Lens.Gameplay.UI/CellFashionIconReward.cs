using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFashionIconReward : UIModule
{
	protected const string IMG_REWARDS = "img_rewards";

	protected const string TXT_REWARDS = "txt_rewards";

	protected const string ACTIVE_SPECIAL_ACTIVE = "active_specialActive";

	protected const string ACTIVE_EXTRA_GIFT = "active_extraGift";

	protected const string ON_CLICK_OPEN_TIP = "onClick_openTip";

	protected LImageBinderWrap<string> m_imgRewards;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewards;

	protected GameObjectBinderWrapBool m_activeSpecialActive;

	protected GameObjectBinderWrapBool m_activeExtraGift;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenTip;

	private RewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRewards = new LImageBinderWrap<string>("img_rewards", bind);
		m_txtRewards = new LTextMeshProUGUIBinderWrap<string>("txt_rewards", bind);
		m_activeSpecialActive = new GameObjectBinderWrapBool("active_specialActive", bind);
		m_activeExtraGift = new GameObjectBinderWrapBool("active_extraGift", bind);
		m_onClickOpenTip = new LButtonBinderWrap<UnityAction>("onClick_openTip", bind);
	}

	public override void Created()
	{
		m_onClickOpenTip.Add = OnClickOpenTip;
	}

	public void SetItemData(RewardData data, bool specialActive = false, bool extraGift = false)
	{
		m_rewardData = data;
		m_imgRewards.Value = RewardUtil.GetRewardIcon(data);
		m_txtRewards.Value = RewardUtil.GetRewardName(data);
		m_activeSpecialActive.Value = specialActive;
		m_activeExtraGift.Value = extraGift;
	}

	public void OnClickOpenTip()
	{
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_rewardData.itemType, m_rewardData.itemId);
	}
}
