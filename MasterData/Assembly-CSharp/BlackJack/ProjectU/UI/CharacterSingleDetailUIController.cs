using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSingleDetailUIController : UIControllerBase
{
	private CharSimpleInfo m_charInfo;

	private Dictionary<CharacterShowSwitchType, bool> m_showState;

	private bool m_isShowChg;

	private GameObject m_namePrefabObj;

	private GameObjectPool<CharacterSkillItemUIController> m_skillPool = new GameObjectPool<CharacterSkillItemUIController>();

	private List<CharacterSinlgeSoulItemUIController> m_soulIconLst = new List<CharacterSinlgeSoulItemUIController>();

	private List<CharacterSingleEnhantUIController> m_enhantLst = new List<CharacterSingleEnhantUIController>();

	private EnchantingDescUIController m_enchantingDescUICtrl;

	private CommonSkillDescUIControllder m_skillDescCtrl;

	private GodDemonHunLianSimpleUIController m_hunlianCtrl;

	private List<CharacterSingleStarCryItemUIController> m_starCryItemPool = new List<CharacterSingleStarCryItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/HeroInfoPanel/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/StarBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBGGroup;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qaulityImage;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameDummy;

	[AutoBind("./Detail/PropertyPanel/InfoGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Detail/PropertyPanel/InfoGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/PropertyPanel/PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_powerText;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_enchantment;

	[AutoBind("./Detail/EnchantingDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enchantingDescDummy;

	[AutoBind("./Detail/SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescDummy;

	[AutoBind("./Detail/PropertyPanel/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/PropertyPanel/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./Detail/PropertyPanel/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./Detail/PropertyPanel/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./Detail/PropertyPanel/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./Detail/PropertyPanel/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment/IconGroup/EquipItem1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_equipItem1;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment/IconGroup/EquipItem2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem2;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment/IconGroup/EquipItem3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem3;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment/IconGroup/EquipItem4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_equipItem4;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/HunLianPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianPanel;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/HunLianPanelGroup/HunLianDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianDummy;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillPanel;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_talentIcon;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skilGroup;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/SkillGroup/Slot1/SkillIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy1;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/SkillGroup/Slot2/SkillIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy2;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/SkillGroup/Slot3/SkillIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy3;

	[AutoBind("./Detail/SoulDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulDescDummy;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/WeaponInfoGroup/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/WeaponInfoGroup/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevelText;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/SoulGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulSlot1;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/SoulGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulSlot2;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/SoulGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulSlot3;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeapon;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBig;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/SlotBig/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImageGray;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/SlotBig/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_artifactLvGroup;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon1;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy4/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon2;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon3;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy5/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon4;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy3/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon5;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/IconGroup/IconDummy6/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon6;

	[AutoBind("./Detail/ReplaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_replaceButton;

	[AutoBind("./Detail/PropertyPanel/Closed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_closedPropertyPanel;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/SkillPanel/Closed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_closedSkillPanel;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/Closed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_closedWeaponPanel;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Enchantment/Closed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_closedEnchantment;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/GodWeapon/Closed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_closedGodWeapon;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/WeaponPanel/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	public event Action<CharSimpleInfo> EventOnShowSimpleInfo;

	public event Action EventOnBackButtonClick;

	public UIProcess CreateShowPanelState(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "ShowWithReplace" : "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateClosePanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(CharSimpleInfo _1, Dictionary<CharacterShowSwitchType, bool> _1, bool _1)
	{
		m_charInfo = _1;
		m_isShowChg = _1;
		m_showState = _1;
		m_scrollRect.normalizedPosition = Vector2.one;
		UpdateInfo();
		UpdateProp();
		UpdateSkillInfo();
		UpdateWeaponInfo();
		UpdateGodWeapon();
		RefreshHunLianGroup();
		UpdateByCharShowSetting();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnBackCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_skillPool.Setup(asset, m_skilGroup);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetNeedExcuteEvent(_1: false);
		m_skillDescCtrl.SetActiveSafely(_1: false);
		m_talentIcon.onClick.AddListener(OnShowTalent);
		if (m_enchantingDescUICtrl == null)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterEnchantingDescUResPath));
			gameObject2.transform.SetParent(m_enchantingDescDummy.transform, worldPositionStays: false);
			m_enchantingDescUICtrl = GameObjectUtility.AddControllerToGameObject<EnchantingDescUIController>(gameObject2);
		}
		m_enchantingDescDummy.SetActiveSafely(_1: false);
		Button[] array = new Button[4] { m_equipItem1, m_equipItem2, m_equipItem3, m_equipItem4 };
		for (int i = 0; i < array.Length; i++)
		{
			CharacterSingleEnhantUIController item = GameObjectUtility.AddControllerToGameObject<CharacterSingleEnhantUIController>(array[i].gameObject);
			m_enhantLst.Add(item);
		}
		GameObject[] array2 = new GameObject[6] { m_icon1, m_icon2, m_icon3, m_icon4, m_icon5, m_icon6 };
		for (int j = 0; j < array2.Length; j++)
		{
			CharacterSingleStarCryItemUIController characterSingleStarCryItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSingleStarCryItemUIController>(array2[j]);
			characterSingleStarCryItemUIController.OnStaryCryitemCb = OnStaryCryitemCb;
			m_starCryItemPool.Add(characterSingleStarCryItemUIController);
		}
		m_slotBig.onClick.AddListener(OnArtifactSkillCb);
	}

	private void UpdateByCharShowSetting()
	{
		GameObject[] array = new GameObject[6] { m_hp, m_mG, m_aT, m_mD, m_dF, m_cR };
		GameObject[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].SetActiveSafely(_1: true);
		}
		m_closedPropertyPanel.SetActiveSafely(_1: false);
		m_closedSkillPanel.SetActiveSafely(_1: false);
		m_closedWeaponPanel.SetActiveSafely(_1: false);
		m_closedEnchantment.SetActiveSafely(_1: false);
		m_closedGodWeapon.SetActiveSafely(_1: false);
		m_skilGroup.SetActiveSafely(_1: true);
		m_soulGroup.SetActiveSafely(_1: true);
		if (m_showState == null)
		{
			return;
		}
		bool value = false;
		if (m_showState.TryGetValue(CharacterShowSwitchType.Property, out value) && !value)
		{
			array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SetActiveSafely(_1: false);
			}
			m_closedPropertyPanel.SetActiveSafely(_1: true);
		}
		if (m_showState.TryGetValue(CharacterShowSwitchType.Skill, out value) && !value)
		{
			m_skilGroup.SetActiveSafely(_1: false);
			m_closedSkillPanel.SetActiveSafely(_1: true);
		}
		if (m_showState.TryGetValue(CharacterShowSwitchType.Soul, out value) && !value)
		{
			m_soulGroup.SetActiveSafely(_1: false);
			m_closedWeaponPanel.SetActiveSafely(_1: true);
		}
		if (m_showState.TryGetValue(CharacterShowSwitchType.Jewelry, out value) && !value)
		{
			m_enchantment.SetToUIStateExtra("None");
			m_closedEnchantment.SetActiveSafely(_1: true);
		}
		if (m_showState.TryGetValue(CharacterShowSwitchType.StarCrystal, out value) && !value)
		{
			m_godWeapon.SetToUIStateExtra("None");
			m_closedGodWeapon.SetActiveSafely(_1: true);
		}
	}

	private void UpdateInfo()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_charInfo.CharId);
		Rarity rarity = m_charInfo._0024zFb();
		int star = m_charInfo.Star;
		m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_charInfo.SkinId));
		m_levelText.text = m_charInfo.CharLevel.ToString();
		m_powerText.text = m_charInfo.BattlePower.ToString();
		UIUtility.SetRareImg(m_qaulityImage, rarity, m_charInfo.CharId);
		UIUtility.SetGameObjectChildrenActive(m_starGroup, star);
		ActorSignCareerCtrl.SetInfo(m_charInfo, m_propertyDummy);
		if (!string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
		{
			if (m_namePrefabObj != null)
			{
				UnityEngine.Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_nameDummy.transform, worldPositionStays: false);
			}
		}
		UpdateEnchantingImg();
		m_replaceButton.SetActiveSafely(m_isShowChg);
	}

	private void UpdateEnchantingImg()
	{
		Dictionary<CharacterEquipType, CharacterEquipInfo> equipInfos = m_charInfo.EquipInfos;
		int num = 0;
		int num2 = 0;
		_ = GameManager.Instance.PlayerContext;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> item in equipInfos)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.Value.ScrollId);
			CharacterSingleEnhantUIController characterSingleEnhantUIController = m_enhantLst.get_Item(num2);
			num2++;
			characterSingleEnhantUIController.ShowView(configDataEnchantmentScrollInfo);
			CharacterEquipInfo info = item.Value;
			characterSingleEnhantUIController.EventOnClick = () =>
			{
				EquiptEchantingCb(info);
			};
			if (configDataEnchantmentScrollInfo != null)
			{
				num++;
			}
		}
		m_enchantment.SetToUIStateExtra((num == 0) ? "None" : "Normal");
	}

	private void EquiptEchantingCb(CharacterEquipInfo _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId) != null)
		{
			EnchantmentTipMode enchantmentTipMode = ((!Singleton<BattleManager>.HasInstance) ? EnchantmentTipMode.TipMode : EnchantmentTipMode.InBattleTipMode);
			EnchantmentTipUITask.StartUITask(_1, enchantmentTipMode, m_enchantingDescDummy);
		}
	}

	private void UpdateProp()
	{
		GameObject[] array = new GameObject[6] { m_hp, m_mG, m_aT, m_mD, m_dF, m_cR };
		PropertiesId[] array2 = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < array2.Length; i++)
		{
			GameObjectUtility.AddControllerToGameObject<CharacterSinglePropUIController>(array[i]).UpdateAttributeItem(array2[i], m_charInfo);
		}
	}

	private void UpdateSkillInfo()
	{
		Image component = m_talentIcon.GetComponent<Image>();
		int talentSkillId = m_charInfo.TalentSkillId;
		if (talentSkillId != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(talentSkillId);
			component.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
		}
		int num = 0;
		m_skillPool.Deactive();
		int num2 = 3;
		foreach (int selectedActiveSkillId in m_charInfo.SelectedActiveSkillIds)
		{
			if (num >= num2)
			{
				break;
			}
			CreateOrGetSkillItemCtrl(num).ShowSkillItemInfo(selectedActiveSkillId, SkillTypeEnum.PositiveSkill);
			num++;
		}
		foreach (int selectedPassiveSkillId in m_charInfo.SelectedPassiveSkillIds)
		{
			if (num >= num2)
			{
				break;
			}
			CreateOrGetSkillItemCtrl(num).ShowSkillItemInfo(selectedPassiveSkillId, SkillTypeEnum.PassiveSkill);
			num++;
		}
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl(int _1)
	{
		GameObject[] array = new GameObject[3] { m_skillIconDummy1, m_skillIconDummy2, m_skillIconDummy3 };
		if (_1 >= array.Length)
		{
			return null;
		}
		bool _2 = false;
		CharacterSkillItemUIController characterSkillItemUIController = m_skillPool.Allocate(out _2, array[_1].gameObject);
		if (_2)
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void UpdateWeaponInfo()
	{
		WeaponInstanceInfo weaponInstanceInfo = m_charInfo.WeaponInstanceInfo;
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(weaponInstanceInfo.WeaponId);
		if (configDataCharacterWeaponInfo == null || weaponInstanceInfo.WeaponId == 0)
		{
			Debug.LogError("in UpdateWeaponInfo, conf is null !");
			return;
		}
		m_weaponLevelText.text = weaponInstanceInfo.EnhanceLevel.ToString();
		SoulItemInfo[] soulItemInfos = weaponInstanceInfo.SoulItemInfos;
		GameObject[] array = new GameObject[3] { m_soulSlot1, m_soulSlot2, m_soulSlot3 };
		for (int i = 0; i < soulItemInfos.Length; i++)
		{
			GameObject gameObject = array[i];
			CharacterSinlgeSoulItemUIController characterSinlgeSoulItemUIController = null;
			if (i < m_soulIconLst.Count)
			{
				characterSinlgeSoulItemUIController = m_soulIconLst.get_Item(i);
			}
			else
			{
				characterSinlgeSoulItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSinlgeSoulItemUIController>(gameObject);
				m_soulIconLst.Add(characterSinlgeSoulItemUIController);
			}
			characterSinlgeSoulItemUIController.OnEventShowOpenSlot = OnEventShowOpenSlot;
			characterSinlgeSoulItemUIController.ShowInfo(weaponInstanceInfo, i, m_charInfo);
		}
		if (weaponInstanceInfo.Grade < configDataCharacterWeaponInfo.GradeInfos.Count)
		{
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = configDataCharacterWeaponInfo.GradeInfos.get_Item(weaponInstanceInfo.Grade);
			if (configDataWeaponGradeInfo == null)
			{
				Debug.LogError("in UpdateWeaponInfo, gradeInfo is null !!!");
			}
			else
			{
				m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
			}
		}
	}

	private void UpdateGodWeapon()
	{
		m_godWeapon.SetToUIStateExtra((m_charInfo.DivineWeaponSimpleInfo != null && m_charInfo.DivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Count > 0) ? "Normal" : "None");
		m_artifactLvGroup.SetActiveSafely(_1: false);
		if (m_charInfo.DivineWeaponSimpleInfo != null && m_charInfo.DivineWeaponSimpleInfo.SkillUnitId != 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_charInfo.DivineWeaponSimpleInfo.SkillUnitId);
			int num = ((m_charInfo.DivineWeaponSimpleInfo.SkillUnitLevel <= 0) ? 1 : m_charInfo.DivineWeaponSimpleInfo.SkillUnitLevel);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num - 1);
			m_soulImage.sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitLevelInfo.OutIcon);
			m_soulImageGray.sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitLevelInfo.OutIcon);
			CommonUIStateController component = m_slotBig.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((m_charInfo.DivineWeaponSimpleInfo.SkillUnitLevel > 0) ? "Normal" : "Gray");
			}
			m_valueText.text = m_charInfo.DivineWeaponSimpleInfo.SkillUnitLevel.ToString();
			m_artifactLvGroup.SetActiveSafely(m_charInfo.DivineWeaponSimpleInfo.SkillUnitLevel > 0);
		}
		UpdateStarList();
	}

	private void UpdateStarList()
	{
		Dictionary<int, int> starCrystalSlot = m_charInfo.CharInstanceStarCrystalInfo.StarCrystalSlot;
		List<int> unitIdsForUnlockStarCrystalSlot = m_charInfo.DivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot;
		foreach (CharacterSingleStarCryItemUIController item in m_starCryItemPool)
		{
			item.SetActiveSafely(_1: false);
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item2 in starCrystalSlot)
		{
			if (ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key).UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
			{
				if (num >= m_starCryItemPool.Count)
				{
					m_starCryItemPool.get_Item(num - 1).ShowItem(item2.Value, m_charInfo.CharId, item2.Key, unitIdsForUnlockStarCrystalSlot.Contains(item2.Key));
					Debug.LogError("slot count max , key  is " + item2.Key);
				}
				else
				{
					m_starCryItemPool.get_Item(num).ShowItem(item2.Value, m_charInfo.CharId, item2.Key, unitIdsForUnlockStarCrystalSlot.Contains(item2.Key));
					num++;
				}
			}
		}
	}

	private void RefreshHunLianGroup()
	{
		bool flag = m_charInfo != null && GodDemonUIUtil.IsGodDemon(m_charInfo.CharId);
		m_hunLianPanel.SetActiveSafely(flag);
		if (flag)
		{
			if (null == m_hunlianCtrl)
			{
				m_hunlianCtrl = GodDemonHunLianSimpleUIController.Bind(m_hunLianDummy.transform);
			}
			m_hunlianCtrl.UpdateView(m_charInfo);
		}
	}

	private void OnStaryCryitemCb(CharacterSingleStarCryItemUIController _1)
	{
		if (_1.UnitInfoId != 0 && _1.StarCryId != 0)
		{
			StarCrystalTipUITask.StartUITask(null, m_charInfo.CharId, _1.UnitInfoId, _1.StarCryId, ArtifactShowType.Other);
		}
	}

	private void OnEventShowOpenSlot(WeaponInstanceInfo _1, int _1)
	{
		SoulStoneDesTask.StartTask(_1, _1, null, m_soulDescDummy, SoulStoneDesTask.ItemForgeMode.WeaponSoulModeNoOp);
	}

	private void OnShowTalent()
	{
		int talentSkillId = m_charInfo.TalentSkillId;
		if (talentSkillId != 0)
		{
			ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(talentSkillId);
			m_skillDescCtrl.ShowSkillDesc(talentSkillId, SkillTypeEnum.PassiveSkill);
			m_skillDescCtrl.AdjustPosition();
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (_1.SkillId > 0)
		{
			m_skillDescCtrl.ShowSkillDesc(_1.SkillId, _1.SkillType);
			m_skillDescCtrl.AdjustPosition();
		}
	}

	private void OnArtifactSkillCb()
	{
		if (m_charInfo.DivineWeaponSimpleInfo.SkillUnitId != 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_charInfo.DivineWeaponSimpleInfo.SkillUnitId);
			ArtifactSkillUITask.StartUITask(null, m_charInfo.CharId, configDataDivineWeaponEnhanceUnitInfo, m_charInfo, ArtifactShowType.Other);
		}
	}

	private void OnBackCb()
	{
		if (EventOnBackButtonClick != null)
		{
			EventOnBackButtonClick();
		}
	}
}
