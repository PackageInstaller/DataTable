using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PreviewRewardWithCondItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyObj;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemStateCtrl;

	[AutoBind("./ExpiredState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expiredState;

	public void ShowView(BagItemWithGotState p1, string p2, bool p3 = true, bool p4 = false)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummyObj.transform, null);
			m_itemCtrl.RegisterDefaultItemClick();
		}
		m_itemCtrl.SetItemInfo(p1, p3);
		if (p1.IsGot)
		{
			m_itemCtrl.ShowTakenState();
		}
		else
		{
			m_itemCtrl.ShowNorState();
		}
		m_itemNameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
		m_conditionText.SetTextSafely(p2);
		m_itemStateCtrl.SetToUIStateExtra("Normal");
		m_expiredState.SetToUIStateExtra(p4 ? "Expired" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
