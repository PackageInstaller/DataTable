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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetLogText(ConfigDataHomeTravelEventTextInfo _1, int _1)
	{
		if (_1 == null)
		{
			m_txt.SetTextSafely(string.Empty);
			return;
		}
		string text = _1.GetLocText();
		if (text.Contains("{NAME}"))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			string newValue = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey) : string.Empty);
			text = text.Replace("{NAME}", newValue);
		}
		m_txt.SetTextSafely(text);
	}

	public void SetLogIcon(ConfigDataHomeTravelEventTextInfo _1)
	{
		if (_1 == null)
		{
			m_icon.SetActiveSafely(_1: false);
			m_icon.sprite = null;
			return;
		}
		ConfigDataHomeTravelEventTextIcon configDataHomeTravelEventTextIcon = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextIcon(_1.IconID);
		if (configDataHomeTravelEventTextIcon == null)
		{
			m_icon.SetActiveSafely(_1: false);
			m_icon.sprite = null;
		}
		else
		{
			m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataHomeTravelEventTextIcon.IconRes));
			m_icon.SetActiveSafely(_1: true);
		}
	}

	public CommonItemIconUIController GetOrCreateItemIcon(int _1)
	{
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_itemIcons.IsIndexValid(_1))
		{
			commonItemIconUIController = m_itemIcons.get_Item(_1);
		}
		else if (_1 >= 0 && _1 < 2)
		{
			if (_1 == 0)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(m_rewardDummy1, null);
			}
			if (_1 == 1)
			{
				commonItemIconUIController = CommonItemIconUIController.CreateItemIcon(m_rewardDummy2, null);
			}
			m_itemIcons.Add(commonItemIconUIController);
		}
		return commonItemIconUIController;
	}

	public void ShowItemIcons(List<BagItem> _1)
	{
		HideAllItemIcons();
		_1?.RemoveAll((BagItem bagItem2) => bagItem2.m_count <= 0);
		int num = _1?.Count ?? 0;
		for (int num2 = 0; num2 < 2 && num2 < num; num2++)
		{
			CommonItemIconUIController orCreateItemIcon = GetOrCreateItemIcon(num2);
			if (orCreateItemIcon != null)
			{
				BagItem bagItem = _1.get_Item(num2);
				orCreateItemIcon.SetActiveSafely(_1: true);
				orCreateItemIcon.SetItemInfo(bagItem);
				orCreateItemIcon.RegisterDefaultItemClick();
			}
		}
	}

	public void ShowItemIcons(List<ItemInfo> _1)
	{
		HideAllItemIcons();
		_1?.RemoveAll((ItemInfo itemInfo2) => itemInfo2.Count <= 0);
		int num = _1?.Count ?? 0;
		for (int num2 = 0; num2 < 2 && num2 < num; num2++)
		{
			CommonItemIconUIController orCreateItemIcon = GetOrCreateItemIcon(num2);
			if (orCreateItemIcon != null)
			{
				ItemInfo itemInfo = _1.get_Item(num2);
				orCreateItemIcon.SetActiveSafely(_1: true);
				orCreateItemIcon.SetItemInfo(itemInfo);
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
			itemIcon.SetActiveSafely(_1: false);
		}
	}

	public void SetAchievementView(ConfigDataHomeTravelAchievementInfo _1)
	{
		if (_1 == null)
		{
			m_achievementItem.SetActive(_1: false);
			return;
		}
		m_achievementItem.SetActive(_1: true);
		m_achievementItem.Inflate(_1.GetLocTitle(), _1: false);
	}
}
