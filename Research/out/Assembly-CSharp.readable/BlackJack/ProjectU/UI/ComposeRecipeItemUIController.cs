using System;
using System.Collections.Generic;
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

public class ComposeRecipeItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	private CommonItemIconUIController m_itemCtrl;

	private GameObjectPool<ComposeRecipeItemPropUIController> m_proPool = new GameObjectPool<ComposeRecipeItemPropUIController>();

	[AutoBind("./BGImages", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgImages;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelUICtrl;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./PropertyGroup/PropertyItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_propertyItem;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selImage;

	[AutoBind("./RedMarkGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMarkGroup;

	[AutoBind("./RedMarkGroup/Soul", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulRedMark;

	[AutoBind("./RedMarkGroup/EnhanctReceipt", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enhanctReceiptRedMark;

	[AutoBind("./RedMarkGroup/EnhanctReceiptNew", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enhanctReceiptNewRedMark;

	[AutoBind("./RedMarkGroup/SpecialReceipt", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_specialReceiptRedMark;

	[AutoBind("./RedMarkGroup/Weapon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weapontRedMark;

	public ComposeDisplayType DisPlayType { get; protected set; }

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public BagItem BagItem { get; protected set; }

	public bool IsInBag { get; protected set; }

	public ConfigDataRecipeInfo RecipeInfo { get; protected set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowView(BagItem p1, ComposeDisplayType p2, bool p3 = true)
	{
		BagItem = p1;
		if (p1 == null)
		{
			Debug.LogError("in ShowView, get RecipeItem Error");
			return;
		}
		DisPlayType = p2;
		IsInBag = p3;
		m_nameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
		m_levelText.SetActiveSafely(p2: true);
		if (DisPlayType != ComposeDisplayType.Soul)
		{
			if (DisPlayType == ComposeDisplayType.Enchant || DisPlayType == ComposeDisplayType.Special)
			{
				m_levelText.text = UIUtility.GetItemDesc(p1.m_itemId, p1.m_type);
				BagItem recipeItemByItemId = ComposeUtils.GetRecipeItemByItemId(p1.m_itemId);
				ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(BagItem.m_itemId);
				int num = p1.m_count;
				if (DisPlayType == ComposeDisplayType.Enchant && configDataRecipeInfo != null)
				{
					m_levelText.text = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataRecipeInfo(BagItem.m_itemId).ItemDescStrKey);
					m_itemCtrl.SetItemInfo(p1);
					if (!configDataRecipeInfo.IsComsumed)
					{
						num = 0;
					}
				}
				else
				{
					num = m_playerContext.GamePlayer._0024Sud(recipeItemByItemId.m_itemId, recipeItemByItemId.m_type);
					m_itemCtrl.SetItemInfo(recipeItemByItemId);
				}
				if (p3)
				{
					m_itemCtrl.SetItemCountStr(num.ToString(), num > 0);
				}
				else
				{
					Rarity itemRarity = UIUtility.GetItemRarity(p1.m_itemId, p1.m_type);
					string askRaraIconImg = ComposeUtils.GetAskRaraIconImg(itemRarity);
					m_itemCtrl.SetItemInfo(askRaraIconImg, itemRarity, num, num > 0);
				}
			}
			else
			{
				m_levelText.text = UIUtility.GetItemDesc(p1.m_itemId, p1.m_type);
				m_itemCtrl.SetItemInfo(p1, p3);
			}
		}
		SetBgSatate(UIUtility.GetItemRarity(p1.m_itemId, p1.m_type));
		UpdateProp();
		UpdateRedPointMark();
		SetSelect(p1: false);
	}

	private void SetBgSatate(Rarity p1)
	{
		m_bgImages.SetToUIStateExtra(p1 switch
		{
			Rarity.Rarity_N => "N", 
			Rarity.Rarity_R => "R", 
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_SSR => "SSR", 
			_ => "SSR", 
		});
	}

	private void UpdateRedPointMark()
	{
		m_redMarkGroup.SetActiveSafely(p2: false);
		m_soulRedMark.SetActiveSafely(p2: false);
		m_enhanctReceiptRedMark.SetActiveSafely(p2: false);
		m_specialReceiptRedMark.SetActiveSafely(p2: false);
		m_weapontRedMark.SetActiveSafely(p2: false);
		m_enhanctReceiptNewRedMark.SetActiveSafely(p2: false);
		if (DisPlayType == ComposeDisplayType.Soul)
		{
			m_redMarkGroup.SetActiveSafely(p2: true);
			m_soulRedMark.SetActiveSafely(p2: true);
			RefreshRedmark(m_soulRedMark);
		}
		else if (DisPlayType == ComposeDisplayType.Enchant)
		{
			m_redMarkGroup.SetActiveSafely(p2: true);
			if (!ComposeUtils.IsInComposeEnhanctReceiptIds(BagItem))
			{
				m_enhanctReceiptNewRedMark.SetActiveSafely(p2: true);
				RefreshRedmark(m_enhanctReceiptNewRedMark);
			}
			else
			{
				m_enhanctReceiptRedMark.SetActiveSafely(p2: true);
				RefreshRedmark(m_enhanctReceiptRedMark);
			}
		}
		else if (DisPlayType == ComposeDisplayType.Special)
		{
			m_redMarkGroup.SetActiveSafely(p2: true);
			m_specialReceiptRedMark.SetActiveSafely(p2: true);
			RefreshRedmark(m_specialReceiptRedMark);
		}
		else if (DisPlayType == ComposeDisplayType.Weapon)
		{
			m_redMarkGroup.SetActiveSafely(p2: true);
			m_weapontRedMark.SetActiveSafely(p2: true);
			RefreshRedmark(m_weapontRedMark);
		}
	}

	private void RefreshRedmark(GameObject p1)
	{
		RedPointComponent componentInChildren = p1.GetComponentInChildren<RedPointComponent>(includeInactive: true);
		if ((bool)componentInChildren)
		{
			componentInChildren._0024oPb(0, BagItem.m_itemId.ToString());
			componentInChildren._0024nPb();
		}
	}

	public void SetSelect(bool p1)
	{
		m_selImage.SetActiveSafely(p1);
	}

	private void UpdateProp()
	{
		m_propertyGroup.SetActiveSafely(p2: false);
		List<CommonPropertyInfo> showPropList = GetShowPropList();
		if (showPropList == null)
		{
			return;
		}
		m_propertyGroup.SetActiveSafely(p2: true);
		m_proPool.Deactive();
		foreach (CommonPropertyInfo item in showPropList)
		{
			m_proPool.Allocate().ShowView((int)item.Id, item.Value);
		}
	}

	private List<CommonPropertyInfo> GetShowPropList()
	{
		if (BagItem.m_type == ItemType.ItemType_Recipe)
		{
			if (!ConfigDataLoader.Instance.GetConfigDataRecipeInfo(BagItem.m_itemId).IsComsumed)
			{
				BagItem recipeItemByItemId = ComposeUtils.GetRecipeItemByItemId(BagItem.m_itemId);
				if (recipeItemByItemId == null)
				{
					return null;
				}
				ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(recipeItemByItemId.m_itemId);
				return null;
			}
			return null;
		}
		return null;
	}

	public void Init()
	{
		m_scrollItemCtrl = base.gameObject.GetComponent<ScrollItemBaseUIController>();
		m_scrollItemCtrl.Init(this);
		if (m_itemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
			m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
			UIUtility.SetObjRayCastFalse(m_itemCtrl.gameObject);
		}
		m_proPool.Setup(m_propertyItem, m_propertyGroup);
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}

	public void RegisterBagItemCtrlClick(Action<UIControllerBase> p1)
	{
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(p1);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propertyItem.SetActiveSafely(p2: false);
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
