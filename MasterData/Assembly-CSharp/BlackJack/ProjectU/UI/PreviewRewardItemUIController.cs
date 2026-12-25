using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PreviewRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyObj;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemStateCtrl;

	[AutoBind("./ExpiredState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expiredState;

	public void ShowView(BagItem p1, bool p2 = true, bool p3 = false)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummyObj.transform, null);
			m_itemCtrl.RegisterDefaultItemClick();
		}
		m_itemCtrl.SetItemInfo(p1, p2);
		m_itemNameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
		m_itemStateCtrl.SetToUIStateExtra("Normal");
		m_expiredState.SetToUIStateExtra(p3 ? "Expired" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
