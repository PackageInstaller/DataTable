using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoMainItemLockCtrl : UIControllerBase
{
	private ItemInfo m_itemInfo;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public event Action<ItemInfo> EventOnUnClick;

	public void ShowView(ItemInfo p1)
	{
		m_itemInfo = p1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		m_imageIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		int count = p1.Count;
		long itemNum = BagUtilty.GetItemNum(p1.ItemId, p1.ItemType);
		UIUtility.SetNumberTextColor(m_text, (int)itemNum, count);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	protected void OnClickCb()
	{
		if (EventOnUnClick != null)
		{
			EventOnUnClick(m_itemInfo);
		}
	}
}
