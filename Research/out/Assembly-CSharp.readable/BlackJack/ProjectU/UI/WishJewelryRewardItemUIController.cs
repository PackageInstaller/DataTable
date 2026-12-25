using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelryRewardItemUIController : UIControllerBase
{
	private int m_itemId;

	[AutoBind("./EquipImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./EquipQualityBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gotStateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./AniState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_aniStateCtrl;

	public int ItemId => m_itemId;

	public event Action<GameObject, int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnItemClick = null;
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
	}

	public void SetAniState(bool p1, bool p2)
	{
		CommonUIStateController aniStateCtrl = m_aniStateCtrl;
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Got" : "Rot");
		}
		else
		{
			p3 = "None";
		}
		aniStateCtrl.SetToUIStateExtra(p3);
	}

	public bool DuringAniState()
	{
		if (!m_aniStateCtrl.CheckCurrentUIStatePlaying("Rot"))
		{
			return m_aniStateCtrl.CheckCurrentUIStatePlaying("Got");
		}
		return true;
	}

	public void RefreshItem(bool p1, bool p2)
	{
		if (m_itemId != 0)
		{
			m_gotStateCtrl.SetToUIStateExtra(p2 ? "Got" : "Normal");
			m_selectStateCtrl.SetToUIStateExtra((p1 && !p2) ? "Select" : "UnSelect");
			SetAniState(p1: false, p2: false);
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
