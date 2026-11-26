using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioQuestRewardDetail : UIModule
{
	private const string IMG_REWARD_ICON = "imgRewardIcon";

	private const string TXT_REWARD_COUNT = "txtRewardCount";

	private const string IMG_HAS_REWARDED = "imgHasRewarded";

	private const string BTN_REWARD_ICON = "btnRewardIcon";

	private LImageBinderWrap<string> m_imgRewardIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardCount;

	private GameObjectBinderWrapBool m_imgHasRewarded;

	private LButtonBinderWrap<UnityAction> m_btnRewardIcon;

	private int m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRewardIcon = new LImageBinderWrap<string>("imgRewardIcon", bind);
		m_txtRewardCount = new LTextMeshProUGUIBinderWrap<string>("txtRewardCount", bind);
		m_imgHasRewarded = new GameObjectBinderWrapBool("imgHasRewarded", bind);
		m_btnRewardIcon = new LButtonBinderWrap<UnityAction>("btnRewardIcon", bind);
	}

	public override void Created()
	{
		m_btnRewardIcon.Add = OnBtnRewardIcon;
	}

	public void SetData(RewardData rewardData, bool hasRewarded)
	{
		m_id = rewardData.itemId;
		m_imgHasRewarded.Value = hasRewarded;
		m_txtRewardCount.Value = rewardData.itemNum.ToString();
		m_imgRewardIcon.Value = RewardUtil.GetRewardIcon(rewardData);
	}

	private void OnBtnRewardIcon()
	{
	}
}
