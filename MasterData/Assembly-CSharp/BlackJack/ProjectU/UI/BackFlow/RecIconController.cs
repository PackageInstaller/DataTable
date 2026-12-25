using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class RecIconController : UIControllerBase
{
	private const string StateNormal = "Normal";

	private const string StateGray = "Gray";

	private ConfigDataItemInfo m_itemCfg;

	private int m_bigStarTotalLevelLimit;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconState;

	[AutoBind("./StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconTagState;

	[AutoBind("./StateGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./StateGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./Item/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemQualityImg;

	[AutoBind("./Item/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIconImg;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./HeroItem/QuailtyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroQualityImage;

	[AutoBind("./HeroItem/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroHeadImg;

	private string TagString
	{
		set
		{
			m_text1.SetTextSafely(value);
			m_text2.SetTextSafely(value);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void ShowHeroIcon(int p1, int p2)
	{
		m_iconState.SetToUIStateExtra("Hero");
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.Log("actor is null: " + p1);
			m_itemQualityImg.sprite = null;
			m_heroHeadImg.sprite = null;
			return;
		}
		UIUtility.SetSmallHeadIcon(m_heroHeadImg, m_heroQualityImage, p1);
		ConfigDataBackFlowRecommendItemInfo configDataBackFlowRecommendItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(p2);
		if (configDataBackFlowRecommendItemInfo == null)
		{
			m_iconTagState.SetActiveSafely(p2: false);
			return;
		}
		m_bigStarTotalLevelLimit = 59;
		CharConditionInfo charConditionInfo = configDataBackFlowRecommendItemInfo.CharConditions.Find((CharConditionInfo charConditionInfo2) => charConditionInfo2.CondType == CharacterConditionType.CharacterConditionType_BigStarStepTotalLevel);
		if (charConditionInfo != null)
		{
			m_bigStarTotalLevelLimit = charConditionInfo.P1;
		}
		UpdateHeroRecTag(configDataBackFlowRecommendItemInfo, staticActor);
	}

	public void ShowItemIcon(int p1)
	{
		m_iconState.SetToUIStateExtra("Item");
		m_itemCfg = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (m_itemCfg == null)
		{
			Debug.Log("itemConfig is null: " + p1);
			m_itemQualityImg.sprite = null;
			m_itemIconImg.sprite = null;
		}
		else
		{
			UIUtility.SetItemRarityIcon(m_itemQualityImg, m_itemCfg.ID, m_itemCfg.ItemType);
			UIUtility.SetItemIcon(m_itemIconImg, m_itemCfg.ID, m_itemCfg.ItemType);
		}
	}

	private void OnItemClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(m_itemCfg.ItemType, m_itemCfg.ID, gameObject);
	}

	private void UpdateHeroRecTag(ConfigDataBackFlowRecommendItemInfo p1, IStaticActor p2)
	{
		string text = null;
		string text2 = null;
		m_iconTagState.SetActiveSafely(p2: false);
		foreach (BackFlowRecommendTag item in p1.RecommonTag)
		{
			switch (item)
			{
			case BackFlowRecommendTag.BackFlowRecommendTag_StargazingStarActive:
				if (CanStargazingStarActive(p2))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorActive.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_StargazingStarEnhance:
				if (CanStargazingStarEnhance(p2))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorEnhance.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_InnerForceImprove:
				if (CanInnerForceImprove(p2))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorInnerForce.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_ArcaneSkillUnlock:
				if (CanArcaneSkillUnlock(p2))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorUnlock.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_ArcaneSkillUpgrade:
				if (CanArcaneSkillUpgrade(p2))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorUpgrade.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_WeaponDivineFirstLevelUp:
				if (CanWeaponDivineFirstLevelUp(p2))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorWeaponDivine.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_WeaponDivineLevelUp:
				if (CanWeaponDivineLevelUp(p2))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorUpgrade.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_CommonImprove:
				if (CanCommonImprove(p2))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorEnhance.GetString();
				}
				break;
			}
			if (text2 != null && text != null)
			{
				m_iconTagState.SetActiveSafely(p2: true);
				TagString = text2;
				m_iconTagState.SetToUIStateExtra(text);
				break;
			}
		}
	}

	private bool CanWeaponDivineFirstLevelUp(IStaticActor p1)
	{
		return p1._0024ApC() == 0;
	}

	private bool CanWeaponDivineLevelUp(IStaticActor p1)
	{
		if (CanWeaponDivineFirstLevelUp(p1))
		{
			return false;
		}
		if (p1 is StaticActor)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)((StaticActor)p1)._0024BgC())._0024qv();
			return p1._0024ApC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
		}
		return false;
	}

	private bool CanInnerForceImprove(IStaticActor p1)
	{
		return true;
	}

	private bool CanArcaneSkillUpgrade(IStaticActor p1)
	{
		return p1._0024OiC();
	}

	private bool CanArcaneSkillUnlock(IStaticActor p1)
	{
		return !p1._0024OiC();
	}

	private bool CanStargazingStarEnhance(IStaticActor p1)
	{
		return p1._0024fOC() <= m_bigStarTotalLevelLimit;
	}

	private bool CanStargazingStarActive(IStaticActor p1)
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1._0024IJC());
		if (configDataCharacterStargazingInfo == null)
		{
			Debug.LogError("CharacterStargazingInfo not found:" + p1._0024IJC());
			return false;
		}
		foreach (int item in configDataCharacterStargazingInfo.StarStepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = p1._0024DOC(item);
			if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool CanCommonImprove(IStaticActor p1)
	{
		return true;
	}
}
