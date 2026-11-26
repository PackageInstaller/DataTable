using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeCenterRewardTip : UIModule
{
	protected const string ICON = "icon";

	protected const string BTN_REWARD = "btn_reward";

	protected LImageBinderWrap<string> m_icon;

	protected LButtonBinderWrap<UnityAction> m_btnReward;

	private Action m_rewardCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_btnReward = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
	}

	public override void Created()
	{
		m_btnReward.Add = OnClick_RewardBtn;
	}

	public override void OnClose()
	{
		m_btnReward.Remove = OnClick_RewardBtn;
		m_rewardCallback = null;
	}

	private void OnClick_RewardBtn()
	{
		m_rewardCallback?.Invoke();
	}

	public void SetData(Action rewardCallback)
	{
		m_rewardCallback = rewardCallback;
	}
}
