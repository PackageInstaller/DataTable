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

	public static CommonItemIconUIController CreateItemIcon(Transform _1, BagItem _1, bool _1 = true, bool _1 = false)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		if (_1 != null)
		{
			commonItemIconUIController.SetItemInfo(_1, _1);
		}
		if (_1)
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		return commonItemIconUIController;
	}

	public void SetItemInfo(BagItem _1, EquipSeparatorType _1, bool _1 = true)
	{
		BagItem = _1;
		SetItemInfoInternal(_1.m_type, _1.m_itemId, _1.m_count.ToString(), _1);
		SetItemInfoByType(_1, CharacterDetailDataType.Normal, _1);
	}

	public void SetItemInfo(BagItem _1, bool _1 = true, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		BagItem = _1;
		SetItemInfoInternal(_1.m_type, _1.m_itemId, _1.m_count.ToString(), _1);
		SetItemInfoByType(_1, _1);
	}

	public void SetItemInfo(ItemInfo _1, bool _1 = true)
	{
		SetItemInfoInternal(_1.ItemType, _1.ItemId, _1.Count.ToString(), _1);
	}

	public void SetItemInfo(ConfigDataItemInfo _1)
	{
		SetItemInfoInternal(_1.ItemType, _1.ID, string.Empty, _1: false);
	}

	public void SetItemInfo(ItemType _1, int _1, string _1 = "", bool _1 = true)
	{
		SetItemInfoInternal(_1, _1, _1, _1);
	}

	public void SetItemInfo(string _1, Rarity _1, int _1, bool _1 = true)
	{
		SetSpecialItemInfo(_1, _1, _1, _1);
	}

	public void SetInsertHero(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		m_soulheroIcon.SetActiveSafely(configDataCharacterInfo != null);
		if (configDataCharacterInfo != null)
		{
			m_soulheroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().CircleHead);
		}
	}

	public void ShowListUpState(bool _1)
	{
		m_detailStateCtrl.SetToUIStateExtra(_1 ? "ListUp" : "ListDown");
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

	public void SetEnableItemClick(bool _1)
	{
		Button component = GetComponent<Button>();
		if (component != null)
		{
			component.enabled = _1;
		}
	}

	public void RegisterDefaultItemClick()
	{
		Init();
		RegisterItemClickEvent(OnDefaultItemIconClickEvent);
	}

	public void SetItemCountStr(string _1, bool _1 = true)
	{
		m_iconNumText.text = _1;
		m_iconNumText.gameObject.SetActiveSafely(_1);
	}

	private void SetSpecialItemInfo(string _1, Rarity _1, int _1, bool _1 = true)
	{
		m_iconNumText.text = _1.ToString();
		m_iconNumText.gameObject.SetActiveSafely(_1);
		m_qualityImage.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(_1));
		m_qualityImage.SetActiveSafely(_1: true);
		m_iconImage.sprite = AssetUtility.GetSprite(_1);
		m_iconImage.SetActiveSafely(_1: true);
		m_emptyObj.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra("Normal");
		ShowFrame(_1: false);
		m_arrowImage.SetActiveSafely(_1: false);
		m_soulheroIcon.SetActiveSafely(_1: false);
		m_soulLevelGroup.SetActiveSafely(_1: false);
		m_soulArrangeGroup.SetActiveSafely(_1: false);
	}

	private void SetItemInfoInternal(ItemType _1, int _1, string _1, bool _1)
	{
		ItemType = _1;
		ItemId = _1;
		int result = 0;
		int.TryParse(_1, out result);
		bool flag = result == -1;
		_1 = !flag && _1;
		ItemCount = result;
		ConfItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		m_iconNumText.text = (_1 ? _1 : string.Empty);
		m_iconNumText.gameObject.SetActiveSafely(_1);
		m_stateCtrl.SetToUIStateExtra("Normal", true);
		InintDefaultInfo();
		m_qualityImage.SetActiveSafely(_1: true);
		m_iconImage.SetActiveSafely(_1: true);
		UIUtility.SetItemRarityIcon(m_qualityImage, _1, _1);
		UIUtility.SetItemIcon(m_iconImage, _1, _1);
		if (flag)
		{
			m_probability.SetActiveSafely(_1: true);
		}
		if (ConfItem != null && !string.IsNullOrEmpty(ConfItem.SpecialTagIcon))
		{
			m_profTagImage.SetActiveSafely(_1: true);
			m_profTagImage.sprite = AssetUtility.GetSprite(ConfItem.SpecialTagIcon);
			m_profTagImage.SetNativeSize();
		}
		m_itemOrSoulStateCtrl.SetToUIStateExtra((_1 == ItemType.ItemType_Soul) ? "Soul" : "Normal", true);
		switch (_1)
		{
		case ItemType.ItemType_Soul:
			UIUtility.SetItemIcon(m_iconSoulImage, _1, _1);
			m_qualityImage.SetActiveSafely(_1: false);
			m_bgImage.SetActiveSafely(_1: false);
			switch (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1)?.SoulType ?? SoulStoneType.SoulStoneType_None)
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
				m_propState.SetActiveSafely(_1: false);
				break;
			}
			m_soulCircleBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulCircleBg(_1));
			m_soulTagBgImage.sprite = AssetUtility.GetSprite(SoulUIUtil.GetSoulTagBg(_1));
			break;
		case ItemType.ItemType_CharacterSkin:
			m_skinIcon.SetActiveSafely(_1: true);
			m_iconImage.SetActiveSafely(_1: false);
			UIUtility.SetItemIcon(m_skinIconImage, _1, _1);
			break;
		}
		m_zhuanShuTag.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(_1, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(_1, out var _, out var _4))
		{
			m_timeLimitState.SetActiveSafely(_1: true);
			m_timeLimitState.SetToUIStateExtra(_4);
		}
		else
		{
			m_timeLimitState.SetActiveSafely(_1: false);
		}
		ShowDetailBtn(_1: false);
	}

	private void SetItemInfoByType(BagItem _1, CharacterDetailDataType _1, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		SetLock(_1.IsLocked);
		_ = GameManager.Instance.PlayerContext;
		if (_1.m_type == ItemType.ItemType_Soul)
		{
			if (_1 is SoulItemInfo soulItemInfo)
			{
				int num = 0;
				num = ((_1 != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024Ird(_1, soulItemInfo.InstanceId) : CustomizedCharacterUIUtility.GetSoulInlaidCharId(_1, soulItemInfo.InstanceId));
				m_soulheroIcon.SetActiveSafely(_1: false);
				if (num != 0)
				{
					m_stateCtrl.SetToUIStateExtra("SoulEquiped", true);
					m_soulheroIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(num));
					m_soulheroIcon.SetActiveSafely(_1: true);
				}
				m_soulLevelGroup.SetActiveSafely(soulItemInfo.Level > 0);
				m_soulLevelText.text = soulItemInfo.Level.ToString();
				m_disCardImage.SetActiveSafely(soulItemInfo.PreDiscard);
				UpdateSoulLabel(soulItemInfo);
			}
		}
		else if (_1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_soulheroIcon.SetActiveSafely(_1: false);
			int num2 = 0;
			num2 = ((_1 != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024jrd(_1, _1.InstanceId) : CustomizedCharacterUIUtility.GetScrollInlaidCharId(_1, _1.InstanceId));
			if (num2 > 0)
			{
				m_stateCtrl.SetToUIStateExtra("SoulEquiped", true);
				m_soulheroIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(num2));
				m_soulheroIcon.SetActiveSafely(_1: true);
				m_qualityImage.SetActiveSafely(_1: true);
			}
		}
	}

	public void UpdateSoulLabel(SoulItemInfo _1, bool _1 = true)
	{
		m_soulArrangeGroup.SetActiveSafely(_1: false);
		if (_1 && _1.Label > 0)
		{
			m_soulArrangeGroup.SetActiveSafely(_1: true);
			ConfigDataSoulStoneLabelInfo configDataSoulStoneLabelInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneLabelInfo(_1.Label);
			if (configDataSoulStoneLabelInfo != null)
			{
				m_soulArrangeImage.sprite = AssetUtility.GetSprite(configDataSoulStoneLabelInfo.NormalImg);
			}
		}
	}

	public void ShowFrame(bool _1)
	{
		if (_1)
		{
			m_selectImage.SetActiveSafely(ItemType != ItemType.ItemType_Soul);
			m_selectSoulImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
		}
		else
		{
			m_selectImage.SetActiveSafely(_1: false);
			m_selectSoulImage.SetActiveSafely(_1: false);
		}
	}

	public void ShowCheckFrame(bool _1)
	{
		if (_1)
		{
			m_checkImage.SetActiveSafely(ItemType != ItemType.ItemType_Soul);
			m_checkSoulImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
		}
		else
		{
			m_checkImage.SetActiveSafely(_1: false);
			m_checkSoulImage.SetActiveSafely(_1: false);
		}
	}

	public void SetDark(bool _1)
	{
		if (_1)
		{
			if (ItemType != ItemType.ItemType_Soul)
			{
				m_iconState.SetToUIStateExtra("Gray");
				m_soulDarkCoverImage.SetActiveSafely(_1: false);
			}
			else
			{
				m_darkCoverImage.SetActiveSafely(_1: false);
				m_soulDarkCoverImage.SetActiveSafely(ItemType == ItemType.ItemType_Soul);
			}
		}
		else
		{
			m_iconState.SetToUIStateExtra("Normal");
			m_darkCoverImage.SetActiveSafely(_1: false);
			m_soulDarkCoverImage.SetActiveSafely(_1: false);
		}
	}

	public void SetLock(bool _1)
	{
		m_lockImage.SetActiveSafely(_1);
	}

	public void SetDiscard(bool _1)
	{
		m_disCardImage.SetActiveSafely(_1);
	}

	public void SetSoulLevelGroup(bool _1)
	{
		m_soulLevelGroup.SetActiveSafely(_1);
	}

	public void ShowRedPoint(bool _1)
	{
		m_redMark.SetActiveSafely(_1);
	}

	public void ShowBonusMark(bool _1)
	{
		if (_1)
		{
			m_probability.SetActiveSafely(_1: false);
		}
		m_bonusObj.SetActiveSafely(_1);
	}

	public void SetNoItemInfo()
	{
		BagItem = null;
		ItemId = 0;
		ItemType = ItemType.ItemType_Unknow;
		gameObject.SetActiveSafely(_1: true);
		InintDefaultInfo();
		m_iconNumText.gameObject.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra("None");
		m_emptyObj.SetActiveSafely(_1: true);
		m_disCardImage.SetActiveSafely(_1: false);
		m_zhuanShuTag.SetActiveSafely(_1: false);
		m_timeLimitState.SetActiveSafely(_1: false);
		m_zhuanShuTagSmall.SetActiveSafely(_1: false);
		m_limitTimeUIStateSmall.SetActiveSafely(_1: false);
	}

	private void InintDefaultInfo()
	{
		m_bgImage.SetActiveSafely(_1: true);
		ShowFrame(_1: false);
		SetDark(_1: false);
		SetLock(_1: false);
		ShowCheckFrame(_1: false);
		ShowRedPoint(_1: false);
		m_emptyObj.SetActiveSafely(_1: false);
		m_skinIcon.SetActiveSafely(_1: false);
		m_iconSoulImage.SetActiveSafely(_1: false);
		m_soulLevelGroup.SetActiveSafely(_1: false);
		m_soulheroIcon.SetActiveSafely(_1: false);
		m_propState.SetActiveSafely(_1: false);
		m_arrowImage.SetActiveSafely(_1: false);
		m_profTagImage.SetActiveSafely(_1: false);
		m_probability.SetActiveSafely(_1: false);
		m_disCardImage.SetActiveSafely(_1: false);
		m_soulArrangeGroup.SetActiveSafely(_1: false);
		m_suHunDummy.SetActiveSafely(_1: false);
	}

	public void SetNoItemState(bool _1)
	{
		m_emptyObj.SetToUIStateExtra(_1 ? "Light" : "Dark");
	}

	public void SetUpImage(bool _1)
	{
		m_arrowImage.SetActiveSafely(_1);
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = _1;
	}

	public void RegisterItemLongClickStart(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = _1;
		m_scrollItemCtrl.EnableLongClick();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void OnDefaultItemIconClickEvent(UIControllerBase _1)
	{
		if (ItemId == 0 || ItemType == ItemType.ItemType_Unknow)
		{
			Debug.LogWarning("in OnDefaultItemIconClickEvent , item id is null !");
			return;
		}
		CommonItemIconUIController bagCtrl = _1 as CommonItemIconUIController;
		ShowDefaultItemClickDesc(ItemType, ItemId, _1.gameObject, (bagCtrl != null) ? bagCtrl.BagItem : null, () =>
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

	public static void ShowDefaultItemClickDesc(ItemType _1, int _1, GameObject _1, BagItem _1 = null, Action _1 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		switch (_1)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = null;
			if (_1 != null && _1.InstanceId > 0)
			{
				soulItemInfo = _1 as SoulItemInfo;
				if (_1 is RewardSoulItemInfo)
				{
					soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<SoulItemInfo>(_1.InstanceId);
				}
			}
			if (soulItemInfo == null && SoulUIUtil.IsFixSoul(_1))
			{
				CommonUITask.Instance.ShowItemDescView(_1, _1, _1);
				return;
			}
			soulItemInfo = soulItemInfo ?? new SoulItemInfo(_1, _1, 0L);
			SoulStoneDesTask.StartTask(soulItemInfo, _1, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode).OnCloseUI = delegate
			{
				if (_1 != null)
				{
					_1();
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
				CommonUITask.Instance.ShowItemDescView(_1, _1, _1);
			}
			return;
		case ItemType.ItemType_Item:
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfSkinBox)
			{
				BagSkinGiftUITask.StartUITask(_1, _1, BagSkinGiftUITask.BagSkinGiftShowMode.Tip);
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
			CommonUITask.Instance.ShowItemDescView(_1, _1, _1);
		}
	}

	public void SetSmall()
	{
		m_zhuanShuTag.SetActiveSafely(_1: false);
		m_timeLimitState.SetActiveSafely(_1: false);
		m_zhuanShuTagSmall.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(ItemId, out var _));
		if (SpecificMaterialUtility.IsTimeLimitItem(ItemId, out var _, out var _3))
		{
			m_limitTimeUIStateSmall.SetActiveSafely(_1: true);
			m_limitTimeUIStateSmall.SetToUIStateExtra(_3);
		}
		else
		{
			m_limitTimeUIStateSmall.SetActiveSafely(_1: false);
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

	public void ShowDetailBtn(bool _1)
	{
		if (ItemType != ItemType.ItemType_KillEffectSkin)
		{
			m_detailButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_detailButton.SetActiveSafely(_1);
		}
	}

	private void OnDetailBtnClick()
	{
		switch (ItemType)
		{
		case ItemType.ItemType_KillEffectSkin:
		{
			if (ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(ItemId, out var ))
			{
				CommonUITask.Instance.HideItemDescView();
				CharacterSkinUITask.StartTaskForKillEffectPreview(, null);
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
