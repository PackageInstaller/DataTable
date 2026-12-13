using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class LostRewardRetrievalItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(transform, null, true, true);
		m_itemCtrl.transform.SetAsFirstSibling();
	}

	public void SetItemData(BagItem _1, bool _1)
	{
		if (_1 != null)
		{
			m_itemCtrl.SetActiveSafely(_1: true);
			m_itemCtrl.SetItemInfo(_1);
			if (_1)
			{
				m_itemCtrl.ShowTakenState();
			}
			else
			{
				m_itemCtrl.ShowNorState();
			}
		}
		else
		{
			m_itemCtrl.SetNoItemInfo();
		}
	}
}
