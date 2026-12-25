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
				if (CardLogicObj._0024KmA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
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
				return BattleStaticVar.mainBattle._0024iWC(ControllerId, CardLogicObj);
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
				return CardLogicObj._0024lmA();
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
				return CardLogicObj._0024jmA(SouShenTag.SouShenTag_Temp);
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
				return CardLogicObj._0024jmA(SouShenTag.SouShenTag_TempReduceCost);
			}
			return false;
		}
	}

	public BattleCardInstanceInfo(int p1, int p2, ControllerId p3, CardRecord p4 = null)
	{
		CardInstanceId = p1;
		CardConfigId = p2;
		ControllerId = p3;
		CardLogicObj = ((p1 == 0) ? null : BattleStaticVar.mainBattle._0024BWC(ControllerId, CardInstanceId));
		CardRecord = p4;
		UpdateViewData();
	}

	public BattleCardInstanceInfo(BattleSouShenCard p1, ControllerId p2, CardRecord p3 = null)
	{
		CardInstanceId = p1._0024imA();
		CardConfigId = p1._0024HmA().ID;
		ControllerId = p2;
		CardLogicObj = p1;
		CardRecord = p3;
		UpdateViewData();
	}

	public void UpdateViewData()
	{
		if (CardLogicObj != null)
		{
			CardLogicObj = BattleStaticVar.mainBattle._0024BWC(ControllerId, CardInstanceId);
		}
		m_currentCostManaInView = CurrentCostMana;
	}
}
