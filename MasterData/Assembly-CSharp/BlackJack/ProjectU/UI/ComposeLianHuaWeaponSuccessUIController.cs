using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaWeaponSuccessUIController : UIControllerBase
{
	private ConfigDataWeaponGradeInfo m_preGradeInfo;

	private ConfigDataWeaponGradeInfo m_curGradeInfo;

	private List<ComposeLianHuaWeaponPropUIController> m_propCtrlList = new List<ComposeLianHuaWeaponPropUIController>();

	private bool m_hasNewProp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSuccessStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_composeSuccessCloseButton;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/HP", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hP;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_newPropRect;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/SkillGroup/SkillIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skillIcon1;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/SkillGroup/SkillIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skillIcon2;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/SkillGroup/ArrowImage (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/LevelItem/AttributeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeText1;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/LevelItem/AttributeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeText2;

	[AutoBind("./Detail/DescGroup/PropretyGroup/Group/ScrollRect/ViewPort/Content/LevelItem/AttributeText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attributeText3;

	[AutoBind("./Detail/WeaponIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_weaponImage;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./Detail/ItemGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponNameText;

	public void ShowWeaponSuccess(StaticActor _1)
	{
		m_composeSuccessStateCtrl.SetToUIStateExtra("Show");
		WeaponInfo weaponInfo = _1._0024HMd();
		int grade = weaponInfo.Grade;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024siC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo2 = (m_preGradeInfo = weaponInfo.Config.GradeInfos.get_Item(grade - 1));
		m_curGradeInfo = configDataWeaponGradeInfo;
		m_hasNewProp = false;
		m_weaponNameText.text = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		if (!string.IsNullOrEmpty(configDataWeaponGradeInfo.Image))
		{
			m_weaponImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Image);
		}
		UIUtility.SetRareImg(m_qualityImage, configDataWeaponGradeInfo.Rarity);
		UpdateSkill(configDataWeaponGradeInfo2, configDataWeaponGradeInfo);
		UpdateAttribute();
		UpdateProp(weaponInfo);
		m_newPropRect.SetActiveSafely(m_hasNewProp);
	}

	private void UpdateSkill(ConfigDataWeaponGradeInfo _1, ConfigDataWeaponGradeInfo _1)
	{
		m_skillIcon1.SetActiveSafely(_1: false);
		m_arrowImage.SetActiveSafely(_1: false);
		if (_1.ReplaceSkillId > 0)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(_1.ReplaceSkillId, _1.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			m_skillIcon1.GetComponent<Image>().sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
			m_skillIcon1.SetActiveSafely(_1: true);
			m_arrowImage.SetActiveSafely(_1: true);
		}
		m_skillIcon2.SetActiveSafely(_1: false);
		if (_1.ReplaceSkillId > 0)
		{
			SkillUIInfo skillUIInfo2 = new SkillUIInfo(_1.ReplaceSkillId, _1.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			m_skillIcon2.GetComponent<Image>().sprite = AssetUtility.GetSprite(skillUIInfo2.m_icon);
			m_skillIcon2.SetActiveSafely(_1: true);
			m_hasNewProp = true;
		}
	}

	private void UpdateProp(WeaponInfo _1)
	{
		int enhanceLevel = _1.EnhanceLevel;
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(enhanceLevel);
		int num = ((configDataWeaponEnhanceInfo.Properties.Count > 0) ? configDataWeaponEnhanceInfo.Properties.get_Item(0).Value : 0);
		int weaponHpMax = WeaponUtils.GetWeaponHpMax(m_preGradeInfo.Porperties, num);
		int weaponHpMax2 = WeaponUtils.GetWeaponHpMax(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(0).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_HpBaseMax, weaponHpMax, weaponHpMax2);
		weaponHpMax = WeaponUtils.GetWeaponPhyDef(m_preGradeInfo.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponPhyDef(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(1).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_PhysicDefendWeapon_F, weaponHpMax, weaponHpMax2);
		weaponHpMax = WeaponUtils.GetWeaponMagicDef(m_preGradeInfo.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponMagicDef(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(2).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_MagicDefendWeapon_F, weaponHpMax, weaponHpMax2);
		weaponHpMax = WeaponUtils.GetWeaponAttack(m_preGradeInfo.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponAttack(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(3).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_Attack_F, weaponHpMax, weaponHpMax2);
		weaponHpMax = WeaponUtils.GetWeaponSprite(m_preGradeInfo.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponSprite(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(4).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_SpiritWeapon_F, weaponHpMax, weaponHpMax2);
		weaponHpMax = WeaponUtils.GetCriticalRate(m_preGradeInfo.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetCriticalRate(m_curGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(5).ShowProp(weaponHpMax != 0 && weaponHpMax != weaponHpMax2, PropertiesId.PropertiesId_CriticalRateWeapon_F, weaponHpMax, weaponHpMax2);
	}

	private void UpdateAttribute()
	{
		Text[] array = new Text[3] { m_attributeText1, m_attributeText2, m_attributeText3 };
		for (int i = 0; i < array.Length; i++)
		{
			Text text = array[i];
			string text2 = "";
			bool flag = false;
			switch (i)
			{
			case 0:
				_ = m_curGradeInfo.ActorBuffId1;
				text2 = ConfigDataUtils._0024MGb(m_curGradeInfo.BuffId1DesStrKey);
				flag = m_curGradeInfo.ActorBuffId1 != m_preGradeInfo.ActorBuffId1;
				break;
			case 1:
				_ = m_curGradeInfo.ActorBuffId2;
				text2 = ConfigDataUtils._0024MGb(m_curGradeInfo.BuffId2DesStrKey);
				flag = m_curGradeInfo.ActorBuffId2 != m_preGradeInfo.ActorBuffId2;
				break;
			default:
				_ = m_curGradeInfo.ActorBuffId3;
				text2 = ConfigDataUtils._0024MGb(m_curGradeInfo.BuffId3DesStrKey);
				flag = m_curGradeInfo.ActorBuffId3 != m_preGradeInfo.ActorBuffId3;
				break;
			}
			UpdateSingleAttribute(text, flag, text2);
			if (flag)
			{
				m_hasNewProp = true;
			}
		}
	}

	private void UpdateSingleAttribute(Text _1, bool _1, string _1)
	{
		if (_1)
		{
			_1.SetActiveSafely(_1: true);
			_1.text = _1;
		}
		else
		{
			_1.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_composeSuccessCloseButton.onClick.AddListener(OnComposeSuccessCloseCb);
		m_skillIcon1.onClick.AddListener(() =>
		{
			ShowSkillIcon(m_preGradeInfo);
		});
		m_skillIcon2.onClick.AddListener(() =>
		{
			ShowSkillIcon(m_curGradeInfo);
		});
		GameObject[] array = new GameObject[6] { m_hP, m_aT, m_dF, m_mG, m_mD, m_cR };
		for (int num = 0; num < array.Length; num++)
		{
			ComposeLianHuaWeaponPropUIController item = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaWeaponPropUIController>(array[num]);
			m_propCtrlList.Add(item);
		}
	}

	private void OnComposeSuccessCloseCb()
	{
		m_composeSuccessStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_composeSuccessStateCtrl.SetActiveSafely(_1: false);
		});
	}

	private void ShowSkillIcon(ConfigDataWeaponGradeInfo _1)
	{
	}
}
