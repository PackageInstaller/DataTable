using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardSimpleShortItemUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodShortCardPrefab.prefab";

	private int m_cardId;

	private bool m_have;

	public Action<int> EventOnDetailButtonClick;

	public Action<int> EventOnButtonClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Root/CategoryStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./Root/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./Root/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillRarityStateCtrl;

	[AutoBind("./Root/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_characterRarityStateCtrl;

	[AutoBind("./Root/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterRarityStateCtrl;

	[AutoBind("./Root/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./Root/CharacterGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Root/MonsterGroup/MonsterImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_monsterImage;

	[AutoBind("./Root/CharacterGroup/PropertyGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_characterPropertyDummy;

	[AutoBind("./Root/TipsButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_detailButton;

	[AutoBind("./Root/SkillGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillHaveStateCtrl;

	[AutoBind("./Root/CharacterGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_characterHaveStateCtrl;

	[AutoBind("./Root/MonsterGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterHaveStateCtrl;

	[AutoBind("./Root/TipsButton/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailButtonStateCtrl;

	public static SouShenCardSimpleShortItemUIController CreateUIController(Transform p1)
	{
		return UIUtility.CreateUIController<SouShenCardSimpleShortItemUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodShortCardPrefab.prefab", p1);
	}

	public void Init()
	{
		EventOnDetailButtonClick = null;
		EventOnButtonClick = null;
		if (null != m_detailButton)
		{
			m_detailButton.OnClick.RemoveListener(OnDetailButtonClick);
			m_detailButton.OnClick.AddListener(OnDetailButtonClick);
		}
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1, bool p2 = false, bool p3 = true, bool p4 = true, bool p5 = false)
	{
		m_detailButton.SetActiveSafely(p3);
		m_have = p4;
		m_cardId = p1;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		if (configDataSouShenCardInfo != null)
		{
			m_costText.text = (configDataSouShenCardInfo.InitCost / 100).ToString();
			switch (configDataSouShenCardInfo.CardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				UpdateCharacterCard(p5);
				break;
			case SouShenCardType.SouShenCardType_Monster:
				UpdateMonsterCard();
				break;
			case SouShenCardType.SouShenCardType_Spell:
				UpdateSkillCard();
				break;
			}
			m_detailButtonStateCtrl.SetToUIStateExtra(m_have ? "Normal" : "Gray");
		}
	}

	public void SetCostText(int p1)
	{
		m_costText.text = p1.ToString();
	}

	private void UpdateSkillCard()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		m_typeStateCtrl.SetToUIStateExtra("Skill");
		m_skillImage.sprite = AssetUtility.GetSprite(configDataSouShenCardInfo.RealIcon);
		m_skillHaveStateCtrl.SetToUIStateExtra(m_have ? "Normal" : "Gray");
		m_skillRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity));
	}

	private void UpdateCharacterCard(bool p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenCharacterCardInfo.CharacterId);
		m_typeStateCtrl.SetToUIStateExtra("Character");
		m_heroImage.sprite = (p1 ? UIUtility.GetHeadIconWithSkin(configDataSouShenCharacterCardInfo.CharacterId) : AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath()));
		ActorSignCareerCtrl.SetInfo(configDataCharacterInfo.ID, m_characterPropertyDummy);
		m_characterHaveStateCtrl.SetToUIStateExtra(m_have ? "Normal" : "Gray");
		m_characterRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity, configDataCharacterInfo.ID));
	}

	private void UpdateMonsterCard()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_cardId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenMonsterCardInfo.CharacterId);
		m_typeStateCtrl.SetToUIStateExtra("Monster");
		string realIcon = configDataSouShenCardInfo.RealIcon;
		m_monsterImage.sprite = AssetUtility.GetSprite((!string.IsNullOrEmpty(realIcon)) ? realIcon : configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		m_monsterHaveStateCtrl.SetToUIStateExtra(m_have ? "Normal" : "Gray");
		m_monsterRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity));
	}

	private void OnDetailButtonClick()
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(m_cardId);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_cardId);
		}
	}
}
