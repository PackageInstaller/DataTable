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

	public void ShowView(BagItem _1, ComposeDisplayType _1, bool _1 = true)
	{
		BagItem = _1;
		if (_1 == null)
		{
			Debug.LogError("in ShowView, get RecipeItem Error");
			return;
		}
		DisPlayType = _1;
		IsInBag = _1;
		m_nameText.text = UIUtility.GetItemName(_1.m_itemId, _1.m_type);
		m_levelText.SetActiveSafely(_1: true);
		if (DisPlayType != ComposeDisplayType.Soul)
		{
			if (DisPlayType == ComposeDisplayType.Enchant || DisPlayType == ComposeDisplayType.Special)
			{
				m_levelText.text = UIUtility.GetItemDesc(_1.m_itemId, _1.m_type);
				BagItem recipeItemByItemId = ComposeUtils.GetRecipeItemByItemId(_1.m_itemId);
				ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(BagItem.m_itemId);
				int num = _1.m_count;
				if (DisPlayType == ComposeDisplayType.Enchant && configDataRecipeInfo != null)
				{
					m_levelText.text = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataRecipeInfo(BagItem.m_itemId).ItemDescStrKey);
					m_itemCtrl.SetItemInfo(_1);
					if (!configDataRecipeInfo.IsComsumed)
					{
						num = 0;
					}
				}
				else
				{
					num = m_playerContext.GamePlayer._0024MOd(recipeItemByItemId.m_itemId, recipeItemByItemId.m_type);
					m_itemCtrl.SetItemInfo(recipeItemByItemId);
				}
				if (_1)
				{
					m_itemCtrl.SetItemCountStr(num.ToString(), num > 0);
				}
				else
				{
					Rarity itemRarity = UIUtility.GetItemRarity(_1.m_itemId, _1.m_type);
					string askRaraIconImg = ComposeUtils.GetAskRaraIconImg(itemRarity);
					m_itemCtrl.SetItemInfo(askRaraIconImg, itemRarity, num, num > 0);
				}
			}
			else
			{
				m_levelText.text = UIUtility.GetItemDesc(_1.m_itemId, _1.m_type);
				m_itemCtrl.SetItemInfo(_1, _1);
			}
		}
		SetBgSatate(UIUtility.GetItemRarity(_1.m_itemId, _1.m_type));
		UpdateProp();
		UpdateRedPointMark();
		SetSelect(_1: false);
	}

	private void SetBgSatate(Rarity _1)
	{
		m_bgImages.SetToUIStateExtra(_1 switch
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
		m_redMarkGroup.SetActiveSafely(_1: false);
		m_soulRedMark.SetActiveSafely(_1: false);
		m_enhanctReceiptRedMark.SetActiveSafely(_1: false);
		m_specialReceiptRedMark.SetActiveSafely(_1: false);
		m_weapontRedMark.SetActiveSafely(_1: false);
		m_enhanctReceiptNewRedMark.SetActiveSafely(_1: false);
		if (DisPlayType == ComposeDisplayType.Soul)
		{
			m_redMarkGroup.SetActiveSafely(_1: true);
			m_soulRedMark.SetActiveSafely(_1: true);
			RefreshRedmark(m_soulRedMark);
		}
		else if (DisPlayType == ComposeDisplayType.Enchant)
		{
			m_redMarkGroup.SetActiveSafely(_1: true);
			if (!ComposeUtils.IsInComposeEnhanctReceiptIds(BagItem))
			{
				m_enhanctReceiptNewRedMark.SetActiveSafely(_1: true);
				RefreshRedmark(m_enhanctReceiptNewRedMark);
			}
			else
			{
				m_enhanctReceiptRedMark.SetActiveSafely(_1: true);
				RefreshRedmark(m_enhanctReceiptRedMark);
			}
		}
		else if (DisPlayType == ComposeDisplayType.Special)
		{
			m_redMarkGroup.SetActiveSafely(_1: true);
			m_specialReceiptRedMark.SetActiveSafely(_1: true);
			RefreshRedmark(m_specialReceiptRedMark);
		}
		else if (DisPlayType == ComposeDisplayType.Weapon)
		{
			m_redMarkGroup.SetActiveSafely(_1: true);
			m_weapontRedMark.SetActiveSafely(_1: true);
			RefreshRedmark(m_weapontRedMark);
		}
	}

	private void RefreshRedmark(GameObject _1)
	{
		RedPointComponent componentInChildren = _1.GetComponentInChildren<RedPointComponent>(includeInactive: true);
		if ((bool)componentInChildren)
		{
			componentInChildren._0024dpb(0, BagItem.m_itemId.ToString());
			componentInChildren._0024cpb();
		}
	}

	public void SetSelect(bool _1)
	{
		m_selImage.SetActiveSafely(_1);
	}

	private void UpdateProp()
	{
		m_propertyGroup.SetActiveSafely(_1: false);
		List<CommonPropertyInfo> showPropList = GetShowPropList();
		if (showPropList == null)
		{
			return;
		}
		m_propertyGroup.SetActiveSafely(_1: true);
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

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterBagItemCtrlClick(Action<UIControllerBase> _1)
	{
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(_1);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propertyItem.SetActiveSafely(_1: false);
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
