using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardDetailPanelUIController : UIControllerBase
{
	private int m_cardId;

	private int m_groupId;

	private StaticActor m_actor;

	private SouShenCharacterCard m_characterInfo;

	private bool m_isNpcCard;

	private List<SouShenCardDetailSkillUIController> m_skillItemList = new List<SouShenCardDetailSkillUIController>();

	private List<SouShenCardDetailSkillUIController> m_monsterSkillItemList = new List<SouShenCardDetailSkillUIController>();

	public Action<int, SkillTypeEnum> EventOnSkillClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./DetailGroup/JobGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyRoot;

	[AutoBind("./DetailGroup/NameGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./DetailGroup/JobGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	[AutoBind("./DetailGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./SkillGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellNameText;

	[AutoBind("./DetailGroup/JobGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobTxt;

	[AutoBind("./DetailGroup/JobGroup/CategoryText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeTxt;

	[AutoBind("./DetailGroup/JobGroup/RangeText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackDistanceTxt;

	[AutoBind("./DetailGroup/JobGroup/MoveText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveDistanceTxt;

	[AutoBind("./TalentGroup/SkillPrefab/SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentIcon;

	[AutoBind("./TalentGroup/SkillPrefab/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_talentNameText;

	[AutoBind("./TalentGroup/SkillPrefab/DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_talentDescText;

	[AutoBind("./CecretGroup/SkillPrefab/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillItemRoot;

	[AutoBind("./CecretGroup02/SkillPrefab/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterSkillItemRoot;

	[AutoBind("./CecretGroup/SkillPrefab/FeeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroCostText;

	[AutoBind("./CecretGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroSkillStateCtrl;

	[AutoBind("./CecretGroup/SkillPrefab/SkillGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeSkillButton;

	[AutoBind("./CharacteristicGroup/SkillPrefab/DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_effectDescText;

	[AutoBind("./DetailGroup/FireGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterCostText;

	[AutoBind("./SkillGroup/FireGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillCostText;

	[AutoBind("./SkillGroup/DetailGroup/01/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellTypeText;

	[AutoBind("./SkillGroup/DetailGroup/02/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellCdText;

	[AutoBind("./SkillGroup/DetailGroup/03/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellSkillSelectRangeText;

	[AutoBind("./SkillGroup/DetailGroup/04/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellSkillRangeText;

	[AutoBind("./SkillGroup/DetailGroup/01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spellTypeRoot;

	[AutoBind("./SkillGroup/DetailGroup/02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spellCdRoot;

	[AutoBind("./SkillGroup/DetailGroup/03", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spellSkillSelectRangeRoot;

	[AutoBind("./SkillGroup/DetailGroup/04", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spellSkillRangeRoot;

	[AutoBind("./CecretGroup/SkillPrefab/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillCostDescButton;

	[AutoBind("./CharacteristicGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterEffectDescStateCtrl;

	private int CharacterId => ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId)?.CharacterId ?? ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_cardId)?.CharacterId ?? 0;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItemList.Clear();
		foreach (GameObject child in m_skillItemRoot.GetChildren())
		{
			if (child.transform.name.Contains("Skill"))
			{
				SouShenCardDetailSkillUIController souShenCardDetailSkillUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardDetailSkillUIController>(child);
				souShenCardDetailSkillUIController.Init();
				souShenCardDetailSkillUIController.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(souShenCardDetailSkillUIController.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillClick));
				m_skillItemList.Add(souShenCardDetailSkillUIController);
			}
		}
		m_monsterSkillItemList.Clear();
		foreach (GameObject child2 in m_monsterSkillItemRoot.GetChildren())
		{
			if (child2.transform.name.Contains("Skill"))
			{
				SouShenCardDetailSkillUIController souShenCardDetailSkillUIController2 = GameObjectUtility.AddControllerToGameObject<SouShenCardDetailSkillUIController>(child2);
				souShenCardDetailSkillUIController2.Init();
				souShenCardDetailSkillUIController2.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(souShenCardDetailSkillUIController2.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillClick));
				m_monsterSkillItemList.Add(souShenCardDetailSkillUIController2);
			}
		}
		if (m_talentDescText != null)
		{
			m_talentDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		if (m_effectDescText != null)
		{
			m_effectDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void UpdatePanel(int p1, int p2, StaticActor p3, SouShenCharacterCard p4, bool p5)
	{
		m_groupId = p1;
		m_actor = p3;
		m_cardId = p2;
		m_characterInfo = p4;
		m_isNpcCard = p5;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
		if (configDataSouShenCardInfo != null)
		{
			switch (configDataSouShenCardInfo.CardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				m_typeStateCtrl.SetToUIStateExtra("Hero");
				RefreshProfession();
				RefreshProperty();
				RefreshTalent();
				RefreshSkill();
				break;
			case SouShenCardType.SouShenCardType_Monster:
				m_typeStateCtrl.SetToUIStateExtra("Category");
				RefreshProfession();
				RefreshProperty();
				RefreshCardEffect();
				RefreshMonsterTalent();
				break;
			case SouShenCardType.SouShenCardType_Spell:
				m_typeStateCtrl.SetToUIStateExtra("Skill");
				RefreshSpellInfo();
				RefreshTalent();
				break;
			}
		}
	}

	private void RefreshProperty()
	{
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		PropertiesId[] array2 = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpBaseMax,
			PropertiesId.PropertiesId_AttackBase,
			PropertiesId.PropertiesId_PhysicDefendBase,
			PropertiesId.PropertiesId_SpiritBase,
			PropertiesId.PropertiesId_MagicDefendBase,
			PropertiesId.PropertiesId_CriticalRateBase_S
		};
		for (int i = 0; i < m_propertyRoot.transform.childCount; i++)
		{
			Transform child = m_propertyRoot.transform.GetChild(i);
			child.SetActiveSafely(i < array.Length);
			if (i >= array.Length)
			{
				continue;
			}
			CharacterAttributeUIController characterAttributeUIController = child.GetComponent<CharacterAttributeUIController>();
			if (characterAttributeUIController == null)
			{
				characterAttributeUIController = GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(child.gameObject);
			}
			if (characterAttributeUIController != null)
			{
				if (m_actor != null)
				{
					characterAttributeUIController.UpdateAttributeItem(array[i], m_actor);
					continue;
				}
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(CharacterId);
				characterAttributeUIController.UpdateAttributeItem(array2[i], configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
			}
		}
	}

	private void RefreshSpellInfo()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		m_spellNameText.text = configDataSouShenCardInfo.Name;
		m_skillCostText.text = (configDataSouShenCardInfo.InitCost / 100).ToString();
		SouShenUIUtility.ShowSkillDescByInfoTool(m_cardId, m_spellCdText, m_spellTypeText, m_spellSkillRangeText, m_spellSkillSelectRangeText, m_spellCdRoot, m_spellTypeRoot, m_spellSkillRangeRoot, m_spellSkillSelectRangeRoot);
	}

	private void RefreshProfession()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(CharacterId);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataActorSignInfo != null)
		{
			m_propertyIcon.sprite = AssetUtility.GetSprite(configDataActorSignInfo.RectIconPath);
		}
		m_nameText.text = configDataCharacterInfo.Name;
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
		{
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			if (configDataCareerInfo != null)
			{
				m_jobIcon.sprite = AssetUtility.GetSprite(configDataCareerInfo.RectIconPath);
				m_jobTxt.text = ConfigDataUtils._0024Shb(configDataCareerInfo.NameStrKey);
			}
		}
		else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
		{
			m_jobIcon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/SearchGodImage_ABS/Bianzu_35.png@Bianzu_35");
			m_jobTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenMonsterCardCareerName);
			m_monsterCostText.text = (configDataSouShenCardInfo.InitCost / 100).ToString();
		}
		ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		if (m_actor != null)
		{
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_actor._0024Und();
			if (configDataSkillRangeInfo != null)
			{
				m_attackTypeTxt.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.AttackTypeNameStrKey);
				m_attackDistanceTxt.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
				m_moveDistanceTxt.text = ((int)(long)m_actor._0024sgC() / 1000).ToString();
			}
		}
		else
		{
			ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(SkillRangeInfoHelper.GetCommonSkillSelectFormByAdditionalRange(ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId).GridSelectFormType, GetPropertyValue(PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D, configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0))));
			if (skillRangeInfoBySkillFormType != null)
			{
				m_attackTypeTxt.text = ConfigDataUtils._0024Shb(skillRangeInfoBySkillFormType.AttackTypeNameStrKey);
				m_attackDistanceTxt.text = ConfigDataUtils._0024Shb(skillRangeInfoBySkillFormType.CommonSkillSelectRangeStrKey);
			}
			m_moveDistanceTxt.text = (GetPropertyValue(PropertiesId.PropertiesId_MovePointBaseMax, configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0)) / 1000).ToString();
		}
	}

	private void RefreshTalent()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(m_cardId);
			m_talentIcon.sprite = AssetUtility.GetSprite(configDataSouShenCardInfo.RealIcon);
			m_talentNameText.text = configDataSouShenSpellCardInfo.EffectName;
			m_talentDescText.SetContentText(configDataSouShenSpellCardInfo.EffectDesc);
			return;
		}
		int talentSkillId = GetTalentSkillId();
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(talentSkillId);
		if (configDataPassiveSkillInfo != null)
		{
			m_talentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			m_talentNameText.text = configDataPassiveSkillInfo.Name;
			m_talentDescText.SetContentText(configDataPassiveSkillInfo.Desc);
		}
	}

	private void RefreshCardEffect()
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId).CardType == SouShenCardType.SouShenCardType_Monster)
		{
			ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_cardId);
			m_effectDescText.SetContentText(configDataSouShenMonsterCardInfo.CardEffectDesc);
			m_monsterEffectDescStateCtrl.SetToUIStateExtra(string.IsNullOrEmpty(configDataSouShenMonsterCardInfo.CardEffectDesc) ? "Empty" : "Normal");
		}
	}

	private void RefreshSkill()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		m_heroSkillStateCtrl.SetToUIStateExtra((m_characterInfo != null) ? "Normal" : "Empty");
		if (m_characterInfo != null)
		{
			m_heroCostText.text = (m_characterInfo._0024SdD() / 100).ToString();
			List<int> list = new List<int>();
			list.AddRange(m_characterInfo.ActiveSkillIds);
			list.AddRange(m_characterInfo.PassiveSkillIds);
			for (int i = 0; i < m_skillItemList.Count; i++)
			{
				if (i < list.Count)
				{
					m_skillItemList.get_Item(i).SetActiveSafely(p2: true);
					m_skillItemList.get_Item(i).UpdateItem(list.get_Item(i), SBSectMechanismUIUtil.GetSkillType(list.get_Item(i)));
					m_skillItemList.get_Item(i).SetCostGroupActive(list.get_Item(i) != 0);
				}
				else
				{
					m_skillItemList.get_Item(i).SetActiveSafely(p2: true);
					m_skillItemList.get_Item(i).UpdateItem(0, SkillTypeEnum.PositiveSkill);
					m_skillItemList.get_Item(i).SetCostGroupActive(p1: false);
				}
			}
		}
		else
		{
			m_heroCostText.text = (configDataSouShenCardInfo.InitCost / 100).ToString();
		}
		m_changeSkillButton.SetActiveSafely(!m_isNpcCard);
	}

	private void RefreshMonsterTalent()
	{
		List<int> list = new List<int>();
		int talentSkillId = GetTalentSkillId();
		list.Add(talentSkillId);
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_cardId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenMonsterCardInfo.CharacterId);
		list.AddRange(configDataCharacterInfo.InitSkillIdList);
		list.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		for (int i = 0; i < m_monsterSkillItemList.Count; i++)
		{
			if (i < list.Count)
			{
				m_monsterSkillItemList.get_Item(i).SetActiveSafely(p2: true);
				m_monsterSkillItemList.get_Item(i).UpdateItem(list.get_Item(i), SBSectMechanismUIUtil.GetSkillType(list.get_Item(i)));
				m_monsterSkillItemList.get_Item(i).SetCostGroupActive(p1: false);
				m_monsterSkillItemList.get_Item(i).SetBackGroundActive(list.get_Item(i) != talentSkillId);
				if (list.get_Item(i) == talentSkillId)
				{
					m_monsterSkillItemList.get_Item(i).SetPassiveTag(p1: false);
				}
			}
			else
			{
				m_monsterSkillItemList.get_Item(i).SetActiveSafely(p2: true);
				m_monsterSkillItemList.get_Item(i).UpdateItem(0, SkillTypeEnum.PositiveSkill);
				m_monsterSkillItemList.get_Item(i).SetCostGroupActive(p1: false);
			}
		}
	}

	private int GetTalentSkillId()
	{
		switch (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId).CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
		{
			if (m_actor != null)
			{
				return m_actor._0024xpC();
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
			if (configDataCharacterInfo.StarSkillIdList.Count <= 0)
			{
				return 0;
			}
			return configDataCharacterInfo.StarSkillIdList.get_Item(0);
		}
		case SouShenCardType.SouShenCardType_Spell:
			return 0;
		default:
			return 0;
		}
	}

	private void OnSkillClick(int p1, SkillTypeEnum p2)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(p1, p2);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(p1, p2);
		}
	}

	private int GetPropertyValue(PropertiesId p1, int p2)
	{
		foreach (CommonPropertyInfo properties in ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(p2).PropertiesList)
		{
			if (properties.Id == p1)
			{
				return properties.Value;
			}
		}
		return 0;
	}
}
