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

	public override void Init(UIControllerBase _1, bool _1 = true)
	{
		base.Init(_1, _1);
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void FillInfo(XiyouShopEventInfo.ShopItem _1, ConfigDataItemInfo _1)
	{
		m_storeItem = _1;
		string text = string.Empty;
		string text2 = string.Empty;
		Rarity rarity = Rarity.Rarity_SR;
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(_1.Id);
		if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_CardPack)
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(configDataXiyouShopItemInfo.P1);
			if (configDataXiyouCardPackInfo != null)
			{
				text = configDataXiyouCardPackInfo.IconRes;
				text2 = configDataXiyouCardPackInfo.Name;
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
					text = configDataItemInfo.ItemIcon;
					text2 = configDataItemInfo.ItemName;
					rarity = configDataItemInfo.Rarity;
				}
			}
		}
		m_itemImg.SetSpriteSafely(AssetUtility.GetSprite(text));
		m_itemName.SetTextSafely(text2);
		m_itemCount.SetTextSafely(1);
		m_qualityImg.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[(int)(rarity - 1)]));
		if (_1 != null)
		{
			m_coinIcon.SetSpriteSafely(AssetUtility.GetSprite(_1.ItemIcon));
		}
		m_price.SetTextSafely(_1.Price);
		m_itemState.SetToUIStateExtra((_1.BuyTimes >= _1.BuyTimesMax) ? "Seldout" : "Normal");
	}

	private void OnItemClick()
	{
		if (m_storeItem.BuyTimes < m_storeItem.BuyTimesMax && ActionOnBuyOperation != null)
		{
			ActionOnBuyOperation(m_storeItem);
		}
	}
}
