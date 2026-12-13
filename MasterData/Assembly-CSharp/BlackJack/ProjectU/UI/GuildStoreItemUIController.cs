using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GuildStoreItemUIController : ScrollItemBaseUIController
{
	private StoreWareUICtrl_Gold m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItemInfo(FixedStoreItem _1)
	{
		m_itemCtrl = transform.gameObject.GetComponent<StoreWareUICtrl_Gold>();
		if (null != m_itemCtrl)
		{
			m_itemCtrl.ShowData(_1);
		}
	}
}
