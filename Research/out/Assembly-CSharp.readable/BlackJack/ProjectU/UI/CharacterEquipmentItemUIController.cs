using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipmentItemUIController : UIControllerBase
{
	public CharacterEquipInfo m_info;

	private int m_insId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_stateBtn;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_maskImage;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemStarGroup;

	public event Action<CharacterEquipmentItemUIController> EventOnEquiptIconClick;

	public void ShowInfo(ConfigDataCharacterEquipRarityInfo p1, int p2, int p3 = 6)
	{
		ShowFrame(p1: false);
		m_iconImage.sprite = AssetUtility.GetSprite(p1.Icon);
		ShowStarGroup(p1: false);
	}

	public void ShowScrollInfo(CharacterEquipInfo p1)
	{
		m_info = p1;
		ShowFrame(p1: false);
		CommonUIStateController component = m_qualityImage.GetComponent<CommonUIStateController>();
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(p1.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		if (configDataEnchantmentScrollInfo == null)
		{
			m_iconImage.SetActiveSafely(p2: false);
			if (component != null)
			{
				component.SetToUIStateExtra("N");
			}
			else
			{
				string itemFrame = UIUtility.GetItemFrame(Rarity.Rarity_N);
				m_qualityImage.sprite = AssetUtility.GetSprite(itemFrame);
			}
		}
		else
		{
			m_iconImage.SetActiveSafely(p2: true);
			m_iconImage.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			if (component != null)
			{
				string p2 = "N";
				if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_N)
				{
					p2 = "N";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_R)
				{
					p2 = "R";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SR)
				{
					p2 = "SR";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SSR)
				{
					p2 = "SSR";
				}
				component.SetToUIStateExtra(p2);
			}
			else
			{
				string itemFrame2 = UIUtility.GetItemFrame(configDataEnchantmentScrollInfo.Rarity);
				m_qualityImage.sprite = AssetUtility.GetSprite(itemFrame2);
			}
		}
		ShowStarGroup(p1: false);
	}

	public void ShowAccessoryInfo(long p1)
	{
		ShowFrame(p1: false);
		CommonUIStateController component = m_qualityImage.GetComponent<CommonUIStateController>();
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(p1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		if (configDataEnchantmentScrollInfo == null)
		{
			m_iconImage.SetActiveSafely(p2: false);
			if (component != null)
			{
				component.SetToUIStateExtra("N");
			}
			else
			{
				string itemFrame = UIUtility.GetItemFrame(Rarity.Rarity_N);
				m_qualityImage.sprite = AssetUtility.GetSprite(itemFrame);
			}
		}
		else
		{
			m_iconImage.SetActiveSafely(p2: true);
			m_iconImage.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			if (component != null)
			{
				string p2 = "N";
				if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_N)
				{
					p2 = "N";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_R)
				{
					p2 = "R";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SR)
				{
					p2 = "SR";
				}
				else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SSR)
				{
					p2 = "SSR";
				}
				component.SetToUIStateExtra(p2);
			}
			else
			{
				string itemFrame2 = UIUtility.GetItemFrame(configDataEnchantmentScrollInfo.Rarity);
				m_qualityImage.sprite = AssetUtility.GetSprite(itemFrame2);
			}
		}
		ShowStarGroup(p1: false);
	}

	public void ShowFrame(bool p1)
	{
		m_maskImage.gameObject.SetActiveSafely(p1);
	}

	public void ShowStarGroup(bool p1)
	{
		m_itemStarGroup.SetActiveSafely(p1);
	}

	private void ShowStarGroup(int p1, int p2 = 6)
	{
		m_itemStarGroup.SetActiveSafely(p2: true);
		int childCount = m_itemStarGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			CommonUIStateController componentInChildren = m_itemStarGroup.transform.GetChild(i).gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				if (i < p1)
				{
					componentInChildren.SetToUIStateExtra("Light");
				}
				else if (i < p2)
				{
					componentInChildren.SetToUIStateExtra("Empty");
				}
				else
				{
					componentInChildren.SetToUIStateExtra("Grey");
				}
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_stateBtn", OnIconItemCb);
	}

	private void OnIconItemCb(UIControllerBase p1)
	{
		if (EventOnEquiptIconClick != null)
		{
			EventOnEquiptIconClick(this);
		}
	}
}
