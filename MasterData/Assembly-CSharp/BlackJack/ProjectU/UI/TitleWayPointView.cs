using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class TitleWayPointView : UIControllerBase
{
	[AutoBind("./RewardButton", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_btnReward;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnReward.gameObject.SetActiveSafely(_1: false);
	}

	public void SetRewardButtonClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnReward", _1);
	}
}
