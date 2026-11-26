using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Managers;

public class AttributeManager : Singleton<AttributeManager>
{
	public enum AttModule
	{
		HeroConfig = 1,
		Weapon,
		Accessory,
		StarGifts,
		Favorability,
		Star,
		WorldBuff
	}

	public enum PropertyShowType
	{
		BattlePosition = 1,
		Attribute
	}

	public struct MergeHeroAttResult
	{
		public Dictionary<int, float> attDic;

		public Dictionary<int, string> descDic;
	}

	public struct HeroAttValueResult
	{
		public int battleInfoId;

		public int value;

		public string debugStr;
	}

	public struct HeroAttSplitValueResult
	{
		public int battleInfoId;

		public float baseValue;

		public float addValue;
	}

	public class PropertyDisplayInfo
	{
		public int id;

		public ulong guid;

		public int order;

		public DataConst.RoleType roleType;

		public Dictionary<int, float> attDic;
	}

	public class PropertyGroupInfo
	{
		public int groupId;

		public List<PropertyDisplayInfo> properties;

		public PropertyShowType groupType;
	}

	private static readonly Dictionary<int, float> BattleAttScore = new Dictionary<int, float>
	{
		{ 1, 1.053f },
		{ 3, 0.87f },
		{ 4, 0.87f },
		{ 5, 0.067f },
		{ 23, 444.444f },
		{ 51, 344.828f },
		{ 52, 344.828f },
		{ 53, 344.828f },
		{ 54, 344.828f },
		{ 55, 344.828f },
		{ 56, 344.828f },
		{ 57, 344.828f },
		{ 58, 344.828f },
		{ 59, 344.828f },
		{ 60, 344.828f },
		{ 7, 512.821f },
		{ 8, 256.41f }
	};

	private static readonly Dictionary<int, float> BattleAttScoreExtra = new Dictionary<int, float>
	{
		{ 7, -500f },
		{ 8, -15000f }
	};

	private static readonly Dictionary<AttModule, string> DebugModuleKeyMap = new Dictionary<AttModule, string>
	{
		{
			AttModule.HeroConfig,
			"ui_heroRole_01"
		},
		{
			AttModule.Weapon,
			"ui_heroRole_02"
		},
		{
			AttModule.Accessory,
			"ui_heroRole_03"
		},
		{
			AttModule.StarGifts,
			"ui_heroRole_04"
		},
		{
			AttModule.Favorability,
			"ui_heroRole_05"
		}
	};

	private Dictionary<EBattlePropertyType, int> factorIndex = new Dictionary<EBattlePropertyType, int>
	{
		{
			EBattlePropertyType.ATK,
			10000
		},
		{
			EBattlePropertyType.DEF,
			10000
		},
		{
			EBattlePropertyType.MAXHP,
			10000
		},
		{
			EBattlePropertyType.WEAKNESS_POINT_MAX,
			10000
		},
		{
			EBattlePropertyType.MASTERY,
			10000
		},
		{
			EBattlePropertyType.BREAK_VALUE,
			10000
		}
	};

