using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroEquipUIController : UIControllerBase
{
	public Action<GuildBuildHeroEquipLeftPanelItemUIController> EventOnSideHeroIconClick;

	private List<GuildBuildHeroEquipLeftPanelItemUIController> m_leftPanelItemControllerList = new List<GuildBuildHeroEquipLeftPanelItemUIController>();

	private List<GuildBuildHeroEquipWeaponSouleUIController> m_weaponSouleControllerList = new List<GuildBuildHeroEquipWeaponSouleUIController>();

	private List<GuildBuildHeroEquipPartUIController> m_equipPartControllerList = new List<GuildBuildHeroEquipPartUIController>();

	private StaticActor m_currSelectedActor;

	private int m_lastHeroPower;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHero;

	[AutoBind("./HeroNamePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroNameObj;

	[AutoBind("./HeroNamePanel/NameTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroNameDummy;

	[AutoBind("./HeroNamePanel/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroNameTxt;

	[AutoBind("./HeroNamePanel/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroQualityImg;

	[AutoBind("./HeroNamePanel/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroStarRoot;

	[AutoBind("./PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public ChangeNumberText m_heroPowerTxt;

	[AutoBind("./LeftPanel/HeroChooseItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroChooseItem1;

	[AutoBind("./LeftPanel/HeroChooseItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroChooseItem2;

	[AutoBind("./LeftPanel/HeroChooseItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroChooseItem3;

	[AutoBind("./LeftPanel/HeroChooseItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroChooseItem4;

	[AutoBind("./LeftPanel/HeroChooseItem5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroChooseItem5;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_properyDummy;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/AttackTypeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/RangeTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeTitleText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/MoveTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveTitleText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTitleText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeValueText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/MoveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveValueText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./RightPanel/PropertyPart/TypeGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobText;

	[AutoBind("./RightPanel/PropertyPart/PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyPanel;

	[AutoBind("./Detail/Group/SkillPanel/GiftDummy/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentIcon;

	[AutoBind("./Detail/Group/SkillPanel/GiftDummy", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentBtn;

	[AutoBind("./Detail/Group/InfoGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillCostGroup;

	[AutoBind("./Detail/Group/SkillPanel/SkillGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj1;

	[AutoBind("./Detail/Group/SkillPanel/SkillGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj2;

	[AutoBind("./Detail/Group/SkillPanel/SkillGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj3;

	[AutoBind("./Detail/Group/SkillPanel/SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillChangeBtn;

	[AutoBind("./RightPanel/SoulPart/WeaponInfoGroup/WeaponImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponImage;

	[AutoBind("./RightPanel/SoulPart/WeaponInfoGroup/SoulLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevelText;

	[AutoBind("./RightPanel/SoulPart/SoulGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1;

	[AutoBind("./RightPanel/SoulPart/SoulGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2;

	[AutoBind("./RightPanel/SoulPart/SoulGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3;

	[AutoBind("./RightPanel/SoulPart/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeWeaponButton;

	[AutoBind("./RightPanel/EquipPart/IconGroup/EquipItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipItem1;

	[AutoBind("./RightPanel/EquipPart/IconGroup/EquipItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipItem2;

	[AutoBind("./RightPanel/EquipPart/IconGroup/EquipItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipItem3;

	[AutoBind("./RightPanel/EquipPart/IconGroup/EquipItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipItem4;

	[AutoBind("./RightPanel/EquipPart/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeEquipButton;

	public void RefreshView(List<StaticActor> p1, int p2 = 0)
	{
		RefreshSideHeroIconView(p1, p2);
		RefreshHeroImage();
		RefreshPower();
		RefreshProfession();
		RefreshProperty();
		RefreshTalent();
		RefreshWeapon();
		RefreshEquipment();
	}

	public void RefreshSideHeroIconView(List<StaticActor> p1, int p2 = 0)
	{
		for (int i = 0; i < m_leftPanelItemControllerList.Count; i++)
		{
			if (i == p2)
			{
				m_currSelectedActor = p1.get_Item(i);
				m_leftPanelItemControllerList.get_Item(i).SetToSelected(p1: true);
			}
			else
			{
				m_leftPanelItemControllerList.get_Item(i).SetToSelected(p1: false);
			}
			if (i < p1.Count)
			{
				m_leftPanelItemControllerList.get_Item(i).UpdateItem(p1.get_Item(i));
			}
			else
			{
				m_leftPanelItemControllerList.get_Item(i).UpdateItem(null);
			}
		}
	}

	private void RefreshHeroImage()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_currSelectedActor._0024IJC());
		if (m_currSelectedActor == null || configDataCharacterInfo == null)
		{
			return;
		}
		m_heroWrap.SetActor(m_currSelectedActor._0024JJC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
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
		UIUtility.SetRareImg(m_heroQualityImg, m_currSelectedActor._0024aGC(), m_currSelectedActor._0024IJC());
		UIUtility.SetGameObjectChildrenActive(m_heroStarRoot, m_currSelectedActor._0024xgC());
	}

	private void RefreshPower(bool p1 = false)
	{
		if (m_currSelectedActor != null)
		{
			int num = m_currSelectedActor._0024AKC();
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
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_currSelectedActor._0024IJC());
		if (m_currSelectedActor != null && configDataCharacterInfo != null)
		{
			m_levelValueText.text = m_currSelectedActor._0024WgC().ToString();
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			if (configDataCareerInfo != null)
			{
				m_jobText.text = ConfigDataUtils._0024Shb(configDataCareerInfo.NameStrKey);
			}
			ActorSignCareerCtrl.SetInfo(m_currSelectedActor, m_properyDummy);
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_currSelectedActor._0024Und();
			if (configDataSkillRangeInfo != null)
			{
				m_attackTypeText.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.AttackTypeNameStrKey);
				m_rangeValueText.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
				m_moveValueText.text = ((int)(long)m_currSelectedActor._0024sgC() / 1000).ToString();
			}
		}
	}

	public void RefreshProperty()
	{
		if (m_currSelectedActor == null)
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
		for (int i = 0; i < m_propertyPanel.transform.childCount; i++)
		{
			Transform child = m_propertyPanel.transform.GetChild(i);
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
					characterAttributeUIController.UpdateAttributeItem(array[i], m_currSelectedActor);
				}
			}
		}
	}

	private void RefreshTalent()
	{
		if (m_currSelectedActor != null)
		{
			int p = m_currSelectedActor._0024xpC();
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(p);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
	}

	private void RefreshWeapon()
	{
		if (m_currSelectedActor != null)
		{
			m_weaponLevelText.text = m_currSelectedActor._0024MjC().ToString();
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_currSelectedActor._0024ojC();
			if (configDataWeaponGradeInfo != null)
			{
				m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
			}
			else
			{
				Debug.LogError("PeakArenaHeroDetailsUIController, weapon gradeInfo is null !!!");
			}
			for (int i = 0; i < m_weaponSouleControllerList.Count; i++)
			{
				m_weaponSouleControllerList.get_Item(i).RefreshView(i, m_currSelectedActor);
			}
		}
	}

	private void RefreshEquipment()
	{
		if (m_currSelectedActor == null)
		{
			return;
		}
		IEnumerable<CharacterEquipInfo> enumerable = m_currSelectedActor._0024gMd();
		if (enumerable == null)
		{
			Debug.LogError("PeakArenaHeroDetailsUIController, equiptInfos is null ! ");
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (CharacterEquipInfo item in enumerable)
		{
			if (num < m_equipPartControllerList.Count)
			{
				m_equipPartControllerList.get_Item(num++).ShowOrnament(item, m_currSelectedActor);
				if (item != null && item.ScrollId > 0 && ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.ScrollId) != null)
				{
					num2++;
				}
				continue;
			}
			break;
		}
		for (int i = num; i < m_equipPartControllerList.Count; i++)
		{
			m_equipPartControllerList.get_Item(i).ShowOrnament(null, m_currSelectedActor);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftPanelItemControllerList.Add(InitSideHeroIconUIController(m_heroChooseItem1));
		m_leftPanelItemControllerList.Add(InitSideHeroIconUIController(m_heroChooseItem2));
		m_leftPanelItemControllerList.Add(InitSideHeroIconUIController(m_heroChooseItem3));
		m_leftPanelItemControllerList.Add(InitSideHeroIconUIController(m_heroChooseItem4));
		m_leftPanelItemControllerList.Add(InitSideHeroIconUIController(m_heroChooseItem5));
		m_weaponSouleControllerList.Add(InitEquipWeaponUIController(m_slot1));
		m_weaponSouleControllerList.Add(InitEquipWeaponUIController(m_slot2));
		m_weaponSouleControllerList.Add(InitEquipWeaponUIController(m_slot3));
		m_equipPartControllerList.Add(InitEquipPartUIController(m_equipItem1));
		m_equipPartControllerList.Add(InitEquipPartUIController(m_equipItem2));
		m_equipPartControllerList.Add(InitEquipPartUIController(m_equipItem3));
		m_equipPartControllerList.Add(InitEquipPartUIController(m_equipItem4));
	}

	private GuildBuildHeroEquipLeftPanelItemUIController InitSideHeroIconUIController(GameObject p1)
	{
		GuildBuildHeroEquipLeftPanelItemUIController guildBuildHeroEquipLeftPanelItemUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildHeroEquipLeftPanelItemUIController>(p1);
		guildBuildHeroEquipLeftPanelItemUIController.SetButtonClickListener("m_buttonEx", OnSideHeroIconClick);
		return guildBuildHeroEquipLeftPanelItemUIController;
	}

	private GuildBuildHeroEquipPartUIController InitEquipPartUIController(GameObject p1)
	{
		GuildBuildHeroEquipPartUIController guildBuildHeroEquipPartUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildHeroEquipPartUIController>(p1);
		guildBuildHeroEquipPartUIController.SetButtonClickListener("m_buttonEx", OnEquipPartIconClick);
		return guildBuildHeroEquipPartUIController;
	}

	private GuildBuildHeroEquipWeaponSouleUIController InitEquipWeaponUIController(GameObject p1)
	{
		GuildBuildHeroEquipWeaponSouleUIController guildBuildHeroEquipWeaponSouleUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildHeroEquipWeaponSouleUIController>(p1);
		guildBuildHeroEquipWeaponSouleUIController.EventOnSoulStoneClick = (Action<GuildBuildHeroEquipWeaponSouleUIController>)Delegate.Combine(guildBuildHeroEquipWeaponSouleUIController.EventOnSoulStoneClick, new Action<GuildBuildHeroEquipWeaponSouleUIController>(OnWeaponSouleIconClick));
		return guildBuildHeroEquipWeaponSouleUIController;
	}

	private void OnSideHeroIconClick(UIControllerBase p1)
	{
		GuildBuildHeroEquipLeftPanelItemUIController guildBuildHeroEquipLeftPanelItemUIController = p1 as GuildBuildHeroEquipLeftPanelItemUIController;
		if (!guildBuildHeroEquipLeftPanelItemUIController)
		{
			return;
		}
		foreach (GuildBuildHeroEquipLeftPanelItemUIController leftPanelItemController in m_leftPanelItemControllerList)
		{
			if (leftPanelItemController == guildBuildHeroEquipLeftPanelItemUIController)
			{
				leftPanelItemController.SetToSelected(p1: true);
			}
			else
			{
				leftPanelItemController.SetToSelected(p1: false);
			}
		}
		if (EventOnSideHeroIconClick != null)
		{
			EventOnSideHeroIconClick(guildBuildHeroEquipLeftPanelItemUIController);
		}
	}

	private void OnEquipPartIconClick(UIControllerBase p1)
	{
	}

	private void OnWeaponSouleIconClick(GuildBuildHeroEquipWeaponSouleUIController p1)
	{
	}
}
