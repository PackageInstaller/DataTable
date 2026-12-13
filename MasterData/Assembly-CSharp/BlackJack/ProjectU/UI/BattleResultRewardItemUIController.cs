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
		m_itemCtrl = UIUtility.AttachRewardItemWithTagCtrl(transform, true, true);
	}

	public void SetItem(BagItem _1)
	{
		m_itemCtrl.SetItemInfo(_1);
	}

	public void SetRewardState(RewardItemWithTagUIController.ERewardState _1)
	{
		m_itemCtrl.SetRewardState(_1);
	}

	public void SetEmpty()
	{
		m_itemCtrl.ItemCtrl.SetNoItemInfo();
		m_itemCtrl.ItemCtrl.SetNoItemState(_1: false);
	}

	public void ShowListUpState(bool _1)
	{
		m_itemCtrl.ItemCtrl.ShowListUpState(_1);
	}

	public void Show(bool _1, Action _1)
	{
		m_itemCtrl.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
