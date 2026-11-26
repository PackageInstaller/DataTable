using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class PriceShowCommonUI : UIModule
{
	private const string ICON = "icon";

	private const string NUM = "num";

	private LImageBinderWrap<string> m_icon;

	private LTextMeshProUGUIBinderWrap<string> m_num;

	private RewardData _data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_num = new LTextMeshProUGUIBinderWrap<string>("num", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(string rewardStr)
	{
		RewardData firstRewardData = RewardUtil.GetFirstRewardData(rewardStr);
		Refresh(firstRewardData);
	}

	public void Refresh(RewardData data)
	{
		if (data.itemId != _data.itemId || data.itemType != _data.itemType)
		{
			m_icon.Value = RewardUtil.GetRewardIcon(data);
		}
		m_num.Value = data.itemNum.ToString();
	}
}
