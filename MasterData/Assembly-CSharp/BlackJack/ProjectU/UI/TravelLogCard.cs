using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelLogCard : UIControllerBase
{
	private const int MAX_ITEM_ICON_COUNT = 2;

	private List<CommonItemIconUIController> m_itemIcons;

	private TravelLogAchievementItem m_achievementItem;

	[AutoBind("./Content/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txt;

	[AutoBind("./RightGroup/IconDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardDummy1;

	[AutoBind("./RightGroup/IconDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardDummy2;

	[AutoBind("./RightGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIcons = new List<CommonItemIconUIController>();
		m_achievementItem = GameObjectUtility.AddControllerToGameObject<TravelLogAchievementItem>(m_achievementRoot);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetLogText(ConfigDataHomeTravelEventTextInfo p1, int p2)
	{
		if (p1 == null)
		{
			m_txt.SetTextSafely(string.Empty);
			return;
		}
		string text = p1.GetLocText();
		if (text.Contains("{NAME}"))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			string newValue = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey) : string.Empty);
			text = text.Replace("{NAME}", newValue);
		}
		m_txt.SetTextSafely(text);
	}

	public void SetLogIcon(ConfigDataHomeTravelEventTextInfo p1)
	{
		if (p1 == null)
		{
			m_icon.SetActiveSafely(p2: false);
			m_icon.sprite = null;
			return;
		}
		ConfigDataHomeTravelEventTextIcon configDataHomeTravelEventTextIcon = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextIcon(p1.IconID);
		if (configDataHomeTravelEventTextIcon == null)
		{
			m_icon.SetActiveSafely(p2: false);
			m_icon.sprite = null;
		}
		else
		{
			m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataHomeTravelEventTextIcon.IconRes));
			m_icon.SetActiveSafely(p2: true);
		}
	}

	public CommonItemIconUIController GetOrCreateItemIcon(int p1)
	{
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_itemIcons.IsIndexValid(p1))
		{
			commonItemIconUIController = m_itemIcons.get_Item(p1);
		}
		else if (p1 >= 0 && p1 < 2)
		{
			if (p1 == 0)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(m_rewardDummy1, null);
			}
			if (p1 == 1)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(m_rewardDummy2, null);
			}
			m_itemIcons.Add(commonItemIconUIController);
		}
		return commonItemIconUIController;
	}

	public void ShowItemIcons(List<BagItem> p1)
	{
		HideAllItemIcons();
		p1?.RemoveAll((BagItem bagItem) => bagItem.m_count <= 0);
		int num = p1?.Count ?? 0;
		for (int num2 = 0; num2 < 2 && num2 < num; num2++)
		{
			CommonItemIconUIController orCreateItemIcon = GetOrCreateItemIcon(num2);
			if (orCreateItemIcon != null)
			{
				BagItem p2 = p1.get_Item(num2);
				orCreateItemIcon.SetActiveSafely(p2: true);
				orCreateItemIcon.SetItemInfo(p2);
				orCreateItemIcon.RegisterDefaultItemClick();
			}
		}
	}

	public void ShowItemIcons(List<ItemInfo> p1)
	{
		HideAllItemIcons();
		p1?.RemoveAll((ItemInfo itemInfo) => itemInfo.Count <= 0);
		int num = p1?.Count ?? 0;
		for (int num2 = 0; num2 < 2 && num2 < num; num2++)
		{
			CommonItemIconUIController orCreateItemIcon = GetOrCreateItemIcon(num2);
			if (orCreateItemIcon != null)
			{
				ItemInfo p2 = p1.get_Item(num2);
				orCreateItemIcon.SetActiveSafely(p2: true);
				orCreateItemIcon.SetItemInfo(p2);
				orCreateItemIcon.RegisterDefaultItemClick();
			}
		}
	}

	public void HideAllItemIcons()
	{
		if (m_itemIcons == null)
		{
			return;
		}
		foreach (CommonItemIconUIController itemIcon in m_itemIcons)
		{
			itemIcon.SetActiveSafely(p2: false);
		}
	}

	public void SetAchievementView(ConfigDataHomeTravelAchievementInfo p1)
	{
		if (p1 == null)
		{
			m_achievementItem.SetActive(p1: false);
			return;
		}
		m_achievementItem.SetActive(p1: true);
		m_achievementItem.Inflate(p1.GetLocTitle(), p2: false);
	}
}
