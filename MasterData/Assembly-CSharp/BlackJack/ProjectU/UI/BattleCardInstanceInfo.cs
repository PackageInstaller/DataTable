using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleCardInstanceInfo
{
	public int CardInstanceId;

	public int CardConfigId;

	public ControllerId ControllerId;

	public BattleSouShenCard CardLogicObj;

	public CardRecord CardRecord;

	private int m_currentCostManaInView;

	public ConfigDataSouShenCardInfo CardInfoConfig => ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardConfigId);

	public SouShenCardType CardType => CardInfoConfig.CardType;

	public ConfigDataSouShenCharacterCardInfo CharCardConfig => ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(CardConfigId);

	public ConfigDataSouShenMonsterCardInfo MonsterCardConfig => ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(CardConfigId);

	public ConfigDataSouShenSpellCardInfo SpellCardConfig => ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(CardConfigId);

	public ConfigDataCharacterInfo CharacterInfoConfig
	{
		get
		{
			if (CardType == SouShenCardType.SouShenCardType_Character)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharCardConfig.CharacterId);
			}
			if (CardType == SouShenCardType.SouShenCardType_Monster)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(MonsterCardConfig.CharacterId);
			}
			return null;
		}
	}

	public string CardName => CardInfoConfig.Name;

	public string CardDesc => CardInfoConfig.Description;

	public Sprite CardCircleIcon
	{
		get
		{
			if (CardType == SouShenCardType.SouShenCardType_Character && CardLogicObj != null)
			{
				if (CardLogicObj._0024ULA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
				{
					return Singleton<LoaderManager>.Instance.GetResource(UIUtility.GetPlayerSmallHeadIconImageName(CharCardConfig.CharacterId, souShenCharacterSimpleCardInfo.SkinId)) as Sprite;
				}
				Debug.LogError($"找不到simpleCardInfo cardConfigId:{CharCardConfig.ID}");
				return null;
			}
			return AssetUtility.GetSprite(CardInfoConfig.RealIcon);
		}
	}

	public int CurrentCostMana
	{
		get
		{
			if (CardRecord != null)
			{
				return CardRecord.Cost;
			}
			if (CardLogicObj != null)
			{
				return BattleStaticVar.mainBattle._0024HVC(ControllerId, CardLogicObj);
			}
			return CardInfoConfig.InitCost / 100;
		}
	}

	public int CurrentCostManaInView => m_currentCostManaInView;

	public bool IsNeedUpdateCostManaInView => CurrentCostMana != m_currentCostManaInView;

	public int OriginalCostMana
	{
		get
		{
			if (CardLogicObj != null)
			{
				return CardLogicObj._0024vLA();
			}
			return CardInfoConfig.InitCost / 100;
		}
	}

	public bool IsFume
	{
		get
		{
			if (CardLogicObj != null)
			{
				return CardLogicObj._0024tLA(SouShenTag.SouShenTag_Temp);
			}
			return false;
		}
	}

	public bool IsTempReduceCost
	{
		get
		{
			if (CardLogicObj != null)
			{
				return CardLogicObj._0024tLA(SouShenTag.SouShenTag_TempReduceCost);
			}
			return false;
		}
	}

	public BattleCardInstanceInfo(int _1, int _1, ControllerId _1, CardRecord _1 = null)
	{
		CardInstanceId = _1;
		CardConfigId = _1;
		ControllerId = _1;
		CardLogicObj = ((_1 == 0) ? null : BattleStaticVar.mainBattle._0024bVC(ControllerId, CardInstanceId));
		CardRecord = _1;
		UpdateViewData();
	}

	public BattleCardInstanceInfo(BattleSouShenCard _1, ControllerId _1, CardRecord _1 = null)
	{
		CardInstanceId = _1._0024sLA();
		CardConfigId = _1._0024RLA().ID;
		ControllerId = _1;
		CardLogicObj = _1;
		CardRecord = _1;
		UpdateViewData();
	}

	public void UpdateViewData()
	{
		if (CardLogicObj != null)
		{
			CardLogicObj = BattleStaticVar.mainBattle._0024bVC(ControllerId, CardInstanceId);
		}
		m_currentCostManaInView = CurrentCostMana;
	}
}
