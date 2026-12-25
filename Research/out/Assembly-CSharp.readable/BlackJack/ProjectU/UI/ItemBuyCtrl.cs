using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ItemBuyCtrl : UIControllerBase
{
	private BuyButtonCtrl m_buyState;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_txtItemDes;

	[AutoBind("./BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnBuy;

	[AutoBind("./RemindGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_remindGroup;

	[AutoBind("./RemindGroup/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_nextCurrency;

	[AutoBind("./RemindGroup/NumText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nextPrice;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuy.gameObject);
		m_txtItemDes.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void Show(GoldWareItemData p1, ItemUIInfo p2)
	{
		if (m_remindGroup != null)
		{
			m_remindGroup.SetActiveSafely(p2: false);
		}
		if (m_txtItemDes != null)
		{
			string desc = p2.m_desc;
			if ((object)m_txtItemDes != null)
			{
				m_txtItemDes.SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent || p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			m_btnBuy.SetActiveSafely(p2: false);
			return;
		}
		m_buyState.ShowBuyPrice(p1.currencyType, p1.price);
		UpdateNextPrice(p1.itemfix);
	}

	public void Show(GoldWareItemData p1, BagItem p2, ItemUIInfo p3)
	{
		if (m_remindGroup != null)
		{
			m_remindGroup.SetActiveSafely(p2: false);
		}
		if (m_txtItemDes != null)
		{
			string desc = p3.m_desc;
			if ((object)m_txtItemDes != null)
			{
				m_txtItemDes.SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent || p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			m_btnBuy.SetActiveSafely(p2: false);
			return;
		}
		m_buyState.ShowBuyPrice(p1.currencyType, p1.price);
		UpdateNextPrice(p1.itemfix);
	}

	private void UpdateNextPrice(FixedStoreItem p1)
	{
		if (p1 != null && m_remindGroup != null && p1._0024Uib())
		{
			int num = p1._0024aIb();
			if (num <= 0 || num - p1._0024Zib() > 1)
			{
				m_remindGroup.SetActiveSafely(p2: true);
				m_nextPrice.SetTextSafely(p1._0024vib());
				string p2 = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p1._0024tib());
				m_nextCurrency.SetSpriteSafely(AssetUtility.GetSprite(p2));
			}
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_txtItemDes.gameObject);
	}
}
