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

	public void ShowView(ItemInfo p1, int p2 = -1)
	{
		if (p1 == null)
		{
			m_itemInfo = null;
			m_itemState.SetToUIStateExtra("Empty");
			return;
		}
		m_itemInfo = p1;
		gameObject.SetActiveSafely(p2: true);
		m_itemState.SetToUIStateExtra("Normal");
		UIUtility.SetItemIcon(m_itemImage, p1.ItemId, p1.ItemType);
		int count = p1.Count;
		long num = BagUtilty.GetItemNum(p1.ItemId, p1.ItemType);
		if (p2 >= 0)
		{
			num = p2;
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
