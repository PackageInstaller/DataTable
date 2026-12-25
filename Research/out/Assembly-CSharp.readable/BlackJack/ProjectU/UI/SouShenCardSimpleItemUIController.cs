using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardSimpleItemUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodCardPrefab.prefab";

	private int m_cardId;

	private const string m_normalState = "Normal";

	private const string m_replaceState = "Replace";

	private const string m_gotState = "Got";

	private const string m_frontDarkState = "FrontDark";

	public Action<int> EventOnDetailButtonClick;

	public Action<int> EventOnButtonClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./CategoryStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./SkillGroup/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./CharacterGroup/CharacterNameGroup/CharacterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_characterNameText;

	[AutoBind("./MonsterGroup/MonsterNameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_monsterNameText;

	[AutoBind("./CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillRarityStateCtrl;

	[AutoBind("./CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_characterRarityStateCtrl;

	[AutoBind("./MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterRarityStateCtrl;

	[AutoBind("./SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./CharacterGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./MonsterGroup/MonsterImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_monsterImage;

	[AutoBind("./SkillGroup/DescriptionGroup/LeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillTypeText;

	[AutoBind("./SkillGroup/DescriptionGroup/RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillEffectText;

	[AutoBind("./MonsterGroup/DescriptionGroup/LeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterTypeText;

	[AutoBind("./MonsterGroup/DescriptionGroup/RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterEffectText;

	[AutoBind("./CharacterGroup/PropertyGroup/OccupationImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_characterCareerImage;

	[AutoBind("./CharacterGroup/PropertyGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_characterPropertyImage;

	[AutoBind("./CharacterGroup/PropertyGroup/LLRJobEffect", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_lLRJobEffect;

	[AutoBind("./CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailButton;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTipObj;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_selectGroup;

	public static SouShenCardSimpleItemUIController CreateUIController(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodCardPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		SouShenCardSimpleItemUIController souShenCardSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleItemUIController>(gameObject);
		souShenCardSimpleItemUIController.Init();
		return souShenCardSimpleItemUIController;
	}

	public void Init()
	{
		EventOnDetailButtonClick = null;
		EventOnButtonClick = null;
		SetButtonClickListener("m_detailButton", OnDetailButtonClick);
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1, bool p2 = false, bool p3 = true, int? p4 = null)
	{
		SetSelectState(p1: false);
		m_stateCtrl.SetToUIStateExtra("Normal");
		m_newTipObj.SetActiveSafely(p2);
		m_detailButton.SetActiveSafely(p3);
		m_cardId = p1;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		if (configDataSouShenCardInfo != null)
		{
			m_costText.text = (p4.HasValue ? p4.Value.ToString() : (configDataSouShenCardInfo.InitCost / 100).ToString());
			switch (configDataSouShenCardInfo.CardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				UpdateCharacterCard();
				break;
			case SouShenCardType.SouShenCardType_Monster:
				UpdateMonsterCard();
				break;
			case SouShenCardType.SouShenCardType_Spell:
				UpdateSkillCard();
				break;
			}
		}
	}

	private void UpdateSkillCard()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(m_cardId);
		m_typeStateCtrl.SetToUIStateExtra("Skill");
		m_skillRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity));
		m_skillImage.sprite = AssetUtility.GetSprite(configDataSouShenCardInfo.RealIcon);
		m_skillNameText.text = configDataSouShenCardInfo.Name;
		m_skillTypeText.text = configDataSouShenSpellCardInfo.EffectTypeName;
		m_skillEffectText.text = configDataSouShenSpellCardInfo.EffectName;
	}

	private void UpdateCharacterCard()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenCharacterCardInfo.CharacterId);
		m_typeStateCtrl.SetToUIStateExtra("Character");
		m_characterRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity, configDataSouShenCharacterCardInfo.CharacterId));
		m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(configDataSouShenCharacterCardInfo.CharacterId);
		m_characterNameText.text = configDataSouShenCardInfo.Name;
		m_characterCareerImage.sprite = AssetUtility.GetSprite(CommonUtility.GetCareerPath(configDataCharacterInfo.Career));
		m_characterPropertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID));
		m_lLRJobEffect.SetActiveSafely(CharacterUtil.IsURLCollectionChr(m_cardId));
	}

	private void UpdateMonsterCard()
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(m_cardId);
		if (configDataSouShenMonsterCardInfo == null)
		{
			Debug.LogError("monsterCardInfo == null: " + m_cardId);
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenMonsterCardInfo.CharacterId);
		m_typeStateCtrl.SetToUIStateExtra("Monster");
		m_monsterRarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataSouShenCardInfo.Rarity));
		string realIcon = configDataSouShenCardInfo.RealIcon;
		m_monsterImage.sprite = AssetUtility.GetSprite((!string.IsNullOrEmpty(realIcon)) ? realIcon : configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		m_monsterNameText.text = configDataSouShenCardInfo.Name;
		m_monsterTypeText.text = configDataSouShenMonsterCardInfo.CardTypeName;
		m_monsterEffectText.text = configDataSouShenMonsterCardInfo.CardEffectName;
	}

	public void SetNormalState()
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
	}

	public void SetReplaceState()
	{
		m_stateCtrl.SetToUIStateExtra("Replace");
	}

	public void SetGotState(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Got" : "Normal");
	}

	public void SetDarkState()
	{
		m_stateCtrl.SetToUIStateExtra("FrontDark");
	}

	public void SetSelectState(bool p1)
	{
		m_selectGroup.SetActiveSafely(p1);
	}

	private void OnDetailButtonClick(UIControllerBase p1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(m_cardId);
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_cardId);
		}
	}
}
