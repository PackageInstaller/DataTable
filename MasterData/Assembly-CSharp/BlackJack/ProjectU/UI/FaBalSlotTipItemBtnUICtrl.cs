using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBalSlotTipItemBtnUICtrl : UIControllerBase
{
	public ItemInfo m_itemInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButtton;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	public event Action<ItemInfo> EventOnItemClick;

	public void ShowView(ItemInfo _1, int _1 = -1)
	{
		if (_1 == null)
		{
			m_itemInfo = null;
			m_itemState.SetToUIStateExtra("Empty");
			return;
		}
		m_itemInfo = _1;
		gameObject.SetActiveSafely(_1: true);
		m_itemState.SetToUIStateExtra("Normal");
		UIUtility.SetItemIcon(m_itemImage, _1.ItemId, _1.ItemType);
		int count = _1.Count;
		long num = BagUtilty.GetItemNum(_1.ItemId, _1.ItemType);
		if (_1 >= 0)
		{
			num = _1;
		}
		UIUtility.SetNumberTextColor(m_valueText, (int)num, count);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButtton.onClick.AddListener(() =>
		{
			if (EventOnItemClick != null)
			{
				EventOnItemClick(m_itemInfo);
			}
		});
	}
}
