using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XYSHeroInfo : IHeroItemInfo, IHeroDetailInfo
{
	public IStaticActor m_staticActor;

	public int TowerId { get; private set; }

	public int CharId => m_staticActor._0024QeC();

	public Rarity HeroRarity => m_staticActor._0024IbC();

	public ActorSign HeroProperty => m_staticActor._0024gbC();

	public Sprite HeroPropertyIcon => ResourceManager.Instance.LoadAssetSync<Sprite>(CommonUtility.GetPropertyPath(HeroProperty));

	public string HpLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 123));

	public int HpBaseValue => (int)(long)m_staticActor._0024CJC();

	public int HpAddValue
	{
		get
		{
			int num = XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_HpMaxMult_D) / 100;
			int heroPropertyValueFromTreasure = XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_HpAdditional_D);
			return (int)((float)(HpBaseValue * num) / 100f + (float)heroPropertyValueFromTreasure);
		}
	}

	public string MgLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 127));

	public int MgBaseValue => (int)(long)m_staticActor._0024eJC();

	public int MgAddValue => XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_SpiritAdditional_D);

	public string AtLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 126));

	public int AtBaseValue => (int)(long)m_staticActor._0024dJC();

	public int AtAddValue => XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_AttackAdditional_D);

	public string MdLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 125));

	public int MdBaseValue => (int)(long)m_staticActor._0024EJC();

	public int MdAddValue => XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_MagicDefendAdditional_D);

	public string DfLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 124));

	public int DfBaseValue => (int)(long)m_staticActor._0024DJC();

	public int DfAddValue => XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_PhysicDefendAdditional_D);

	public string CrLevel => CharacterUtil.GetCharQualityStr(CharacterUtil.GetCharQualityInfo(ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId), 143));

	public int CrBaseValue => (int)(long)m_staticActor._0024fJC() / 10;

	public int CrAddValue => XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_CriticalRateAdditional_D) / 10;

	public Sprite TalentIcon
	{
		get
		{
			if (TalentSkillId == 0)
			{
				return null;
			}
			return ResourceManager.Instance.LoadAssetSync<Sprite>(ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(TalentSkillId).Icon);
		}
	}

	public int TalentSkillId => m_staticActor._0024ckC();

	public string TalentName
	{
		get
		{
			if (TalentSkillId == 0)
			{
				return null;
			}
			return ConfigDataUtils._0024kGb(ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(TalentSkillId).NameStrKey);
		}
	}

	public string TalentDes
	{
		get
		{
			if (TalentSkillId == 0)
			{
				return null;
			}
			return ConfigDataUtils._0024kGb(ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(TalentSkillId).DescStrKey);
		}
	}

	public string AttackType => ConfigDataUtils._0024kGb(m_staticActor._0024qHd().AttackTypeNameStrKey);

	public string AttackRangeValue => ConfigDataUtils._0024kGb(m_staticActor._0024qHd().CommonSkillSelectRangeStrKey);

	public int MoveValue => ((int)(long)m_staticActor._0024AbC() + XYSTeamDetailHelper.GetHeroPropertyValueFromTreasure(TowerId, CharId, PropertiesId.PropertiesId_MovePointAddMax_D)) / 1000;

	public int BaseMoveValue => (int)(long)m_staticActor._0024AbC() / 1000;

	public string Job => ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetCareerShowInfo(heroCareerType).NameStrKey);

	public Sprite JobIcon => ResourceManager.Instance.LoadAssetSync<Sprite>(ConfigDataLoader.Instance.GetCareerShowInfo(heroCareerType).CareerImg);

	public Sprite BattleJobIcon
	{
		get
		{
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)heroCareerType);
			return ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCareerInfo.BattleIconPath);
		}
	}

	public IEnumerable<int> SelectedSkillIds => m_staticActor._0024OCC();

	public IEnumerable<int> SelectedPassiveSkillIds => m_staticActor._0024sCC();

	public Sprite HeroIcon => ResourceManager.Instance.LoadAssetSync<Sprite>(m_staticActor._0024mGd().GetCharacterHeadIconPath());

	public string HeroName => ConfigDataUtils._0024kGb(m_staticActor._0024mGd().NameStrKey);

	public int HeroStar => m_staticActor._0024FbC();

	public HeroItemState HeroItemState { get; private set; }

	public CareerType heroCareerType => m_staticActor._0024ibC();

	public XYSHeroInfo()
	{
	}

	public XYSHeroInfo(IStaticActor _1, int _1, HeroItemState _1 = HeroItemState.Normal)
	{
		if (_1 == null)
		{
			Debug.LogError("staticActor==null");
		}
		m_staticActor = _1;
		TowerId = _1;
		HeroItemState = _1;
	}
}
