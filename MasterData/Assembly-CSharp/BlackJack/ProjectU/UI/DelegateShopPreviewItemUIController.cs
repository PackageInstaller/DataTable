using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateShopPreviewItemUIController : UIControllerBase
{
	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: true, p3: false);
	}

	public void UpdateView(ItemInfo p1)
	{
		m_itemCtrl.SetItemInfo(p1, p2: false);
		m_text.text = UIUtility.GetItemName(p1.ItemId, p1.ItemType);
	}
}
