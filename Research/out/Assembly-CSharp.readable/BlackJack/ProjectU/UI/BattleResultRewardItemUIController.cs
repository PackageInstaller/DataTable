using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleResultRewardItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	private RewardItemWithTagUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachRewardItemWithTagCtrl(transform, p2: true, p3: true);
	}

	public void SetItem(BagItem p1)
	{
		m_itemCtrl.SetItemInfo(p1);
	}

	public void SetRewardState(RewardItemWithTagUIController.ERewardState p1)
	{
		m_itemCtrl.SetRewardState(p1);
	}

	public void SetEmpty()
	{
		m_itemCtrl.ItemCtrl.SetNoItemInfo();
		m_itemCtrl.ItemCtrl.SetNoItemState(p1: false);
	}

	public void ShowListUpState(bool p1)
	{
		m_itemCtrl.ItemCtrl.ShowListUpState(p1);
	}

	public void Show(bool p1, Action p2)
	{
		m_itemCtrl.SetActiveSafely(p2: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", p1, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}
}
