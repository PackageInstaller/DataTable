using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSouShenHandItemInternalUI : UIControllerBase
{
	public BattleCardInstanceInfo m_cardInstanceInfo;

	public bool m_isHandCard;

	[AutoBind("./Root/FX", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_holdHighLightEfx;

	[AutoBind("./Root/CategoryStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardTypeUIState;

	[AutoBind("./Root/TipsButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_tipsButton;

	[AutoBind("./Root/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costManaNumText;

	[AutoBind("./Root/IconGroup/MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_manaState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./Root/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_charRarityUIState;

	[AutoBind("./Root/CharacterGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Root/CharacterGroup/PropertyGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_charPropertyDummy;

	[AutoBind("./Root/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterRarityUiState;

	[AutoBind("./Root/MonsterGroup/MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./Root/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_spellRarityUiState;

	[AutoBind("./Root/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spellImage;

	[AutoBind("./Root/IconGroup/Effectstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_costNumUIState;

	[AutoBind("./Root/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	public const string m_cardItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodShortCardPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(() =>
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.SouShenBattleHandCardOnClick, m_cardInstanceInfo);
		});
	}

	public static BattleSouShenHandItemInternalUI Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleSouShenHandItemInternalUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodShortCardPrefab.prefab"), _1));
	}

	public void RefreshUI(BattleCardInstanceInfo _1, bool _1)
	{
		m_cardInstanceInfo = _1;
		m_isHandCard = _1;
		RefreshCostManaUI(_1: true);
		switch (m_cardInstanceInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			RefreshCharUI();
			break;
		case SouShenCardType.SouShenCardType_Monster:
			RefreshMonstorUI();
			break;
		case SouShenCardType.SouShenCardType_Spell:
			RefreshSpellUI();
			break;
		}
	}

	public void RefreshCostManaUI(bool _1)
	{
		int num = BattleCardGameHelper.CardGameCurrentCostLeft();
		int currentCostManaInView = m_cardInstanceInfo.CurrentCostManaInView;
		m_costManaNumText.text = currentCostManaInView.ToString();
		m_costNumUIState.SetToUIStateExtra(GetUpDateManaCostState(), _1);
		if (!m_isHandCard)
		{
			m_manaState.SetToUIStateExtra("Normal", true);
		}
		else
		{
			m_manaState.SetToUIStateExtra((currentCostManaInView <= num) ? "Normal" : "Gray", true);
		}
	}

	public void SetAsFatigueDamageCard()
	{
		m_costGroup.SetActiveSafely(_1: false);
		m_cardTypeUIState.SetToUIStateExtra("HunFuSanJIn", true);
	}

	public UIProcess PlayUpdateCostManaProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_costNumUIState, GetUpDateManaCostState(), false, true));
	}

	private string GetUpDateManaCostState()
	{
		int currentCostManaInView = m_cardInstanceInfo.CurrentCostManaInView;
		int originalCostMana = m_cardInstanceInfo.OriginalCostMana;
		if (currentCostManaInView == originalCostMana)
		{
			return "Normal";
		}
		if (currentCostManaInView > originalCostMana)
		{
			return "Increase";
		}
		return "Reduce";
	}

	private void RefreshCharUI()
	{
		m_cardTypeUIState.SetToUIStateExtra("Character", true);
		ConfigDataSouShenCardInfo cardInfoConfig = m_cardInstanceInfo.CardInfoConfig;
		ConfigDataSouShenCharacterCardInfo charCardConfig = m_cardInstanceInfo.CharCardConfig;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charCardConfig.CharacterId);
		switch (cardInfoConfig.Rarity)
		{
		case Rarity.Rarity_R:
			m_charRarityUIState.SetToUIStateExtra("R", true);
			break;
		case Rarity.Rarity_SR:
			m_charRarityUIState.SetToUIStateExtra("SR", true);
			break;
		case Rarity.Rarity_SSR:
			m_charRarityUIState.SetToUIStateExtra("SSR", true);
			break;
		}
		if (m_cardInstanceInfo.CardLogicObj._0024ULA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
		{
			m_heroImage.sprite = Singleton<LoaderManager>.Instance.GetResource(UIUtility.GetPlayerSmallHeadIconImageName(charCardConfig.CharacterId, souShenCharacterSimpleCardInfo.SkinId)) as Sprite;
		}
		else
		{
			Debug.LogError($"找不到simpleCardInfo cardConfigId:{cardInfoConfig.ID}");
		}
		ActorSignCareerCtrl.SetInfo(configDataCharacterInfo.ID, m_charPropertyDummy);
	}

	private void RefreshMonstorUI()
	{
		m_cardTypeUIState.SetToUIStateExtra("Monster", true);
		ConfigDataSouShenCardInfo cardInfoConfig = m_cardInstanceInfo.CardInfoConfig;
		switch (cardInfoConfig.Rarity)
		{
		case Rarity.Rarity_R:
			m_monsterRarityUiState.SetToUIStateExtra("R", true);
			break;
		case Rarity.Rarity_SR:
			m_monsterRarityUiState.SetToUIStateExtra("SR", true);
			break;
		case Rarity.Rarity_SSR:
			m_monsterRarityUiState.SetToUIStateExtra("SSR", true);
			break;
		}
		m_monsterImage.sprite = Singleton<LoaderManager>.Instance.GetResource(cardInfoConfig.RealIcon) as Sprite;
	}

	private void RefreshSpellUI()
	{
		m_cardTypeUIState.SetToUIStateExtra("Skill", true);
		ConfigDataSouShenCardInfo cardInfoConfig = m_cardInstanceInfo.CardInfoConfig;
		switch (cardInfoConfig.Rarity)
		{
		case Rarity.Rarity_R:
			m_spellRarityUiState.SetToUIStateExtra("R", true);
			break;
		case Rarity.Rarity_SR:
			m_spellRarityUiState.SetToUIStateExtra("SR", true);
			break;
		case Rarity.Rarity_SSR:
			m_spellRarityUiState.SetToUIStateExtra("SSR", true);
			break;
		}
		m_spellImage.sprite = Singleton<LoaderManager>.Instance.GetResource(cardInfoConfig.RealIcon) as Sprite;
	}
}
