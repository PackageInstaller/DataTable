using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OneGradePanelMatItemUIController : UIControllerBase
{
	public int? m_hasCount;

	public ItemInfo m_itemInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButtton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_itemImage;

	[AutoBind("./MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	public event Action<ItemInfo, int> EventOnItemClick;

	public void ShowView(ItemInfo _1)
	{
		m_itemInfo = _1;
		m_hasCount = null;
		ShowInternal();
	}

	public void ShowView(ItemInfo _1, int _1)
	{
		m_itemInfo = _1;
		m_hasCount = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButtton.onClick.AddListener(() =>
		{
			if (EventOnItemClick != null)
			{
				EventOnItemClick(m_itemInfo, m_hasCount.GetValueOrDefault());
			}
		});
	}

	private void ShowInternal()
	{
		gameObject.SetActiveSafely(_1: true);
		UIUtility.SetItemIcon(m_itemImage, m_itemInfo.ItemId, m_itemInfo.ItemType);
		int count = m_itemInfo.Count;
		if (!m_hasCount.HasValue)
		{
			m_hasCount = (int)BagUtilty.GetItemNum(m_itemInfo.ItemId, m_itemInfo.ItemType);
		}
		UIUtility.SetNumberTextColor(m_valueText, m_hasCount.GetValueOrDefault(), count);
	}
}
