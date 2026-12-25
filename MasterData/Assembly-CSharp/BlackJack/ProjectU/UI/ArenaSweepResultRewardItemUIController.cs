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
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(transform, p2: true, p3: false);
	}

	public void UpdateView(BagItem p1)
	{
		m_itemCtrl.SetItemInfo(p1);
	}
}
