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

	public void ShowView(BagItem _1, bool _1 = true, bool _1 = false)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummyObj.transform, null);
			m_itemCtrl.RegisterDefaultItemClick();
		}
		m_itemCtrl.SetItemInfo(_1, _1);
		m_itemNameText.text = UIUtility.GetItemName(_1.m_itemId, _1.m_type);
		m_itemStateCtrl.SetToUIStateExtra("Normal");
		m_expiredState.SetToUIStateExtra(_1 ? "Expired" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
