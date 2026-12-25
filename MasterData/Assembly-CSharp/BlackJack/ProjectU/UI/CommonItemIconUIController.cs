using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonItemIconUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public object CustomData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailStateCtrl;

	[AutoBind("./Detail/Empty", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emptyObj;

	[AutoBind("./Detail/IconState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconState;

	[AutoBind("./Detail/ItemOrSoul", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemOrSoulStateCtrl;

	[AutoBind("./Detail/SuHunDummy", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_suHunDummy;

	[AutoBind("./Detail/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconSoulImage;

	[AutoBind("./Detail/PropertyImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulCircleBgImage;

	[AutoBind("./Detail/PropertyImage/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulTagBgImage;

	[AutoBind("./Detail/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iconNumText;

	[AutoBind("./Detail/SelectImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./Detail/SelectSoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectSoulImage;

	[AutoBind("./Detail/DarkCover", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulDarkCoverImage;

	[AutoBind("./Detail/DarkCover2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_darkCoverImage;

	[AutoBind("./Detail/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./Detail/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_checkImage;

	[AutoBind("./Detail/CheckSoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_checkSoulImage;

	[AutoBind("./Detail/SoulLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulLevelGroup;

	[AutoBind("./Detail/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_soulLevelText;

	[AutoBind("./Detail/HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulheroIcon;

	[AutoBind("./Detail/SoulLockImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lockImage;

	[AutoBind("./Detail/DisCard", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_disCardImage;

	[AutoBind("./Detail/SkinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skinIcon;

	[AutoBind("./Detail/SkinIcon/SkinIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skinIconImage;

	[AutoBind("./Detail/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./Detail/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./Detail/ProfTagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_profTagImage;

	[AutoBind("./Detail/ProbabilityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_probability;

	[AutoBind("./Detail/PlusImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bonusObj;

	[AutoBind("./Detail/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	[AutoBind("./Detail/SoulArrangeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulArrangeGroup;

	[AutoBind("./Detail/SoulArrangeGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulArrangeImage;

	[AutoBind("./Detail/LimitTime", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_timeLimitState;

	[AutoBind("./Detail/ZhuanShu", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_zhuanShuTag;

	[AutoBind("./Detail/LimitTime01", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_limitTimeUIStateSmall;

	[AutoBind("./Detail/ZhuanShu01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_zhuanShuTagSmall;

	[AutoBind("./Detail/DetailButton", AutoBindAttribute.InitState.Inactive, true)]
	public ButtonEx m_detailButton;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public BagItem BagItem { get; private set; }

	public ItemType ItemType { get; private set; }

	public ConfigDataItemInfo ConfItem { get; private set; }

	public int ItemId { get; private set; }

	public int ItemCount { get; private set; }

	public static CommonItemIconUIController CreateItemIcon(Transform p1, BagItem p2, bool p3 = true, bool p4 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		if (p2 != null)
		{
			commonItemIconUIController.SetItemInfo(p2, p3);
		}
		if (p4)
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		return commonItemIconUIController;
	}

	public void SetItemInfo(BagItem p1, EquipSeparatorType p2, bool p3 = true)
	{
		BagItem = p1;
		SetItemInfoInternal(p1.m_type, p1.m_itemId, p1.m_count.ToString(), p3);
		SetItemInfoByType(p1, CharacterDetailDataType.Normal, p2);
	}

	public void SetItemInfo(BagItem p1, bool p2 = true, CharacterDetailDataType p3 = CharacterDetailDataType.Normal)
	{
		BagItem = p1;
		SetItemInfoInternal(p1.m_type, p1.m_itemId, p1.m_count.ToString(), p2);
		SetItemInfoByType(p1, p3);
	}

	public void SetItemInfo(ItemInfo p1, bool p2 = true)
	{
		SetItemInfoInternal(p1.ItemType, p1.ItemId, p1.Count.ToString(), p2);
	}

	public void SetItemInfo(ConfigDataItemInfo p1)
	{
		SetItemInfoInternal(p1.ItemType, p1.ID, string.Empty, p4: false);
	}

	public void SetItemInfo(ItemType p1, int p2, string p3 = "", bool p4 = true)
	{
		SetItemInfoInternal(p1, p2, p3, p4);
	}

	public void SetItemInfo(string p1, Rarity p2, int p3, bool p4 = true)
	{
		SetSpecialItemInfo(p1, p2, p3, p4);
	}

	public void SetInsertHero(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		m_soulheroIcon.SetActiveSafely(configDataCharacterInfo != null);
		if (configDataCharacterInfo != null)
		{
			m_soulheroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().CircleHead);
		}
	}

	public void ShowListUpState(bool p1)
	{
		m_detailStateCtrl.SetToUIStateExtra(p1 ? "ListUp" : "ListDown");
	}

	public void ShowNorState()
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
	}

	public void ShowLockState()
	{
		m_stateCtrl.SetToUIStateExtra("Lock");
	}

	public void ShowGreyState()
	{
		m_stateCtrl.SetToUIStateExtra("Dark");
	}

	public void ShowUnknownState()
	{
		m_stateCtrl.SetToUIStateExtra("Unknown");
	}

	public void ShowTakenState()
	{
		m_stateCtrl.SetToUIStateExtra("Taken");
	}

	public void ShowCompleteState()
	{
		m_stateCtrl.SetToUIStateExtra("Complete");
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void SetEnableItemClick(bool p1)
	{
		Button component = GetComponent<Button>();
		if (component != null)
		{
			component.enabled = p1;
		}
	}

	public void RegisterDefaultItemClick()
	{
		Init();
		RegisterItemClickEvent(OnDefaultItemIconClickEvent);
	}

	public void SetItemCountStr(string p1, bool p2 = true)
	{
		m_iconNumText.text = p1;
		m_iconNumText.gameObject.SetActiveSafely(p2);
	}

	private void SetSpecialItemInfo(string p1, Rarity p2, int p3, bool p4 = true)
	{
		m_iconNumText.text = p3.ToString();
		m_iconNumText.gameObject.SetActiveSafely(p4);
		m_qualityImage.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(p2));
		m_qualityImage.SetActiveSafely(p2: true);
		m_iconImage.sprite = AssetUtility.GetSprite(p1);
		m_iconImage.SetActiveSafely(p2: true);
		m_emptyObj.SetActiveSafely(p2: false);
		m_stateCtrl.SetToUIStateExtra("Normal");
		ShowFrame(p1: false);
		m_arrowImage.SetActiveSafely(p2: false);
		m_soulheroIcon.SetActiveSafely(p2: false);
		m_soulLevelGroup.SetActiveSafely(p2: false);
		m_soulArrangeGroup.SetActiveSafely(p2: false);
	}

	private void SetItemInfoInternal(ItemType p1, int p2, string p3, bool p4)
	{
		ItemType = p1;
		ItemId = p2;
		int result = 0;
		int.TryParse(p3, out result);
		bool flag = result == -1;
		p4 = !flag && p4;
		ItemCount = result;
		ConfItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		m_iconNumText.text = (p4 ? p3 : string.Empty);
		m_iconNumText.gameObject.SetActiveSafely(p4);
		m_stateCtrl.SetToUIStateExtra("Normal", p2: true);
		InintDefaultInfo();
		m_qualityImage.SetActiveSafely(p2: true);
		m_iconImage.SetActiveSafely(p2: true);
		UIUtility.SetItemRarityIcon(m_qualityImage, p2, p1);
		UIUtility.SetItemIcon(m_iconImage, p2, p1);
		if (flag)
		{
			m_probability.SetActiveSafely(p2: true);
		}
		if (ConfItem != null && !string.IsNullOrEmpty(ConfItem.SpecialTagIcon))
		{
			m_profTagImage.SetActiveSafely(p2: true);
			m_profTagImage.sprite = AssetUtility.GetSprite(ConfItem.SpecialTagIcon);
			m_profTagImage.SetNativeSize();
		}
		m_itemOrSoulStateCtrl.SetToUIStateExtra((p1 == ItemType.ItemType_Soul) ? "Soul" : "Normal", p2: true);
		switch (p1)
		{
		case ItemType.ItemType_Soul:
			UIUtility.SetItemIcon(m_iconSoulImage, p2, p1);
			m_qualityImage.SetActiveSafely(p2: false);
			m_bgImage.SetActiveSafely(p2: false);
			switch (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p2)?.SoulType ?? SoulStoneType.SoulStoneType_None)
			{
			case SoulStoneType.SoulStoneType_Desolate:
				m_propState.SetToUIStateExtra("Huang");
				break;
			case SoulStoneType.SoulStoneType_Heaven:
				m_propState.SetToUIStateExtra("Tian");
				break;
			case SoulStoneType.SoulStoneType_Earth:
				m_propState.SetToUIStateExtra("Di");
				break;
			case SoulStoneType.SoulStoneType_Random:
				m_propState.SetToUIStateExtra("Random");
				break;
			case SoulStoneType.SoulStoneType_None:
				m_propState.SetActiveSafely(p2: false);
				break;
			}
			m_soulCircleBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulCircleBg(p2));
			m_soulTagBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulTagBg(p2));
			break;
		case ItemType.ItemType_CharacterSkin:
			m_skinIcon.SetActiveSafely(p2: true);
			m_iconImage.SetActiveSafely(p2: false);
			UIUtility.SetItemIcon(m_skinIconImage, p2, p1);
			break;
		}
		m_zhuanShuTag.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(p2, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(p2, out var _, out var p7))
		{
			m_timeLimitState.SetActiveSafely(p2: true);
			m_timeLimitState.SetToUIStateExtra(p7);
		}
		else
		{
			m_timeLimitState.SetActiveSafely(p2: false);
		}
		ShowDetailBtn(p1: false);
	}

	private void SetItemInfoByType(BagItem p1, CharacterDetailDataType p2, EquipSeparatorType p3 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		SetLock(p1.IsLocked);
		_ = GameManager.Instance.PlayerContext;
		if (p1.m_type == ItemType.ItemType_Soul)
		{
			if (p1 is SoulItemInfo soulItemInfo)
			{
				int num = 0;
				num = ((p3 != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024OWd(p3, soulItemInfo.InstanceId) : CustomizedCharacterUIUtility.GetSoulInlaidCharId(p2, soulItemInfo.InstanceId));
				m_soulheroIcon.SetActiveSafely(p2: false);
				if (num != 0)
				{
					m_stateCtrl.SetToUIStateExtra("SoulEquiped", p2: true);
					m_soulheroIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(num));
					m_soulheroIcon.SetActiveSafely(p2: true);
				}
				m_soulLevelGroup.SetActiveSafely(soulItemInfo.Level > 0);
				m_soulLevelText.text = soulItemInfo.Level.ToString();
				m_disCardImage.SetActiveSafely(soulItemInfo.PreDiscard);
				UpdateSoulLabel(soulItemInfo);
			}
		}
		else if (p1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_soulheroIcon.SetActiveSafely(p2: false);
			int num2 = 0;
			num2 = ((p3 != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024pWd(p3, p1.InstanceId) : CustomizedCharacterUIUtility.GetScrollInlaidCharId(p2, p1.InstanceId));
			if (num2 > 0)
			{
				m_stateCtrl.SetToUIStateExtra("SoulEquiped", p2: true);
				m_soulheroIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(num2));
				m_soulheroIcon.SetActiveSafely(p2: true);
				m_qualityImage.SetActiveSafely(p2: true);
			}
		}
	}

	public void UpdateSoulLabel(SoulItemInfo p1, bool p2 = true)
	{
		m_soulArrangeGroup.SetActiveSafely(p2: false);
		if (p2 && p1.Label > 0)
		{
			m_soulArrangeGroup.SetActiveSafely(p2: true);
			ConfigDataSoulStoneLabelInfo configDataSoulStoneLabelInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneLabelInfo(p1.Label);
			if (configDataSoulStoneLabelInfo != null)
			{
				m_soulArrangeImage.sprite = AssetUtility.GetSprite(configDataSoulStoneLabelInfo.NormalImg);
			}
		}
	}

	public void ShowFrame(bool p1)
	{
		if (p1)
		{
			m_selectImage.SetActiveSafely(ItemType != ItemType.ItemType_Soul);
			m_selectSoulImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
		}
		else
		{
			m_selectImage.SetActiveSafely(p2: false);
			m_selectSoulImage.SetActiveSafely(p2: false);
		}
	}

	public void ShowCheckFrame(bool p1)
	{
		if (p1)
		{
			m_checkImage.SetActiveSafely(ItemType != ItemType.ItemType_Soul);
			m_checkSoulImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
		}
		else
		{
			m_checkImage.SetActiveSafely(p2: false);
			m_checkSoulImage.SetActiveSafely(p2: false);
		}
	}

	public void SetDark(bool p1)
	{
		if (p1)
		{
			if (ItemType != ItemType.ItemType_Soul)
			{
				m_iconState.SetToUIStateExtra("Gray");
				m_soulDarkCoverImage.SetActiveSafely(p2: false);
			}
			else
			{
				m_darkCoverImage.SetActiveSafely(p2: false);
				m_soulDarkCoverImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
			}
		}
		else
		{
			m_iconState.SetToUIStateExtra("Normal");
			m_darkCoverImage.SetActiveSafely(p2: false);
			m_soulDarkCoverImage.SetActiveSafely(p2: false);
		}
	}

	public void SetLock(bool p1)
	{
		m_lockImage.SetActiveSafely(p1);
	}

	public void SetDiscard(bool p1)
	{
		m_disCardImage.SetActiveSafely(p1);
	}

	public void SetSoulLevelGroup(bool p1)
	{
		m_soulLevelGroup.SetActiveSafely(p1);
	}

	public void ShowRedPoint(bool p1)
	{
		m_redMark.SetActiveSafely(p1);
	}

	public void ShowBonusMark(bool p1)
	{
		if (p1)
		{
			m_probability.SetActiveSafely(p2: false);
		}
		m_bonusObj.SetActiveSafely(p1);
	}

	public void SetNoItemInfo()
	{
		BagItem = null;
		ItemId = 0;
		ItemType = ItemType.ItemType_Unknow;
		gameObject.SetActiveSafely(p2: true);
		InintDefaultInfo();
		m_iconNumText.gameObject.SetActiveSafely(p2: false);
		m_stateCtrl.SetToUIStateExtra("None");
		m_emptyObj.SetActiveSafely(p2: true);
		m_disCardImage.SetActiveSafely(p2: false);
		m_zhuanShuTag.SetActiveSafely(p2: false);
		m_timeLimitState.SetActiveSafely(p2: false);
		m_zhuanShuTagSmall.SetActiveSafely(p2: false);
		m_limitTimeUIStateSmall.SetActiveSafely(p2: false);
	}

	private void InintDefaultInfo()
	{
		m_bgImage.SetActiveSafely(p2: true);
		ShowFrame(p1: false);
		SetDark(p1: false);
		SetLock(p1: false);
		ShowCheckFrame(p1: false);
		ShowRedPoint(p1: false);
		m_emptyObj.SetActiveSafely(p2: false);
		m_skinIcon.SetActiveSafely(p2: false);
		m_iconSoulImage.SetActiveSafely(p2: false);
		m_soulLevelGroup.SetActiveSafely(p2: false);
		m_soulheroIcon.SetActiveSafely(p2: false);
		m_propState.SetActiveSafely(p2: false);
		m_arrowImage.SetActiveSafely(p2: false);
		m_profTagImage.SetActiveSafely(p2: false);
		m_probability.SetActiveSafely(p2: false);
		m_disCardImage.SetActiveSafely(p2: false);
		m_soulArrangeGroup.SetActiveSafely(p2: false);
		m_suHunDummy.SetActiveSafely(p2: false);
	}

	public void SetNoItemState(bool p1)
	{
		m_emptyObj.SetToUIStateExtra(p1 ? "Light" : "Dark");
	}

	public void SetUpImage(bool p1)
	{
		m_arrowImage.SetActiveSafely(p1);
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = p1;
	}

	public void RegisterItemLongClickStart(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = p1;
		m_scrollItemCtrl.EnableLongClick();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void OnDefaultItemIconClickEvent(UIControllerBase p1)
	{
		if (ItemId == 0 || ItemType == ItemType.ItemType_Unknow)
		{
			Debug.LogWarning("in OnDefaultItemIconClickEvent , item id is null !");
			return;
		}
		CommonItemIconUIController bagCtrl = p1 as CommonItemIconUIController;
		ShowDefaultItemClickDesc(ItemType, ItemId, p1.gameObject, (bagCtrl != null) ? bagCtrl.BagItem : null, () =>
		{
			if (!(bagCtrl == null))
			{
				BagItem bagItem = bagCtrl.BagItem;
				if (bagItem != null && ItemType == ItemType.ItemType_Soul && bagItem is SoulItemInfo soulItemInfo)
				{
					SetLock(soulItemInfo.IsLocked);
					SetDiscard(soulItemInfo.PreDiscard);
				}
			}
		});
	}

	public static void ShowDefaultItemClickDesc(ItemType p1, int p2, GameObject p3, BagItem p4 = null, Action p5 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		switch (p1)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = null;
			if (p4 != null && p4.InstanceId > 0)
			{
				soulItemInfo = p4 as SoulItemInfo;
				if (p4 is RewardSoulItemInfo)
				{
					soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<SoulItemInfo>(p4.InstanceId);
				}
			}
			if (soulItemInfo == null && SoulUIUtil.IsFixSoul(p2))
			{
				CommonUITask.Instance.ShowItemDescView(p1, p2, p3);
				return;
			}
			soulItemInfo = soulItemInfo ?? new SoulItemInfo(p1, p2, 0L);
			SoulStoneDesTask.StartTask(soulItemInfo, p3, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode).OnCloseUI = (PointerEventData pointerEventData) =>
			{
				if (p5 != null)
				{
					p5();
				}
			};
			return;
		}
		case ItemType.ItemType_CharacterSkin:
			if (configDataItemInfo != null && configDataItemInfo.FunParams.Count > 0 && ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0)) != null)
			{
				CharacterSkinUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0)), null, null, CharacterSkinShowMode.SkinShow);
			}
			else
			{
				CommonUITask.Instance.ShowItemDescView(p1, p2, p3);
			}
			return;
		case ItemType.ItemType_Item:
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfSkinBox)
			{
				BagSkinGiftUITask.StartUITask(p1, p2, BagSkinGiftUITask.BagSkinGiftShowMode.Tip);
				return;
			}
			break;
		}
		if (configDataItemInfo.BoxInfo > 0)
		{
			BagBoxInfoUITask.StartTask(configDataItemInfo);
		}
		else
		{
			CommonUITask.Instance.ShowItemDescView(p1, p2, p3);
		}
	}

	public void SetSmall()
	{
		m_zhuanShuTag.SetActiveSafely(p2: false);
		m_timeLimitState.SetActiveSafely(p2: false);
		m_zhuanShuTagSmall.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(ItemId, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(ItemId, out var _, out var p3))
		{
			m_limitTimeUIStateSmall.SetActiveSafely(p2: true);
			m_limitTimeUIStateSmall.SetToUIStateExtra(p3);
		}
		else
		{
			m_limitTimeUIStateSmall.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if ((bool)m_detailButton)
		{
			m_detailButton.OnClick.AddListener(OnDetailBtnClick);
		}
	}

	public void ShowDetailBtn(bool p1)
	{
		if (ItemType != ItemType.ItemType_KillEffectSkin)
		{
			m_detailButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_detailButton.SetActiveSafely(p1);
		}
	}

	private void OnDetailBtnClick()
	{
		switch (ItemType)
		{
		case ItemType.ItemType_KillEffectSkin:
		{
			if (ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(ItemId, out var p))
			{
				CommonUITask.Instance.HideItemDescView();
				CharacterSkinUITask.StartTaskForKillEffectPreview(p, null);
			}
			break;
		}
		case ItemType.ItemType_SkillEffect:
			if (ConfItem.FunParams.Count > 0)
			{
				CommonUITask.Instance.HideItemDescView();
				CharacterSkinUITask.StartTaskForBattleEffectPreview(ConfItem.FunParams.get_Item(0), null);
			}
			break;
		}
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
