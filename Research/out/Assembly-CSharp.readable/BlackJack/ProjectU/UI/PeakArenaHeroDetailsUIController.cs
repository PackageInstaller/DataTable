using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroDetailsUIController : UIControllerBase
{
	public Action<int, bool> EventOnSkillChangeClick;

	public Action<int, bool> EventOnWeaponChangeClick;

	public Action<int, bool> EventOnEquipmentChangeClick;

	public Action<int, int> EventOnHunLianSlotClick;

	private int m_heroId;

	private bool m_isMercenary;

	private CharacterDetailDataType m_charDataType;

	private int m_lastHeroPower;

	private StaticActor m_sActor;

	private GameObject m_heroNameObj;

	private PeakArenaHeroDetailsSkillUIController[] m_skillCtrlArr;

	private PeakArenaHeroDetailsWeaponSlotUIController[] m_weaponSlotCtrlArr;

	private PeakArenaHeroDetailsEquipmentUIController[] m_equipmentCtrlArr;

	private PeakArenaHeroDetailsStarCrystalUIController[] m_starCrystalCtrlArr;

	private CommonSkillDescUIControllder m_skillDescCtrl;

	private GodDemonHunLianSimpleUIController m_hunlianCtrl;

	private GodDemonHunLianUIController m_hunlianEditorCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/DetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailPanelRoot;

	[AutoBind("./Detail/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Detail/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHero;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroNameDummy;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameTxt;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroQualityImg;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroStarRoot;

	[AutoBind("./Detail/PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public ChangeNumberText m_heroPowerTxt;

	[AutoBind("./Detail/Group/InfoGroup/JobGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobTxt;

	[AutoBind("./Detail/Group/InfoGroup/AttackTypeGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeTxt;

	[AutoBind("./Detail/Group/InfoGroup/RangeGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackDistanceTxt;

	[AutoBind("./Detail/Group/InfoGroup/MovementGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveDistanceTxt;

	[AutoBind("./Detail/Group/InfoGroup/LevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/Group/InfoGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Detail/Group/PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyRoot;

	[AutoBind("./Detail/Group/ScrollRect ", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/GiftDummy/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentIcon;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/GiftDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentBtn;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillCostGroup;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/SkillGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj1;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/SkillGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj2;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/SkillGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj3;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/SkillPannelGroup/SkillPanel/SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillChangeBtn;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/WeaponInfoGroup/WeaponDummy/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponIcon;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/WeaponInfoGroup/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevelTxt;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/SoulGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponSlot1;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/SoulGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponSlot2;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/SoulGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponSlot3;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_weaponChangeBtn;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/WeaponPanelGroup/WeaponPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponChangeBtnStateCtrl;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipmentStateCtrl;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/IconGroup/EquipItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipment1;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/IconGroup/EquipItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipment2;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/IconGroup/EquipItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipment3;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/IconGroup/EquipItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipment4;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipChangeBtn;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/EnchantmentPannelGroup/Enchantment/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipChangeBtnStateCtrl;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponStateCtrl;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponSlotStateCtrl;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_godWeaponBtn;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_godWeaponIcon;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/SlotBig/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_godWeaponGrayIcon;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponLevelTxt;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal1;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal2;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy3/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal3;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy4/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal4;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy5/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal5;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/GodWeapon/IconGroup/IconDummy6/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starCrystal6;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/HunLianPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianPanel;

	[AutoBind("./Detail/Group/ScrollRect /ViewPort/Content/HunLianPanelGroup/HunLianDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianDummy;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_talentBtn", OnTalentBtnClick);
		SetButtonClickListener("m_skillChangeBtn", OnSkillChangeBtnClick);
		SetButtonClickListener("m_weaponChangeBtn", OnWeaponChangeBtnClick);
		SetButtonClickListener("m_equipChangeBtn", OnEquipChangeBtnClick);
		SetButtonClickListener("m_godWeaponBtn", OnGodWeaponBtnClick);
		m_heroWrap.Init(m_staticHero);
		m_heroWrap.actionOnClick = OnActorClick;
		m_skillCtrlArr = new PeakArenaHeroDetailsSkillUIController[3];
		m_skillCtrlArr[0] = InitSkillCtrl(m_skillObj1);
		m_skillCtrlArr[1] = InitSkillCtrl(m_skillObj2);
		m_skillCtrlArr[2] = InitSkillCtrl(m_skillObj3);
		m_weaponSlotCtrlArr = new PeakArenaHeroDetailsWeaponSlotUIController[3];
		m_weaponSlotCtrlArr[0] = InitWeaponSlotCtrl(m_weaponSlot1);
		m_weaponSlotCtrlArr[1] = InitWeaponSlotCtrl(m_weaponSlot2);
		m_weaponSlotCtrlArr[2] = InitWeaponSlotCtrl(m_weaponSlot3);
		m_equipmentCtrlArr = new PeakArenaHeroDetailsEquipmentUIController[4];
		m_equipmentCtrlArr[0] = InitEquipmentCtrl(m_equipment1);
		m_equipmentCtrlArr[1] = InitEquipmentCtrl(m_equipment2);
		m_equipmentCtrlArr[2] = InitEquipmentCtrl(m_equipment3);
		m_equipmentCtrlArr[3] = InitEquipmentCtrl(m_equipment4);
		m_starCrystalCtrlArr = new PeakArenaHeroDetailsStarCrystalUIController[6];
		m_starCrystalCtrlArr[0] = InitStarCrystalCtrl(m_starCrystal1);
		m_starCrystalCtrlArr[1] = InitStarCrystalCtrl(m_starCrystal4);
		m_starCrystalCtrlArr[2] = InitStarCrystalCtrl(m_starCrystal2);
		m_starCrystalCtrlArr[3] = InitStarCrystalCtrl(m_starCrystal5);
		m_starCrystalCtrlArr[4] = InitStarCrystalCtrl(m_starCrystal3);
		m_starCrystalCtrlArr[5] = InitStarCrystalCtrl(m_starCrystal6);
	}

	public override void Clear()
	{
		base.Clear();
		m_heroWrap.ClearCachedRes();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		m_skillDescCtrl.SetActiveSafely(p2: false);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int p1, bool p2, CharacterDetailDataType p3 = CharacterDetailDataType.Normal, List<int> p4 = null, bool p5 = false)
	{
		m_heroId = p1;
		m_isMercenary = p2;
		m_charDataType = p3;
		m_sActor = null;
		if (p2)
		{
			m_sActor = playerContext.GamePlayer._0024Abe(p1) as StaticActor;
		}
		else
		{
			m_sActor = CustomizedCharacterUIUtility.GetStaticActor(p3, p1) as StaticActor;
		}
		m_scrollRect.verticalNormalizedPosition = 1f;
		RefreshHeroImage();
		RefreshPower();
		RefreshProfession();
		RefreshProperty();
		RefreshTalent();
		RefreshSkill();
		RefreshWeapon();
		RefreshEquipment();
		RefreshGodWeapon();
		RefreshHunLianGroup(p4);
		RefreshChangeButtonVisible(!p5);
	}

	public void RefreshOnPropertyChanged()
	{
		RefreshPower(p1: true);
		RefreshProfession();
		RefreshProperty();
		RefreshSkill();
		RefreshWeapon();
		RefreshEquipment();
		RefreshGodWeapon();
	}

	private void OnActorClick(FlatActorWrap p1)
	{
	}

	private void OnSkillChangeBtnClick(UIControllerBase p1)
	{
		if (EventOnSkillChangeClick != null)
		{
			EventOnSkillChangeClick(m_heroId, m_isMercenary);
		}
	}

	private void OnTalentBtnClick(UIControllerBase p1)
	{
		if (m_sActor != null)
		{
			OnEventSkillClick(m_sActor._0024xpC(), SkillTypeEnum.PassiveSkill);
		}
	}

	private void OnEventSkillClick(int p1, SkillTypeEnum p2)
	{
		if (p1 > 0)
		{
			if (m_skillDescCtrl == null)
			{
				GameObject p3 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), m_detailPanelRoot.transform);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p3);
			}
			if (m_skillDescCtrl != null)
			{
				m_skillDescCtrl.ShowSkillDesc(p1, p2);
			}
		}
	}

	private void OnWeaponChangeBtnClick(UIControllerBase p1)
	{
		if (EventOnWeaponChangeClick != null)
		{
			EventOnWeaponChangeClick(m_heroId, m_isMercenary);
		}
	}

	private void OnEventWeaponSlotClick(PeakArenaHeroDetailsWeaponSlotUIController p1)
	{
		if (p1.soulItemInfo != null)
		{
			SoulItemInfo obj = p1.soulItemInfo._0024fid() as SoulItemInfo;
			obj.InstanceId = 0L;
			SoulStoneDesTask.StartTask(obj, p1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
		}
	}

	private void OnEquipChangeBtnClick(UIControllerBase p1)
	{
		if (EventOnEquipmentChangeClick != null)
		{
			EventOnEquipmentChangeClick(m_heroId, m_isMercenary);
		}
	}

	private void OnEventEquipClick(PeakArenaHeroDetailsEquipmentUIController p1)
	{
		CharacterEquipInfo equipInfo = p1.equipInfo;
		if (equipInfo != null && ((equipInfo.ScrollId > 0) ? ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(equipInfo.ScrollId) : null) != null)
		{
			EnchantmentTipUITask.StartUITask(equipInfo, EnchantmentTipMode.TipMode, p1.gameObject);
		}
	}

	private void OnGodWeaponBtnClick(UIControllerBase p1)
	{
		if (m_sActor == null)
		{
			return;
		}
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = m_sActor._0024uOB();
		if (charDivineWeaponSimpleInfo == null || charDivineWeaponSimpleInfo.SkillUnitId <= 0)
		{
			return;
		}
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(charDivineWeaponSimpleInfo.SkillUnitId);
		if (configDataDivineWeaponEnhanceUnitInfo != null)
		{
			if (m_isMercenary)
			{
				ArtifactSkillUITask.StartUITask(null, m_heroId, configDataDivineWeaponEnhanceUnitInfo, charDivineWeaponSimpleInfo, m_sActor._0024UOB());
			}
			else if (m_charDataType == CharacterDetailDataType.Normal)
			{
				ArtifactSkillUITask.StartUITask(null, m_heroId, configDataDivineWeaponEnhanceUnitInfo);
			}
			else
			{
				ArtifactSkillUITask.StartShowOtherUITask(null, m_sActor, configDataDivineWeaponEnhanceUnitInfo);
			}
		}
	}

	private void OnEventStarCrystalClick(PeakArenaHeroDetailsStarCrystalUIController p1)
	{
		if (p1.UnitId > 0 && p1.StarCrystalId > 0)
		{
			StarCrystalTipUITask.StartUITask(null, p1.CharId, p1.UnitId, p1.StarCrystalId, ArtifactShowType.Other);
		}
	}

	private void RefreshHeroImage()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_heroId);
		if (m_sActor == null || configDataCharacterInfo == null)
		{
			return;
		}
		int p = ((m_sActor._0024JJC() == 0) ? m_sActor._0024Qmd().CharacterShowId : m_sActor._0024JJC());
		m_heroWrap.SetActor(p, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		m_heroWrap.SetNormalColor();
		if (m_heroNameObj != null)
		{
			m_heroNameObj.SetActive(value: false);
			UnityEngine.Object.Destroy(m_heroNameObj);
			m_heroNameObj = null;
		}
		string characterNameImgPath = configDataCharacterInfo.GetCharacterNameImgPath();
		if (!string.IsNullOrEmpty(characterNameImgPath))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(characterNameImgPath);
			if ((bool)asset)
			{
				m_heroNameObj = GameObjectInstanteUtil.Instantiate(asset, m_heroNameDummy);
			}
		}
		m_heroNameTxt.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.GetCharacterShowInfo().NamePingYingStrKey);
		UIUtility.SetRareImg(m_heroQualityImg, m_sActor._0024aGC(), m_sActor._0024IJC());
		UIUtility.SetGameObjectChildrenActive(m_heroStarRoot, m_sActor._0024xgC());
	}

	private void RefreshPower(bool p1 = false)
	{
		if (m_sActor != null)
		{
			int num = m_sActor._0024AKC();
			if (p1 && m_lastHeroPower != num)
			{
				m_heroPowerTxt.PlayNumberChgByTimes(m_lastHeroPower, num);
			}
			else
			{
				m_heroPowerTxt.text = num.ToString();
			}
			m_lastHeroPower = num;
		}
	}

	private void RefreshProfession()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_heroId);
		if (m_sActor != null && configDataCharacterInfo != null)
		{
			m_levelTxt.text = m_sActor._0024WgC().ToString();
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			if (configDataCareerInfo != null)
			{
				m_jobTxt.text = ConfigDataUtils._0024Shb(configDataCareerInfo.NameStrKey);
			}
			ActorSignCareerCtrl.SetInfo(m_sActor, m_propertyDummy);
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_sActor._0024Und();
			if (configDataSkillRangeInfo != null)
			{
				m_attackTypeTxt.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.AttackTypeNameStrKey);
				m_attackDistanceTxt.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
				m_moveDistanceTxt.text = ((int)(long)m_sActor._0024sgC() / 1000).ToString();
			}
		}
	}

	public void RefreshProperty()
	{
		if (m_sActor == null)
		{
			return;
		}
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < m_propertyRoot.transform.childCount; i++)
		{
			Transform child = m_propertyRoot.transform.GetChild(i);
			child.SetActiveSafely(i < array.Length);
			if (i < array.Length)
			{
				CharacterAttributeUIController characterAttributeUIController = child.GetComponent<CharacterAttributeUIController>();
				if (characterAttributeUIController == null)
				{
					characterAttributeUIController = GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(child.gameObject);
				}
				if (characterAttributeUIController != null)
				{
					characterAttributeUIController.UpdateAttributeItem(array[i], m_sActor);
				}
			}
		}
	}

	private void RefreshTalent()
	{
		if (m_sActor != null)
		{
			int p = m_sActor._0024xpC();
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(p);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
	}

	public void RefreshSkill()
	{
		if (m_sActor == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in m_sActor._0024giC())
		{
			if (num2 < m_skillCtrlArr.Length)
			{
				m_skillCtrlArr[num2].RefreshView(item, SkillTypeEnum.PositiveSkill);
				num += m_skillCtrlArr[num2].skillCost;
				num2++;
				continue;
			}
			break;
		}
		foreach (int item2 in m_sActor._0024JiC())
		{
			if (num2 < m_skillCtrlArr.Length)
			{
				m_skillCtrlArr[num2].RefreshView(item2, SkillTypeEnum.PassiveSkill);
				num += m_skillCtrlArr[num2].skillCost;
				num2++;
				continue;
			}
			break;
		}
		for (int i = num2; i < m_skillCtrlArr.Length; i++)
		{
			m_skillCtrlArr[i].RefreshView(0, SkillTypeEnum.PassiveSkill);
		}
		UIUtility.SetGameObjectChildrenActive(m_skillCostGroup, num);
	}

	private void RefreshWeapon()
	{
		if (m_sActor != null)
		{
			m_weaponLevelTxt.text = m_sActor._0024MjC().ToString();
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_sActor._0024ojC();
			if (configDataWeaponGradeInfo != null)
			{
				m_weaponIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
			}
			else
			{
				Debug.LogError("PeakArenaHeroDetailsUIController, weapon gradeInfo is null !!!");
			}
			for (int i = 0; i < m_weaponSlotCtrlArr.Length; i++)
			{
				m_weaponSlotCtrlArr[i].RefreshView(i, m_sActor);
			}
			m_weaponChangeBtnStateCtrl.SetToUIStateExtra(m_isMercenary ? "Inactivate" : "Activate", p2: true, p3: false);
		}
	}

	private void RefreshEquipment()
	{
		if (m_sActor == null)
		{
			return;
		}
		IEnumerable<CharacterEquipInfo> enumerable = m_sActor._0024gMd();
		if (enumerable == null)
		{
			Debug.LogError("PeakArenaHeroDetailsUIController, equiptInfos is null ! ");
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (CharacterEquipInfo item in enumerable)
		{
			if (num < m_equipmentCtrlArr.Length)
			{
				m_equipmentCtrlArr[num++].ShowOrnament(item, m_sActor);
				if (item != null && item.ScrollId > 0 && ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.ScrollId) != null)
				{
					num2++;
				}
				continue;
			}
			break;
		}
		for (int i = num; i < m_equipmentCtrlArr.Length; i++)
		{
			m_equipmentCtrlArr[i].ShowOrnament(null, m_sActor);
		}
		m_equipmentStateCtrl.SetToUIStateExtra((num2 > 0) ? "Normal" : "None", p2: true, p3: false);
		m_equipChangeBtnStateCtrl.SetToUIStateExtra(m_isMercenary ? "Inactivate" : "Activate", p2: true, p3: false);
	}

	private void RefreshGodWeapon()
	{
		if (m_sActor == null)
		{
			return;
		}
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = m_sActor._0024uOB();
		bool flag = charDivineWeaponSimpleInfo == null || charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Count <= 0;
		m_godWeaponStateCtrl.SetToUIStateExtra(flag ? "None" : "Normal", p2: true, p3: false);
		if (flag)
		{
			return;
		}
		bool flag2 = charDivineWeaponSimpleInfo.SkillUnitLevel > 0;
		m_godWeaponSlotStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Gray", p2: true, p3: false);
		m_godWeaponLevelTxt.transform.parent.SetActiveSafely(flag2);
		m_godWeaponLevelTxt.text = charDivineWeaponSimpleInfo.SkillUnitLevel.ToString();
		Sprite sprite = null;
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(charDivineWeaponSimpleInfo.SkillUnitId);
		if (configDataDivineWeaponEnhanceUnitInfo != null)
		{
			int num = Mathf.Max(0, charDivineWeaponSimpleInfo.SkillUnitLevel - 1);
			if (num < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count)
			{
				sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(num).OutIcon);
			}
		}
		m_godWeaponIcon.sprite = sprite;
		m_godWeaponGrayIcon.sprite = sprite;
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = m_sActor._0024UOB();
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in charInstanceStarCrystalInfo.StarCrystalSlot)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null && configDataDivineWeaponEnhanceUnitInfo2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
			{
				if (num2 >= m_starCrystalCtrlArr.Length)
				{
					break;
				}
				m_starCrystalCtrlArr[num2++].RefreshView(m_heroId, item.Key, item.Value, charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.Contains(item.Key));
			}
		}
		for (int i = num2; i < m_starCrystalCtrlArr.Length; i++)
		{
			m_starCrystalCtrlArr[i].SetActiveSafely(p2: false);
		}
	}

	private void RefreshHunLianGroup(List<int> p1 = null)
	{
		bool flag = m_sActor != null && GodDemonUIUtil.IsGodDemon(m_sActor._0024IJC());
		m_hunLianPanel.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		if (m_charDataType == CharacterDetailDataType.Normal)
		{
			m_hunlianCtrl.SetActiveSafely(p2: false);
			if (null == m_hunlianEditorCtrl)
			{
				m_hunlianEditorCtrl = GodDemonHunLianUIController.Bind(m_hunLianDummy.transform);
				m_hunlianEditorCtrl.EventOnClickSlot = OnHunLianSlotClick;
			}
			m_hunlianEditorCtrl.UpdateView(m_sActor, m_charDataType, p1);
		}
		else
		{
			m_hunlianEditorCtrl.SetActiveSafely(p2: false);
			if (null == m_hunlianCtrl)
			{
				m_hunlianCtrl = GodDemonHunLianSimpleUIController.Bind(m_hunLianDummy.transform);
			}
			m_hunlianCtrl.UpdateView(m_sActor);
		}
	}

	private void OnHunLianSlotClick(int p1, int p2)
	{
		if (EventOnHunLianSlotClick != null)
		{
			EventOnHunLianSlotClick(p1, p2);
		}
	}

	private void RefreshChangeButtonVisible(bool p1)
	{
		m_skillChangeBtn.SetActiveSafely(p1);
		m_equipChangeBtn.SetActiveSafely(p1);
		m_weaponChangeBtn.SetActiveSafely(p1);
	}

	private PeakArenaHeroDetailsSkillUIController InitSkillCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsSkillUIController peakArenaHeroDetailsSkillUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsSkillUIController>(p1);
		peakArenaHeroDetailsSkillUIController.EventOnSkillClick = OnEventSkillClick;
		return peakArenaHeroDetailsSkillUIController;
	}

	private PeakArenaHeroDetailsWeaponSlotUIController InitWeaponSlotCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsWeaponSlotUIController peakArenaHeroDetailsWeaponSlotUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsWeaponSlotUIController>(p1);
		peakArenaHeroDetailsWeaponSlotUIController.EventOnSoulStoneClick = OnEventWeaponSlotClick;
		return peakArenaHeroDetailsWeaponSlotUIController;
	}

	private PeakArenaHeroDetailsEquipmentUIController InitEquipmentCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsEquipmentUIController peakArenaHeroDetailsEquipmentUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsEquipmentUIController>(p1);
		peakArenaHeroDetailsEquipmentUIController.EventOnItemClick = OnEventEquipClick;
		return peakArenaHeroDetailsEquipmentUIController;
	}

	private PeakArenaHeroDetailsStarCrystalUIController InitStarCrystalCtrl(GameObject p1)
	{
		PeakArenaHeroDetailsStarCrystalUIController peakArenaHeroDetailsStarCrystalUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroDetailsStarCrystalUIController>(p1);
		peakArenaHeroDetailsStarCrystalUIController.EventOnIconClick = OnEventStarCrystalClick;
		return peakArenaHeroDetailsStarCrystalUIController;
	}
}