	public MergeHeroAttResult GetMergeHeroAtt(ulong heroId, List<AttModule> attModuleList = null)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		return GetMergeHeroAttByHero(hero, attModuleList);
	}

	public Dictionary<int, float> GetHeroConfigAtt(int heroId, int heroLevel)
	{
		int baseAttributeId = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId).propertyId).baseAttributeId;
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDBaseTable<TDTemplateHeroTable, TDTemplateHero, int>.GetData(heroLevel).baseAttribute).GetBaseAttribute();
		string[] array = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(baseAttributeId).baseAttribute.Split("|");
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("#");
			dictionary.Add(int.Parse(array2[0]), float.Parse(array2[1]));
		}
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		foreach (KeyValuePair<int, float> item in baseAttribute)
		{
			if (factorIndex.TryGetValue((EBattlePropertyType)item.Key, out var value))
			{
				dictionary2.Add(item.Key, item.Value * dictionary.get_Item(item.Key) / (float)value);
			}
			else
			{
				dictionary2.Add(item.Key, item.Value * dictionary.get_Item(item.Key));
			}
		}
		return dictionary2;
	}

	public MergeHeroAttResult GetMergeHeroAttByHero(Azur.Gameplay.PlayerModule.HeroData hero, List<AttModule> attModuleList = null, bool debug = false)
	{
		if (hero == null)
		{
			return new MergeHeroAttResult
			{
				attDic = new Dictionary<int, float>(),
				descDic = new Dictionary<int, string>()
			};
		}
		if (attModuleList == null)
		{
			attModuleList = new List<AttModule>
			{
				AttModule.HeroConfig,
				AttModule.Weapon,
				AttModule.Accessory,
				AttModule.StarGifts,
				AttModule.Favorability,
				AttModule.Star,
				AttModule.WorldBuff
			};
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (AttModule attModule in attModuleList)
		{
			Dictionary<int, float> dicB = null;
			switch (attModule)
			{
			case AttModule.HeroConfig:
				dicB = ParseHeroConfigAttByHero(hero);
				break;
			case AttModule.Weapon:
				dicB = ParseWeaponAttByHero(hero);
				break;
			case AttModule.Accessory:
				dicB = ParseAccessoryAttByHero(hero);
				break;
			case AttModule.StarGifts:
				dicB = ParseHeroStarGiftsAttByHero(hero);
				break;
			case AttModule.Favorability:
				dicB = ParseFavorabilityAttByHero(hero);
				break;
			case AttModule.Star:
				dicB = ParseStarAttByHero(hero);
				break;
			case AttModule.WorldBuff:
				dicB = ParseWorldBuffAttr(hero);
				break;
			}
			MergeAttDic(dictionary, dicB);
			if (debug)
			{
				MergeDebugAttrDesc(dictionary2, dicB, attModule);
			}
		}
		return new MergeHeroAttResult
		{
			attDic = dictionary,
			descDic = dictionary2
		};
	}

	private void MergeDebugAttrDesc(Dictionary<int, string> dicA, Dictionary<int, float> dicB, AttModule module)
	{
		if (dicB == null)
		{
			return;
		}
		string text = (DebugModuleKeyMap.TryGetValue(module, out var value) ? value : "");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (KeyValuePair<int, float> item in dicB)
		{
			dicA.set_Item(item.Key, (dicA.TryGetValue(item.Key, out var value2) ? value2 : "") + " " + TDWordsTable.GetData(text).ToString() + item.Value);
		}
	}

	public HeroAttValueResult GetHeroAttValue(Dictionary<int, float> attDic, int attId, Dictionary<int, string> debugDesc = null, ulong? heroGuid = null)
	{
		string text = "";
		TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(attId);
		int battleInfoId;
		float num4;
		if (resolvedAttrGroup.hasGroup)
		{
			int basicId = resolvedAttrGroup.basicId;
			int perId = resolvedAttrGroup.perId;
			int extraId = resolvedAttrGroup.extraId;
			if (basicId != 0 && !attDic.ContainsKey(basicId))
			{
				attDic.set_Item(basicId, 0f);
			}
			if (perId != 0 && !attDic.ContainsKey(perId))
			{
				attDic.set_Item(perId, 0f);
			}
			if (extraId != 0 && !attDic.ContainsKey(extraId))
			{
				attDic.set_Item(extraId, 0f);
			}
			battleInfoId = resolvedAttrGroup.groupId;
			float num = ((basicId != 0) ? attDic.get_Item(basicId) : 0f);
			float num2 = ((perId != 0) ? attDic.get_Item(perId) : 0f);
			float num3 = ((extraId != 0) ? attDic.get_Item(extraId) : 0f);
			num4 = ((attId != 5) ? Mathf.Round(num + num * num2 / 10000f + num3) : Mathf.Floor(num + num * num2 / 10000f + num3));
			if (debugDesc != null)
			{
				string text2 = ((basicId != 0 && debugDesc.TryGetValue(basicId, out var value)) ? value : "");
				text = text + GetWordsValue("ui_heroRole_07") + text2;
				if (!Mathf.Approximately(num2, 0f))
				{
					string text3 = ((perId != 0 && debugDesc.TryGetValue(perId, out var value2)) ? value2 : "");
					text = text + GetWordsValue("ui_heroRole_08") + text3;
				}
				if (!Mathf.Approximately(num3, 0f))
				{
					string text4 = ((extraId != 0 && debugDesc.TryGetValue(extraId, out var value3)) ? value3 : "");
					text = text + GetWordsValue("ui_heroRole_09") + text4;
				}
			}
		}
		else
		{
			battleInfoId = attId;
			num4 = Mathf.Floor(attDic.TryGetValue(attId, out var value4) ? value4 : 0f);
			text = ((debugDesc != null && debugDesc.TryGetValue(attId, out var value5)) ? value5 : "");
		}
		if (heroGuid.HasValue)
		{
			float? attributeValueInFormation = GetAttributeValueInFormation(heroGuid.Value, attId);
			if (attributeValueInFormation.HasValue)
			{
				num4 = attributeValueInFormation.Value;
			}
		}
		return new HeroAttValueResult
		{
			battleInfoId = battleInfoId,
			value = (int)num4,
			debugStr = text
		};
	}

	public float? GetAttributeValueInFormation(ulong heroGuid, int attrId)
	{
		HeroEntity heroEntity = EntityManager.GetAliveEntityByUUIDFast(heroGuid)?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.data?.aliveProperty != null)
		{
			float battlePropertyCurrentValue = heroEntity.data.aliveProperty.GetBattlePropertyCurrentValue(attrId);
			return (attrId == 5) ? Mathf.Floor(battlePropertyCurrentValue) : Mathf.Round(battlePropertyCurrentValue);
		}
		return null;
	}

	public HeroAttSplitValueResult GetHeroAttSplitValue(Dictionary<int, float> attDic, int attId, ulong? heroGuid = null, bool bUseTotalBaseValue = false, bool ignoreGroup = false)
	{
		float num = 0f;
		bool flag = false;
		TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(attId);
		int battleInfoId;
		float num2;
		if (resolvedAttrGroup.hasGroup)
		{
			int basicId = resolvedAttrGroup.basicId;
			int perId = resolvedAttrGroup.perId;
			int extraId = resolvedAttrGroup.extraId;
			if (basicId != 0 && !attDic.ContainsKey(basicId))
			{
				attDic.set_Item(basicId, 0f);
			}
			if (perId != 0 && !attDic.ContainsKey(perId))
			{
				attDic.set_Item(perId, 0f);
			}
			if (extraId != 0 && !attDic.ContainsKey(extraId))
			{
				attDic.set_Item(extraId, 0f);
			}
			battleInfoId = resolvedAttrGroup.groupId;
			num2 = ((basicId != 0) ? attDic.get_Item(basicId) : 0f);
			if (bUseTotalBaseValue && heroGuid.HasValue)
			{
				Dictionary<int, float> heroPropertyMap = GetHeroPropertyMap(heroGuid.Value);
				float num3;
				if (basicId != 0)
				{
					num3 = (heroPropertyMap.TryGetValue(basicId, out var value) ? value : 0f);
				}
				else
				{
					num3 = 0f;
				}
				if (TDHeroTable.SpecialAttList.Contains(basicId))
				{
					num3 /= 10000f;
				}
				num = Mathf.Floor(num3 * ((perId != 0) ? attDic.get_Item(perId) : 0f) / 10000f + ((extraId != 0) ? attDic.get_Item(extraId) : 0f));
			}
			else
			{
				num = Mathf.Floor(num2 * ((perId != 0) ? attDic.get_Item(perId) : 0f) / 10000f + ((extraId != 0) ? attDic.get_Item(extraId) : 0f));
			}
			flag = true;
		}
		else
		{
			battleInfoId = attId;
			num2 = Mathf.Floor(attDic.TryGetValue(attId, out var value2) ? value2 : 0f);
		}
		if (ignoreGroup && !flag && TDHeroTable.SpecialAttList.Contains(attId))
		{
			num2 = Mathf.Floor(num2 / 10000f);
		}
		if (!heroGuid.HasValue && !bUseTotalBaseValue)
		{
			float? attributeValueInFormation = GetAttributeValueInFormation(0uL, attId);
			if (attributeValueInFormation.HasValue)
			{
				float num4 = attributeValueInFormation.Value - (num2 + num);
				num += num4;
			}
		}
		return new HeroAttSplitValueResult
		{
			battleInfoId = battleInfoId,
			baseValue = num2,
			addValue = num
		};
	}

	public float GetAttValueByHeroGuid(ulong heroGuid, int attId)
	{
		Dictionary<int, float> attDic = GetMergeHeroAtt(heroGuid).attDic;
		return GetHeroAttValue(attDic, attId).value;
	}

	public Dictionary<int, float> GetBaseValueDic(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		Dictionary<int, float> attDic = GetMergeHeroAttByHero(heroData, new List<AttModule>
		{
			AttModule.HeroConfig,
			AttModule.Weapon,
			AttModule.StarGifts
		}).attDic;
		Dictionary<int, float> dictionary = new Dictionary<int, float>(attDic);
		foreach (KeyValuePair<int, float> item in attDic)
		{
			TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(item.Key);
			if (resolvedAttrGroup.hasGroup)
			{
				if (resolvedAttrGroup.perId != 0)
				{
					dictionary.set_Item(resolvedAttrGroup.perId, 0f);
				}
				if (resolvedAttrGroup.extraId != 0)
				{
					dictionary.set_Item(resolvedAttrGroup.extraId, 0f);
				}
			}
			else
			{
				dictionary.set_Item(item.Key, 0f);
			}
		}
		return dictionary;
	}

	public Dictionary<int, float> GetAccessoryAttByHero(Azur.Gameplay.PlayerModule.HeroData hero)
	{
		Dictionary<int, float> dictionary = ParseAccessoryAttByHero(hero);
		Dictionary<int, float> baseValueDic = GetBaseValueDic(hero);
		MergeAttDic(dictionary, baseValueDic);
		foreach (KeyValuePair<int, float> item in new List<KeyValuePair<int, float>>(dictionary))
		{
			TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup(item.Key);
			if (resolvedAttrGroup.hasGroup)
			{
				int basicId = resolvedAttrGroup.basicId;
				int perId = resolvedAttrGroup.perId;
				int extraId = resolvedAttrGroup.extraId;
				if (item.Key == basicId && basicId != 0)
				{
					float num = ((perId != 0 && dictionary.ContainsKey(perId)) ? dictionary.get_Item(perId) : 0f);
					float num2 = ((extraId != 0 && dictionary.ContainsKey(extraId)) ? dictionary.get_Item(extraId) : 0f);
					dictionary.set_Item(item.Key, Mathf.Floor(dictionary.get_Item(basicId) * num / 10000f + num2));
				}
			}
		}
		foreach (KeyValuePair<int, float> item2 in new List<KeyValuePair<int, float>>(dictionary))
		{
			TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup2 = TDBattleInfoTable.ResolveAttrGroup(item2.Key);
			if (resolvedAttrGroup2.hasGroup)
			{
				int perId2 = resolvedAttrGroup2.perId;
				int extraId2 = resolvedAttrGroup2.extraId;
				if ((perId2 != 0 && item2.Key == perId2) || (extraId2 != 0 && item2.Key == extraId2))
				{
					dictionary.set_Item(item2.Key, 0f);
				}
			}
		}
		return dictionary;
	}

	public Dictionary<int, float> ParseHeroConfigAtt(ulong heroId, int heroLevel = 0)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		if (hero == null)
		{
			return ParseHeroConfigAttByConfigId((int)heroId, heroLevel);
		}
		return ParseHeroConfigAttByHero(hero, heroLevel);
	}

	public Dictionary<int, float> ParseHeroConfigAttByConfigId(int heroConfigId, int heroLevel = 0, int heroRank = 0)
	{
		if (heroConfigId == 0)
		{
			return new Dictionary<int, float>();
		}
		return TDHeroTable.GetHeroConfigProperty(heroConfigId, heroLevel, heroRank);
	}

	public Dictionary<int, float> ParseHeroConfigAttByHero(Azur.Gameplay.PlayerModule.HeroData hero, int heroLevel = 0)
	{
		if (hero == null)
		{
			return new Dictionary<int, float>();
		}
		if (heroLevel == 0)
		{
			heroLevel = hero.lv;
		}
		return TDHeroTable.GetHeroConfigProperty(hero.configId, heroLevel);
	}

	public Dictionary<int, float> ParseWeaponAtt(ulong heroId)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		return ParseWeaponAttByHero(hero);
	}

	public Dictionary<int, float> ParseWeaponAttByHero(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null)
		{
			return new Dictionary<int, float>();
		}
		if (heroData.GetIsTrialHero())
		{
			int uuid2ConfigId = DataUtil.GetUuid2ConfigId(heroData.guid);
			TDHeroInterim data = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(uuid2ConfigId);
			if (data.rowOffset == 0)
			{
				MJLog.LogError("没有该试用英雄的配置 {0}", uuid2ConfigId);
				return new Dictionary<int, float>();
			}
			TDHeroInterim.SpiritronData spiritron = data.GetSpiritron();
			if (!spiritron.IsValid())
			{
				return new Dictionary<int, float>();
			}
			return IntDictToFloat(AzurWorld.SoulEssenceMgr.getConfigAttList(spiritron.configId, spiritron.level, spiritron.star));
		}
		int soulEssenceGuid = heroData.soulEssenceGuid;
		if (soulEssenceGuid != 0)
		{
			return IntDictToFloat(AzurWorld.SoulEssenceMgr.getAttListByGuid(soulEssenceGuid));
		}
		return new Dictionary<int, float>();
	}

	public Dictionary<int, float> ParseWorldBuffAttr(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null)
		{
			return new Dictionary<int, float>();
		}
		ulong guid = heroData.guid;
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		List<ulong> formationPosData = AzurWorld.formationMgr.GetFormationPosData(curFormationType);
		bool flag = false;
		foreach (ulong item in formationPosData)
		{
			if (item == guid)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return new Dictionary<int, float>();
		}
		LuaTable luaTable = LuaShitManager.L_HomeBuffManager.DoFunc<int, LuaTable>("getBuff", 20000);
		if (luaTable == null)
		{
			return new Dictionary<int, float>();
		}
		Dictionary<int, float> res = new Dictionary<int, float>();
		luaTable.SafeGet<LuaTable>("buffParams")?.ForEach((int _, LuaTable data) =>
		{
			if (data != null)
			{
				int key = data.SafeGet<int>(1);
				float num = (float)data.SafeGet<double>(2);
				if (!res.ContainsKey(key))
				{
					res.set_Item(key, 0f);
				}
				res.get_Item(key) += num;
			}
		});
		return res;
	}

	public Dictionary<int, float> ParseFavorabilityAttByHero(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null)
		{
			return new Dictionary<int, float>();
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		int configId = heroData.configId;
		int favorabilityLevel = heroData.favorabilityLevel;
		foreach (KeyValuePair<int, TDHeroFavorabilityInfo> item in TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance())
		{
			TDHeroFavorabilityInfo value = item.Value;
			if (value.heroId != configId || value.favorabilityLevel > favorabilityLevel)
			{
				continue;
			}
			Dictionary<int, float> dict = new Dictionary<int, float>();
			value.levelUpAttributeVStr.ToDict(ref dict);
			foreach (KeyValuePair<int, float> item2 in dict)
			{
				if (!dictionary.ContainsKey(item2.Key))
				{
					dictionary.set_Item(item2.Key, 0f);
				}
				dictionary.get_Item(item2.Key) += item2.Value;
			}
		}
		return dictionary;
	}

	public Dictionary<int, float> ParseStarAttByHero(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		return new Dictionary<int, float>();
	}

	public Dictionary<int, float> ParseAccessoryAtt(ulong heroId)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		return ParseAccessoryAttByHero(hero);
	}

	public Dictionary<int, float> ParseAccessoryAttByHero(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null)
		{
			return new Dictionary<int, float>();
		}
		if (heroData.GetIsTrialHero())
		{
			int uuid2ConfigId = DataUtil.GetUuid2ConfigId(heroData.guid);
			TDHeroInterim data = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(uuid2ConfigId);
			if (data.rowOffset == 0)
			{
				MJLog.LogError("没有该试用英雄的配置 {0}", uuid2ConfigId);
				return new Dictionary<int, float>();
			}
			List<TDHeroInterim.AccessorySetData> accessorySet = data.GetAccessorySet();
			return AzurWorld.AccessoryMgr.getAccessoryListAttDic_trial(accessorySet);
		}
		List<int> accessoryGuidList = heroData.accessoryGuidList;
		return AzurWorld.AccessoryMgr.getAccessoryListAttDic(accessoryGuidList);
	}

	public Dictionary<int, float> ParseHeroStarGiftsAtt(ulong heroId)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroId);
		return ParseHeroStarGiftsAttByHero(hero);
	}

	public Dictionary<int, float> ParseHeroStarGiftsAttByHero(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null)
		{
			return new Dictionary<int, float>();
		}
		int configId = heroData.configId;
		int heroRank = heroData.heroRank;
		List<int> runeIds = heroData.runeIds;
		return AzurWorld.heroMgr.GetHeroStarGiftByHeroIdAndRank(configId, heroRank, runeIds);
	}

	public int CalcAttributeScore(Dictionary<int, float> property)
	{
		float num = 0f;
		foreach (int item in new List<int>(property.Keys))
		{
			if (BattleAttScore.TryGetValue(item, out var value))
			{
				float num2 = GetHeroAttValue(property, item).value;
				TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(item, showErrorTips: false);
				if (BattleAttScoreExtra.TryGetValue(item, out var value2))
				{
					num2 += value2;
				}
				num = ((data.isRatio != 0) ? (num + value * num2 / 10000f) : (num + value * num2));
			}
		}
		return Mathf.FloorToInt(num);
	}

	public Dictionary<int, float> MergeAttDic(Dictionary<int, float> dicA, Dictionary<int, float> dicB)
	{
		if (dicB != null)
		{
			foreach (KeyValuePair<int, float> item in dicB)
			{
				if (dicA.ContainsKey(item.Key))
				{
					dicA.get_Item(item.Key) += item.Value;
				}
				else
				{
					dicA.set_Item(item.Key, item.Value);
				}
			}
		}
		return dicA;
	}

	public List<PropertyGroupInfo> GetPropertiesForDisplay(DataConst.RoleType roleType, Dictionary<int, float> attDic, ulong guid = 0uL)
	{
		Dictionary<int, List<PropertyDisplayInfo>> dictionary = new Dictionary<int, List<PropertyDisplayInfo>>();
		foreach (KeyValuePair<int, TDBattleInfo> item in TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance())
		{
			TDBattleInfo value = item.Value;
			if (value.rowOffset == 0 || value.isObsolete)
			{
				continue;
			}
			int num;
			int num2;
			if (roleType == DataConst.RoleType.pet)
			{
				num = value.petShowType;
				num2 = value.petSort;
			}
			else
			{
				num = value.showType;
				num2 = value.sort;
			}
			if (num != 0)
			{
				if (!dictionary.ContainsKey(num))
				{
					dictionary.set_Item(num, new List<PropertyDisplayInfo>());
				}
				int num3 = value.attrVal;
				if (num2 != 0)
				{
					num3 += num2 * 100000000;
				}
				dictionary.get_Item(num).Add(new PropertyDisplayInfo
				{
					id = value.attrVal,
					guid = guid,
					order = num3,
					roleType = roleType,
					attDic = attDic
				});
			}
		}
		List<PropertyGroupInfo> list = new List<PropertyGroupInfo>();
		foreach (KeyValuePair<int, List<PropertyDisplayInfo>> item2 in dictionary)
		{
			item2.Value.Sort((PropertyDisplayInfo a, PropertyDisplayInfo b) => a.order.CompareTo(b.order));
			list.Add(new PropertyGroupInfo
			{
				groupId = item2.Key,
				properties = item2.Value,
				groupType = PropertyShowType.Attribute
			});
		}
		list.Sort((PropertyGroupInfo a, PropertyGroupInfo b) => a.groupId.CompareTo(b.groupId));
		return list;
	}

	private static Dictionary<int, float> LuaTableToDict(LuaTable luaTable)
	{
		Dictionary<int, float> result = new Dictionary<int, float>();
		if (luaTable == null)
		{
			return result;
		}
		luaTable.ForEach((int key, double value) =>
		{
			result.set_Item(key, (float)value);
		});
		return result;
	}

	private static Dictionary<int, float> IntDictToFloat(Dictionary<int, int> intDict)
	{
		if (intDict == null)
		{
			return new Dictionary<int, float>();
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<int, int> item in intDict)
		{
			dictionary.set_Item(item.Key, (float)item.Value);
		}
		return dictionary;
	}

	private static string GetWordsValue(string key)
	{
		return TDWordsTable.GetValue(key);
	}

	private Dictionary<int, float> GetHeroPropertyMap(ulong heroGuid)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroGuid);
		if (hero != null)
		{
			foreach (Lens.Gameplay.Modules.BigWorld.AttrInfo attrInfo in hero.GetAttrInfoes())
			{
				dictionary.set_Item(attrInfo.id, attrInfo.baseValue + attrInfo.baseValue * attrInfo.percent / 10000f + attrInfo.extraValue);
			}
		}
		return dictionary;
	}

	public bool IsSkillLocked(Azur.Gameplay.PlayerModule.HeroData hero, int skillId)
	{
		if (hero == null)
		{
			return false;
		}
		HeroPreviewData previewHeroData = AzurWorld.heroMgr.GetPreviewHeroData(hero.guid);
		if (previewHeroData == null)
		{
			return false;
		}
		List<HeroSkillMap> heroSystemSkillList = AzurWorld.heroMgr.GetHeroSystemSkillList(previewHeroData);
		if (heroSystemSkillList == null || heroSystemSkillList.Count == 0)
		{
			return false;
		}
		HeroSkillMap? heroSkillMap = null;
		for (int i = 0; i < heroSystemSkillList.Count; i++)
		{
			if (heroSystemSkillList.get_Item(i).skillId == skillId)
			{
				heroSkillMap = heroSystemSkillList.get_Item(i);
				break;
			}
		}
		if (!heroSkillMap.HasValue)
		{
			return false;
		}
		int skillLevel = heroSkillMap.Value.skillLevel;
		if (skillLevel == 1)
		{
			TDSkillLevel skillLevel2 = TDSkillLevelTable.GetSkillLevel(skillId, skillLevel);
			if (skillLevel2 == null || skillLevel2.rowOffset == 0)
			{
				return false;
			}
			int heroLevel = skillLevel2.heroLevel;
			int heroRank = skillLevel2.heroRank;
			bool flag = hero.lv < heroLevel;
			bool flag2 = hero.heroRank < heroRank;
			return flag | flag2;
		}
		return false;
	}
}
