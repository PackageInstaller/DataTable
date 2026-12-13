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

	public void ShowHeroIcon(int _1, int _1)
	{
		m_iconState.SetToUIStateExtra("Hero");
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.Log("actor is null: " + _1);
			m_itemQualityImg.sprite = null;
			m_heroHeadImg.sprite = null;
			return;
		}
		UIUtility.SetSmallHeadIcon(m_heroHeadImg, m_heroQualityImage, _1);
		ConfigDataBackFlowRecommendItemInfo configDataBackFlowRecommendItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowRecommendItemInfo(_1);
		if (configDataBackFlowRecommendItemInfo == null)
		{
			m_iconTagState.SetActiveSafely(_1: false);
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

	public void ShowItemIcon(int _1)
	{
		m_iconState.SetToUIStateExtra("Item");
		m_itemCfg = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (m_itemCfg == null)
		{
			Debug.Log("itemConfig is null: " + _1);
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

	private void UpdateHeroRecTag(ConfigDataBackFlowRecommendItemInfo _1, IStaticActor _1)
	{
		string text = null;
		string text2 = null;
		m_iconTagState.SetActiveSafely(_1: false);
		foreach (BackFlowRecommendTag item in _1.RecommonTag)
		{
			switch (item)
			{
			case BackFlowRecommendTag.BackFlowRecommendTag_StargazingStarActive:
				if (CanStargazingStarActive(_1))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorActive.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_StargazingStarEnhance:
				if (CanStargazingStarEnhance(_1))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorEnhance.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_InnerForceImprove:
				if (CanInnerForceImprove(_1))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorInnerForce.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_ArcaneSkillUnlock:
				if (CanArcaneSkillUnlock(_1))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorUnlock.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_ArcaneSkillUpgrade:
				if (CanArcaneSkillUpgrade(_1))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorUpgrade.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_WeaponDivineFirstLevelUp:
				if (CanWeaponDivineFirstLevelUp(_1))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorWeaponDivine.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_WeaponDivineLevelUp:
				if (CanWeaponDivineLevelUp(_1))
				{
					text = "Gray";
					text2 = StringTableId.StringTableId_RecommendActorUpgrade.GetString();
				}
				break;
			case BackFlowRecommendTag.BackFlowRecommendTag_CommonImprove:
				if (CanCommonImprove(_1))
				{
					text = "Normal";
					text2 = StringTableId.StringTableId_RecommendActorEnhance.GetString();
				}
				break;
			}
			if (text2 != null && text != null)
			{
				m_iconTagState.SetActiveSafely(_1: true);
				TagString = text2;
				m_iconTagState.SetToUIStateExtra(text);
				break;
			}
		}
	}

	private bool CanWeaponDivineFirstLevelUp(IStaticActor _1)
	{
		return _1._0024coC() == 0;
	}

	private bool CanWeaponDivineLevelUp(IStaticActor _1)
	{
		if (CanWeaponDivineFirstLevelUp(_1))
		{
			return false;
		}
		if (_1 is StaticActor)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)((StaticActor)_1)._0024gfC())._0024Ov();
			return _1._0024coC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
		}
		return false;
	}

	private bool CanInnerForceImprove(IStaticActor _1)
	{
		return true;
	}

	private bool CanArcaneSkillUpgrade(IStaticActor _1)
	{
		return _1._0024ShC();
	}

	private bool CanArcaneSkillUnlock(IStaticActor _1)
	{
		return !_1._0024ShC();
	}

	private bool CanStargazingStarEnhance(IStaticActor _1)
	{
		return _1._0024GNC() <= m_bigStarTotalLevelLimit;
	}

	private bool CanStargazingStarActive(IStaticActor _1)
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1._0024MIC());
		if (configDataCharacterStargazingInfo == null)
		{
			Debug.LogError("CharacterStargazingInfo not found:" + _1._0024MIC());
			return false;
		}
		foreach (int item in configDataCharacterStargazingInfo.StarStepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = _1._0024fNC(item);
			if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool CanCommonImprove(IStaticActor _1)
	{
		return true;
	}
}
