using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ComposeRongLianConfirmItemUICtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	public void SetItemInfo(BagItem _1, bool _1 = true)
	{
		m_itemCtrl.SetItemInfo(_1, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_dummy.transform, null, true, true);
	}
}
