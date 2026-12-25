using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelrySelectItemUIController : UIControllerBase
{
	private int m_itemId;

	[AutoBind("./EquipImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./EquipQualityBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_curStateCtrl;

	[AutoBind("./GotState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_gotStateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public int ItemId => m_itemId;

	public event Action<GameObject, int> EventOnItemClick;

	public void InitItem(Action<GameObject, int> p1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnItemClick = null;
		EventOnItemClick += p1;
		transform.localPosition = Vector3.zero;
	}

	public void UpdateItem(int p1)
	{
		m_itemId = p1;
		ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(m_itemId);
		if (m_itemId == 0 || configDataWishJewelryItemInfo == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryItemInfo.Items.get_Item(0).ItemId);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		AtlasUtils.SetAtlasEnchantmentRareBg(m_rarityImage, configDataItemInfo.Rarity);
		m_nameText.SetTextSafely(configDataItemInfo.ItemName);
	}

	public void RefreshItem(bool p1, bool p2, bool p3)
	{
		if (m_itemId != 0)
		{
			m_curStateCtrl.SetToUIStateExtra(p1 ? "Present" : "Normal");
			if (m_gotStateCtrl != null)
			{
				m_gotStateCtrl.SetToUIStateExtra(p3 ? "Got" : "Normal");
			}
			m_selectStateCtrl.SetToUIStateExtra(p2 ? "Select" : "UnSelect");
		}
	}

	private void OnButtonClick()
	{
		if (m_itemId != 0 && EventOnItemClick != null)
		{
			EventOnItemClick(gameObject, m_itemId);
		}
	}
}
