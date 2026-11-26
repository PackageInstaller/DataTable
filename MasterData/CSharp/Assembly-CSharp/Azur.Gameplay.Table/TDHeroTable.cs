using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDHeroTable : TDBaseTable<TDHeroTable, TDHero, int>
{
	private List<int> s_allHeroList;

	private Dictionary<int, int> s_UnitIdToHeroIdDic;

	public static readonly HashSet<int> SpecialAttList = new HashSet<int> { 1, 3, 4, 5, 201, 229, 230 };

	private Dictionary<int, int> m_gradeUpItemToHeroId;

	public static Dictionary<int, int> UnitIdToHeroIdDic
	{
		get
		{
			TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().TryInit();
			return TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().s_UnitIdToHeroIdDic;
		}
	}

	protected override string tableName => "hero";

	protected override string fingerprint => "b626d713477cc5c8a730cf166a59596f";

	private void TryInit()
	{
		if (s_allHeroList != null)
		{
			return;
		}
		EnsureDataParsed();
		s_allHeroList = new List<int>();
		s_UnitIdToHeroIdDic = new Dictionary<int, int>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDHero value = tableEnumerator.Current.Value;
			if (value.isUsable > 0)
			{
				s_allHeroList.Add(value.id);
			}
			if (value.unitId > 0 && !s_UnitIdToHeroIdDic.ContainsKey(value.unitId))
			{
				s_UnitIdToHeroIdDic.Add(value.unitId, value.id);
			}
		}
	}

	public static List<int> GetAllHeroList()
	{
		TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().TryInit();
		return TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().s_allHeroList;
	}

	protected override void ClearExtend()
	{
		s_allHeroList?.Clear();
		s_UnitIdToHeroIdDic?.Clear();
		m_gradeUpItemToHeroId?.Clear();
	}

	public static Dictionary<int, float> GetHeroConfigProperty(int heroCfgId, int heroLevel = 0, int heroRank = 0)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroCfgId);
		if (data.rowOffset == 0)
		{
			return new Dictionary<int, float>();
		}
		TDUnitProperty data2 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId);
		if (data2.rowOffset == 0)
		{
			return new Dictionary<int, float>();
		}
		int baseAttributeId = data2.baseAttributeId;
		TDTemplateHero data3 = TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(heroLevel);
		if (data3.rowOffset == 0)
		{
			MJLog.LogError("template_hero missing ID: {0} config, level: {0}", heroLevel);
			data3 = TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(1);
		}
		int baseAttribute = data3.baseAttribute;
		TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(baseAttribute);
		if (data4.rowOffset == 0)
		{
			MJLog.LogError("baseTemplateTpl is nil id = {0}", baseAttribute);
		}
		Dictionary<int, float> baseAttribute2 = data4.GetBaseAttribute();
		TDTemplateValue data5 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(baseAttributeId);
		if (data5.rowOffset == 0)
		{
			MJLog.LogError("factorTemplateTpl is nil id = {0}", baseAttributeId);
		}
		Dictionary<int, float> baseAttribute3 = data5.GetBaseAttribute();
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<int, float> item in baseAttribute2)
		{
			if (!baseAttribute3.ContainsKey(item.Key))
			{
				continue;
			}
			float num = item.Value * baseAttribute3.get_Item(item.Key);
			if (SpecialAttList.Contains(item.Key))
			{
				if (item.Key == 5)
				{
					dictionary.Add(item.Key, Mathf.Floor(num / 10000f));
				}
				else
				{
					dictionary.Add(item.Key, Mathf.Floor(num / 10000f + 0.5f));
				}
			}
			else
			{
				dictionary.Add(item.Key, Mathf.Floor(num + 0.5f));
			}
		}
		return dictionary;
	}

	public static int GetHeroIdByGradeUpItem(int gradeUpItemId)
	{
		TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().TryInitGradeUpItemMap();
		return TDBaseTable<TDHeroTable, TDHero, int>.GetInstance().m_gradeUpItemToHeroId.GetValueOrDefault(gradeUpItemId);
	}

	private void TryInitGradeUpItemMap()
	{
		if (m_gradeUpItemToHeroId != null)
		{
			return;
		}
		EnsureDataParsed();
		m_gradeUpItemToHeroId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDHero> item in TDBaseTable<TDHeroTable, TDHero, int>.GetInstance())
		{
			List<List<int>> gradeUpItem = item.Value.gradeUpItem;
			if (gradeUpItem == null)
			{
				continue;
			}
			foreach (List<int> item2 in gradeUpItem)
			{
				if (item2 != null && item2.Count > 0)
				{
					m_gradeUpItemToHeroId.set_Item(item2.get_Item(0), item.Key);
				}
			}
		}
	}

	protected override TDHero OnGenData(TDHero data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(69)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "englishName", 2 },
			{ "isCollect", 3 },
			{ "favor", 4 },
			{ "rarity", 5 },
			{ "groups", 6 },
			{ "cost", 7 },
			{ "position", 8 },
			{ "battleTag", 9 },
			{ "element", 10 },
			{ "subElement", 11 },
			{ "kiboId", 12 },
			{ "unitId", 13 },
			{ "voice", 14 },
			{ "bodyType", 15 },
			{ "uiCharging", 16 },
			{ "uiChargingParam", 17 },
			{ "attackSkill", 18 },
			{ "levelUpType", 19 },
			{ "skillList", 20 },
			{ "aerialSkillList", 21 },
			{ "passiveSkillList", 22 },
			{ "homeSkillList", 23 },
			{ "backupSkillList", 24 },
			{ "skillBytesPath", 25 },
			{ "lifeskillDesc", 26 },
			{ "weaponType", 27 },
			{ "weaponDefault", 28 },
			{ "skillSystem", 29 },
			{ "dec", 30 },
			{ "propertyId", 31 },
			{ "leaveBehaviorId", 32 },
			{ "isUsable", 33 },
			{ "mainElementld", 34 },
			{ "collisionType", 35 },
			{ "swimParam", 36 },
			{ "nestCoopTeam", 37 },
			{ "nestCoopTeamAction", 38 },
			{ "partyMain", 39 },
			{ "partyMainAction", 40 },
			{ "kiboDuelAvatar", 41 },
			{ "kiboDuelInfo", 42 },
			{ "kiboDuelEnemyInfo", 43 },
			{ "kiboDuelFormation", 44 },
			{ "GiftLookat", 45 },
			{ "GiftInfo", 46 },
			{ "GiftAction", 47 },
			{ "fishAction", 48 },
			{ "cutStoneParam", 49 },
			{ "cutTreeParam", 50 },
			{ "playercard_dress", 51 },
			{ "enterSkillOffset", 52 },
			{ "heroPixelIdle", 53 },
			{ "heroPixelWalk", 54 },
			{ "nestcoopSuccessAction", 55 },
			{ "gradeUpItem", 56 },
			{ "gradeTemplate", 57 },
			{ "gradeTemplateSub", 58 },
			{ "recommend_soulessence1", 59 },
			{ "recommend_soulessence2", 60 },
			{ "handbookheroScale", 61 },
			{ "handbookheroPositionOffset", 62 },
			{ "handbookheroRotation", 63 },
			{ "skillMaintainDistance", 64 },
			{ "exitSkillInterruptFrame", 65 },
			{ "setTroopPicParam", 66 },
			{ "formationPetsell", 67 },
			{ "englishNamewithBreak", 68 }
		};
	}
}
