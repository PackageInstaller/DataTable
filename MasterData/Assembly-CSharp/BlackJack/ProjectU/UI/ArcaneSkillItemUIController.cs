using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArcaneSkillItemUIController : MonoBehaviour
{
	public Image m_heroImage;

	public Text m_heroNameTxt;

	public CommonUIStateController m_heroRarity;

	public Transform m_skillIconParent;

	private int m_charId;

	private void Awake()
	{
		m_heroRarity = transform.Find("HeroItem").GetComponent<CommonUIStateController>();
		m_heroImage = transform.Find("HeroItem/Image").GetComponent<Image>();
		m_heroNameTxt = transform.Find("HeroItem/Text").GetComponent<Text>();
		m_skillIconParent = transform.Find("ItemGroup");
		if (m_skillIconParent.childCount > 0)
		{
			m_skillIconParent.GetChild(0).GetComponent<ButtonEx>().OnClick.AddListener(OnSkill1BtnClick);
		}
		if (m_skillIconParent.childCount > 1)
		{
			m_skillIconParent.GetChild(1).GetComponent<ButtonEx>().OnClick.AddListener(OnSkill2BtnClick);
		}
		if (m_skillIconParent.childCount > 2)
		{
			m_skillIconParent.GetChild(2).GetComponent<ButtonEx>().OnClick.AddListener(OnSkill3BtnClick);
		}
	}

	public void UpdateInfo(int _1)
	{
		m_charId = _1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		m_heroImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(_1));
		m_heroNameTxt.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		CommonUIStateController heroRarity = m_heroRarity;
		string text;
		if (configDataCharacterInfo.Rarity == Rarity.Rarity_SSR)
		{
			text = "SSR";
		}
		else
		{
			text = ((configDataCharacterInfo.Rarity == Rarity.Rarity_SR) ? "SR" : "R");
		}
		heroRarity.SetToUIStateExtra(text);
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return;
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_skillIconParent.gameObject, configDataInnerForceCharacterInfo.ArcaneSkills.Count);
		int num = Mathf.Min(configDataInnerForceCharacterInfo.ArcaneSkills.Count, m_skillIconParent.childCount);
		for (int i = 0; i < num; i++)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(i));
			if (configDataInnerForceArcaneSkillInfo != null)
			{
				SkillUIInfo skillUIInfo = new SkillUIInfo(configDataInnerForceArcaneSkillInfo.Skill2, configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				m_skillIconParent.GetChild(i).Find("Image").GetComponent<Image>()
					.sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
				m_skillIconParent.GetChild(i).Find("Text").GetComponent<Text>()
					.text = skillUIInfo.m_name;
			}
		}
	}

	private void OnSkill1BtnClick()
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		if (configDataInnerForceCharacterInfo != null && configDataInnerForceCharacterInfo.ArcaneSkills.Count >= 1)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(0));
			if (configDataInnerForceArcaneSkillInfo != null)
			{
				CommonSkillDescUITask.StartUITask(configDataInnerForceArcaneSkillInfo.Skill2, configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			}
		}
	}

	private void OnSkill2BtnClick()
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		if (configDataInnerForceCharacterInfo != null && configDataInnerForceCharacterInfo.ArcaneSkills.Count >= 2)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(1));
			if (configDataInnerForceArcaneSkillInfo != null)
			{
				CommonSkillDescUITask.StartUITask(configDataInnerForceArcaneSkillInfo.Skill2, configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			}
		}
	}

	private void OnSkill3BtnClick()
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		if (configDataInnerForceCharacterInfo != null && configDataInnerForceCharacterInfo.ArcaneSkills.Count >= 3)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(2));
			if (configDataInnerForceArcaneSkillInfo != null)
			{
				CommonSkillDescUITask.StartUITask(configDataInnerForceArcaneSkillInfo.Skill2, configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			}
		}
	}
}
