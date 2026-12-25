using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class LostRewardRetrievalItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(transform, null, p3: true, p4: true);
		m_itemCtrl.transform.SetAsFirstSibling();
	}

	public void SetItemData(BagItem p1, bool p2)
	{
		if (p1 != null)
		{
			m_itemCtrl.SetActiveSafely(p2: true);
			m_itemCtrl.SetItemInfo(p1);
			if (p2)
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
