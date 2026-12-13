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

	public void Show(GoldWareItemData _1, ItemUIInfo _1)
	{
		if (m_remindGroup != null)
		{
			m_remindGroup.SetActiveSafely(_1: false);
		}
		if (m_txtItemDes != null)
		{
			string desc = _1.m_desc;
			if ((object)m_txtItemDes != null)
			{
				m_txtItemDes.SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (_1.lockedType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || _1.lockedType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent || _1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			m_btnBuy.SetActiveSafely(_1: false);
			return;
		}
		m_buyState.ShowBuyPrice(_1.currencyType, _1.price);
		UpdateNextPrice(_1.itemfix);
	}

	public void Show(GoldWareItemData _1, BagItem _1, ItemUIInfo _1)
	{
		if (m_remindGroup != null)
		{
			m_remindGroup.SetActiveSafely(_1: false);
		}
		if (m_txtItemDes != null)
		{
			string desc = _1.m_desc;
			if ((object)m_txtItemDes != null)
			{
				m_txtItemDes.SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (_1.lockedType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || _1.lockedType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent || _1.lockedType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			m_btnBuy.SetActiveSafely(_1: false);
			return;
		}
		m_buyState.ShowBuyPrice(_1.currencyType, _1.price);
		UpdateNextPrice(_1.itemfix);
	}

	private void UpdateNextPrice(FixedStoreItem _1)
	{
		if (_1 != null && m_remindGroup != null && _1._0024mHb())
		{
			int num = _1._0024RHb();
			if (num <= 0 || num - _1._0024rHb() > 1)
			{
				m_remindGroup.SetActiveSafely(_1: true);
				m_nextPrice.SetTextSafely(_1._0024MHb());
				string text = BagItemHelper._0024lKB(ItemType.ItemType_Currency, (int)_1._0024KHb());
				m_nextCurrency.SetSpriteSafely(AssetUtility.GetSprite(text));
			}
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_txtItemDes.gameObject);
	}
}
