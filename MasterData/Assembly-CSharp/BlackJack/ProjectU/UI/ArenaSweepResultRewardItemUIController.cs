using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArenaSweepResultRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(transform, true, false);
	}

	public void UpdateView(BagItem _1)
	{
		m_itemCtrl.SetItemInfo(_1);
	}
}
