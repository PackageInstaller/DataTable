using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStoreItem : ScrollItemBaseUIController
{
	public Action<XiyouShopEventInfo.ShopItem> ActionOnBuyOperation;

	private XiyouShopEventInfo.ShopItem m_storeItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemName;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coinIcon;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_price;

	public override void Init(UIControllerBase p1, bool p2 = true)
	{
		base.Init(p1, p2);
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void FillInfo(XiyouShopEventInfo.ShopItem p1, ConfigDataItemInfo p2)
	{
		m_storeItem = p1;
		string p3 = string.Empty;
		string p4 = string.Empty;
		Rarity rarity = Rarity.Rarity_SR;
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(p1.Id);
		if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_CardPack)
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(configDataXiyouShopItemInfo.P1);
			if (configDataXiyouCardPackInfo != null)
			{
				p3 = configDataXiyouCardPackInfo.IconRes;
				p4 = configDataXiyouCardPackInfo.Name;
			}
		}
		else if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_Relic)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(configDataXiyouShopItemInfo.P1);
			if (configDataXiyouRelicsInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
				if (configDataItemInfo != null)
				{
					p3 = configDataItemInfo.ItemIcon;
					p4 = configDataItemInfo.ItemName;
					rarity = configDataItemInfo.Rarity;
				}
			}
		}
		m_itemImg.SetSpriteSafely(AssetUtility.GetSprite(p3));
		m_itemName.SetTextSafely(p4);
		m_itemCount.SetTextSafely(1);
		m_qualityImg.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[(int)(rarity - 1)]));
		if (p2 != null)
		{
			m_coinIcon.SetSpriteSafely(AssetUtility.GetSprite(p2.ItemIcon));
		}
		m_price.SetTextSafely(p1.Price);
		m_itemState.SetToUIStateExtra((p1.BuyTimes >= p1.BuyTimesMax) ? "Seldout" : "Normal");
	}

	private void OnItemClick()
	{
		if (m_storeItem.BuyTimes < m_storeItem.BuyTimesMax && ActionOnBuyOperation != null)
		{
			ActionOnBuyOperation(m_storeItem);
		}
	}
}
