using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchUtility
{
	private static readonly int CatchCurrencyId = 22;

	private static float m_boundaryParam;

	private static int m_maxOverallDifficulty;

	private static int m_increaseParam;

	private static float m_maxLevelInfluenceRange;

	private static int m_minLevel;

	private static int m_petCatchReduceParam;

	private static bool bParamsInited = false;

	public static void CheckInitParams()
	{
		if (!bParamsInited)
		{
			m_boundaryParam = (float)TDGameTable.GetData("PETCATCH_BOUNDARY_PARAM").intVal / 10000f;
			m_maxOverallDifficulty = TDGameTable.GetData("PETCATCH_MAX_OVERALL_DIFFICULTY").intVal;
			m_increaseParam = TDGameTable.GetData("PETCATCH_INCREASE_PARAM").intVal;
			m_maxLevelInfluenceRange = TDGameTable.GetData("PETCATCH_MAX_LEVEL_INFLUENCE_RANGE").intVal;
			m_minLevel = TDGameTable.GetData("PETCATCH_MIN_LEVEL_INFLUENCE").intVal;
			m_petCatchReduceParam = TDGameTable.GetData("PETCATCH_REDUCE_PARAM").intVal;
			bParamsInited = true;
		}
	}

	public static float GetCatchSucessPer(TDPetCatchitem config, int catchModulus, int catchRadianModulus, AliveData data, int foodFortuneVal, int nestCoopVal = 0)
	{
		if (!IsValidDataType(data))
		{
			return 0f;
		}
		int level = data.level;
		int x = config.catchModulus + foodFortuneVal + nestCoopVal + GetWorldLevelCatchBonus(config.type, out var _);
		GetCurTotalHp(data, out var totalCurHp, out var totalMaxHp);
		int d = LuaShitManager.L_CatalogStore.DoFunc<int, int>("getPetIdSurveycoefficient", GetDataPetId(data));
		int level2 = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		int petLevel = level;
		float hpPer = totalCurHp / totalMaxHp;
		return CalcCatchRate(config, data, x, catchModulus, hpPer, catchRadianModulus, d, level2, petLevel, bIncludeGuarantee: true);
	}

	public static VarList GetCatchRateInfos(AliveData data, int catchModulus, int catchRadianModulus, int foodFortuneVal, int nestCoopVal = 0, TDPet? catchPet = null)
	{
		int catchBallType = AzurWorld.PetCatchManagerMgr.GetCatchBallType();
		return GetCatchRateInfos(data, catchModulus, catchRadianModulus, foodFortuneVal, nestCoopVal, catchPet, catchBallType);
	}

	public static VarList GetCatchRateInfos(AliveData data, int catchModulus, int catchRadianModulus, int foodFortuneVal, int nestCoopVal, TDPet? catchPet, int catchBallType)
	{
		if (!IsValidDataType(data))
		{
			return null;
		}
		CheckInitParams();
		VarList varList = VarList.Get();
		if (catchBallType == 0)
		{
			return varList;
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(catchBallType);
		int level = data.level;
		int catchModulus2 = petCatchitem.catchModulus;
		int worldLevelCatchBonus = GetWorldLevelCatchBonus(petCatchitem.type, out var _);
		GetCurTotalHp(data, out var totalCurHp, out var totalMaxHp);
		float num = totalCurHp / totalMaxHp;
		int num2 = LuaShitManager.L_CatalogStore.DoFunc<int, int>("getPetIdSurveycoefficient", GetDataPetId(data));
		int level2 = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		int petLevel = level;
		float num3 = CalcCatchRate(petCatchitem, data, catchModulus2 + foodFortuneVal + nestCoopVal + worldLevelCatchBonus, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: true, bClamp: false);
		varList.AddFloat(ClampAndFormatDisplayRate(num3));
		float num4 = CalcCatchRate(petCatchitem, data, catchModulus2 + foodFortuneVal + nestCoopVal + worldLevelCatchBonus, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false, bClamp: false);
		float num5 = num4 - CalcCatchRate(x: GetPropX(petCatchitem), config: petCatchitem, data: data, catchModules: catchModulus, hpPer: num, h: catchRadianModulus, d: num2, playerLevel: level2, petLevel: petLevel, bIncludeGuarantee: false, bClamp: false);
		float num6 = num4 - CalcCatchRate(hpPer: GetPropHP(num), config: petCatchitem, data: data, x: catchModulus2 + foodFortuneVal + nestCoopVal + worldLevelCatchBonus, catchModules: catchModulus, h: catchRadianModulus, d: num2, playerLevel: level2, petLevel: petLevel, bIncludeGuarantee: false, bClamp: false);
		float num7 = num4 - CalcCatchRate(d: GetPropD(num2), config: petCatchitem, data: data, x: catchModulus2 + foodFortuneVal + nestCoopVal + worldLevelCatchBonus, catchModules: catchModulus, hpPer: num, h: catchRadianModulus, playerLevel: level2, petLevel: petLevel, bIncludeGuarantee: false, bClamp: false);
		float num8 = 0f;
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(CatchCurrencyId);
		int num9 = level;
		float num10 = GetLevelDecreaseParam(GetMonsterType(data), (int)(num9 - currencyNum));
		num8 = ((currencyNum >= num9) ? math.min((float)(currencyNum + m_petCatchReduceParam) / (float)(num9 + m_increaseParam), m_maxLevelInfluenceRange / 10000f) : (num10 / 10000f));
		float num11 = num4 - CalcCatchRate(petCatchitem, data, catchModulus2 + nestCoopVal + worldLevelCatchBonus, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false, bClamp: false);
		float num12 = num4 - CalcCatchRate(petCatchitem, data, catchModulus2 + foodFortuneVal + worldLevelCatchBonus, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false, bClamp: false);
		float num13 = num5 + num6 + num7 + num11 + num12;
		float num14 = 0f;
		float num15 = 0f;
		float num16 = 0f;
		float value = 0f;
		float value2 = 0f;
		float value3 = 0f;
		if (num13 == 0f)
		{
			num14 = num4;
			num15 = 0f;
			num16 = 0f;
			value3 = 0f;
		}
		else if (num5 + num7 + num11 + num12 != 0f)
		{
			num14 = num5 / num13 * num4 / num8;
			num15 = num6 / num13 * num4 / num8;
			num16 = num7 / num13 * num4 / num8;
			value = num11 / num13 * num4 / num8;
			value2 = num12 / num13 * num4 / num8;
			value3 = num4 - num14 - num15 - num16;
		}
		else if (num5 == 0f && num7 == 0f && num11 == 0f && num12 == 0f)
		{
			num14 = num4;
			num15 = 0f;
			num16 = 0f;
			value = 0f;
			value2 = 0f;
		}
		float value4 = num3 - num4;
		varList.AddFloat(num14);
		varList.AddFloat(num15);
		varList.AddFloat(num16);
		varList.AddFloat(value);
		varList.AddFloat(value2);
		varList.AddFloat(value3);
		varList.AddFloat(value4);
		return varList;
	}

	public static VarList GetCatchRateBaseContribution(AliveData data, int catchModulus, int catchRadianModulus)
	{
		if (!IsValidDataType(data))
		{
			return null;
		}
		CheckInitParams();
		VarList varList = VarList.Get();
		int catchBallType = AzurWorld.PetCatchManagerMgr.GetCatchBallType();
		if (catchBallType == 0)
		{
			return varList;
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(catchBallType);
		int level = data.level;
		int catchModulus2 = petCatchitem.catchModulus;
		GetCurTotalHp(data, out var totalCurHp, out var totalMaxHp);
		float num = totalCurHp / totalMaxHp;
		int num2 = LuaShitManager.L_CatalogStore.DoFunc<int, int>("getPetIdSurveycoefficient", GetDataPetId(data));
		int level2 = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		int petLevel = level;
		level2 = Math.Max(m_minLevel, level2);
		float num3 = CalcCatchRate(petCatchitem, data, catchModulus2, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false);
		int trendX = GetTrendX(petCatchitem);
		float num4 = CalcCatchRate(petCatchitem, data, trendX, catchModulus, num, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false) - num3;
		float trendHP = GetTrendHP(num);
		float num5 = CalcCatchRate(petCatchitem, data, catchModulus2, catchModulus, trendHP, catchRadianModulus, num2, level2, petLevel, bIncludeGuarantee: false) - num3;
		int trendD = GetTrendD(num2);
		float num6 = CalcCatchRate(petCatchitem, data, catchModulus2, catchModulus, num, catchRadianModulus, trendD, level2, petLevel, bIncludeGuarantee: false) - num3;
		int trendLp = GetTrendLp(level2);
		float num7 = CalcCatchRate(petCatchitem, data, catchModulus2, catchModulus, num, catchRadianModulus, num2, trendLp, petLevel, bIncludeGuarantee: false) - num3;
		float num8 = num4 + num5 + num6 + num7;
		float value;
		float value2;
		float value3;
		float value4;
		if (Mathf.Abs(num8) < 1E-06f)
		{
			value = 0f;
			value2 = 0f;
			value3 = 0f;
			value4 = 0f;
		}
		else
		{
			value = num4 / num8;
			value2 = num5 / num8;
			value3 = num6 / num8;
			value4 = num7 / num8;
		}
		varList.AddFloat(value);
		varList.AddFloat(value2);
		varList.AddFloat(value3);
		varList.AddFloat(value4);
		return varList;
	}

	private static float CalcCatchRate(TDPetCatchitem config, AliveData data, int x, int catchModules, float hpPer, int h, int d, int playerLevel, int petLevel, bool bIncludeGuarantee, bool bClamp = true, StringBuilder diagnostics = null)
	{
		CheckInitParams();
		EMonsterType monsterType = GetMonsterType(data);
		float boundaryParam = m_boundaryParam;
		int maxOverallDifficulty = m_maxOverallDifficulty;
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(CatchCurrencyId);
		int num = petLevel + (int)(hpPer * 100f * (float)h / 10000f) - d + 1;
		int increaseParam = m_increaseParam;
		int petCatchReduceParam = m_petCatchReduceParam;
		int levelDecreaseParam = GetLevelDecreaseParam(monsterType, (int)(petLevel - currencyNum));
		float maxLevelInfluenceRange = m_maxLevelInfluenceRange;
		_ = m_minLevel;
		float num2 = 0f;
		if (x <= num)
		{
			if (x >= petLevel)
			{
				float num3 = (float)(x - petLevel) * (float)(x - petLevel);
				float num4 = 2 * x * (num - petLevel) + 1;
				num2 = num3 / num4 + boundaryParam;
			}
			else
			{
				num2 = boundaryParam * (1f - (float)num / (float)maxOverallDifficulty);
			}
		}
		else
		{
			num2 = Math.Max(1f - (float)(num + petLevel) / (float)x / 2f, boundaryParam);
		}
		float num5 = num2 * (float)catchModules / 10000f * Math.Min((float)(currencyNum + petCatchReduceParam) / (float)(petLevel + increaseParam), maxLevelInfluenceRange / 10000f);
		if (currencyNum < petLevel)
		{
			num5 = num2 * (float)catchModules / 10000f * (float)levelDecreaseParam / 10000f;
		}
		float num6 = (bClamp ? Math.Min(num5, 1f) : num5) * 100f;
		if (bIncludeGuarantee)
		{
			List<int> list = null;
			List<int> list2 = null;
			List<int> list3 = null;
			switch (monsterType)
			{
			case EMonsterType.Normal:
				list = config.normalStartNum;
				list2 = config.normalUpRate;
				list3 = config.normalGuaranteeNum;
				break;
			case EMonsterType.Elite:
				list = config.eliteStartNum;
				list2 = config.eliteUpRate;
				list3 = config.eliteGuaranteeNum;
				break;
			case EMonsterType.BOSS:
				list = config.bossStartNum;
				list2 = config.bossUpRate;
				list3 = config.bossGuaranteeNum;
				break;
			}
			if (list != null && list.Count > 0)
			{
				int curWorldId = AzurWorld.Instance.CurWorldId;
				LuaTable table = LuaShitManager.GetTable("L_WorldMapLvStore");
				int catchWorldDifficulty = GetCatchWorldDifficulty(curWorldId, table);
				if (catchWorldDifficulty > 0)
				{
					int num7 = catchWorldDifficulty - 1;
					if (num7 < list.Count)
					{
						int targetMonsterEntityHistoryCatchNum = StoreManager.GetStore<PetStore>().GetTargetMonsterEntityHistoryCatchNum(data.entityId, config.type);
						int num8 = list.get_Item(num7);
						if (diagnostics != null)
						{
							int num9 = ((list2 != null && num7 < list2.Count) ? list2.get_Item(num7) : (-1));
							int num10 = ((list3 != null && num7 < list3.Count) ? list3.get_Item(num7) : (-1));
							diagnostics.AppendFormat(" used={0} need={1} upRate={2} hardNum={3} state={4}", targetMonsterEntityHistoryCatchNum, num8, num9, num10, (targetMonsterEntityHistoryCatchNum < num8) ? "not_started" : ((num10 > 0 && targetMonsterEntityHistoryCatchNum + 1 >= num10) ? "hard" : ((num9 < 0) ? "up_rate_not_configured" : "soft")));
						}
						if (targetMonsterEntityHistoryCatchNum >= num8)
						{
							int num11 = -1;
							if (num7 < list3.Count)
							{
								num11 = list3.get_Item(num7);
							}
							if (num11 > 0 && targetMonsterEntityHistoryCatchNum + 1 >= num11)
							{
								num6 = 100f;
							}
							else if (num7 < list2.Count)
							{
								float x2 = (float)list2.get_Item(num7) / 10000f;
								int num12 = targetMonsterEntityHistoryCatchNum + 1 - num8;
								float num13 = math.pow(x2, num12);
								num6 *= num13;
							}
						}
					}
					else
					{
						diagnostics?.Append(" state=difficulty_not_configured");
					}
				}
				else
				{
					diagnostics?.Append(" state=invalid_difficulty");
				}
			}
			else
			{
				diagnostics?.Append(" state=no_start_config");
			}
		}
		if (bClamp)
		{
			num6 = ClampAndFormatDisplayRate(num6);
		}
		return num6;
	}

	private static int GetCatchWorldDifficulty(int sceneId, LuaTable worldMapLvStore, StringBuilder diagnostics = null)
	{
		ActiveDoorScene activeDoorSceneBySceneId = StoreManager.GetStore<MapStore>().GetActiveDoorSceneBySceneId(sceneId);
		if (activeDoorSceneBySceneId != null && activeDoorSceneBySceneId.worldLevel != 0)
		{
			diagnostics?.AppendFormat(" source=door doorId={0} doorMap={1}", activeDoorSceneBySceneId.doorObjId, activeDoorSceneBySceneId.doorMapId);
			return (int)activeDoorSceneBySceneId.worldLevel;
		}
		diagnostics?.Append(" source=map");
		return worldMapLvStore.DoFunc<int, int>("getNowLevel", sceneId);
	}

	private static int GetWorldLevelCatchBonus(int cardType, out int areaId)
	{
		areaId = -1;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		LuaTable table = LuaShitManager.GetTable("L_WorldMapLvStore");
		if (table == null)
		{
			return 0;
		}
		int catchWorldDifficulty = GetCatchWorldDifficulty(curWorldId, table);
		if (catchWorldDifficulty <= 0)
		{
			return 0;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.entity?.data == null)
		{
			return 0;
		}
		Vector3 position = controllingHeroEntity.entity.data.GetPosition();
		TDPetCatchitemWorldTable instance = TDBaseTable<TDPetCatchitemWorldTable, TDPetCatchitemWorld, int>.GetInstance();
		if (instance.count <= 0)
		{
			return 0;
		}
		foreach (KeyValuePair<int, TDPetCatchitemWorld> item in instance)
		{
			TDPetCatchitemWorld value = item.Value;
			if (value.type != cardType || value.worldDifficultyPlus != catchWorldDifficulty)
			{
				continue;
			}
			Dictionary<int, int> areaPlus = value.areaPlus;
			if (areaPlus == null)
			{
				return 0;
			}
			float num = float.MaxValue;
			int result = 0;
			foreach (KeyValuePair<int, int> item2 in areaPlus)
			{
				TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item2.Key);
				if (data.sceneId == curWorldId && data.IsInArea(position, needHeightCheck: true))
				{
					float num2 = data.AABBArea();
					if (!(num2 >= num))
					{
						num = num2;
						areaId = item2.Key;
						result = item2.Value;
					}
				}
			}
			return result;
		}
		return 0;
	}

	public static string GetCatchRateDiagnosticInfo(TDPetCatchitem config, int catchModulus, int catchRadianModulus, AliveData data, int foodFortuneVal)
	{
		StringBuilder stringBuilder = new StringBuilder(192);
		int curWorldId = AzurWorld.Instance.CurWorldId;
		stringBuilder.AppendFormat("scene={0}", curWorldId);
		LuaTable table = LuaShitManager.GetTable("L_WorldMapLvStore");
		int num = ((table != null) ? GetCatchWorldDifficulty(curWorldId, table, stringBuilder) : (-999));
		stringBuilder.AppendFormat(" diff={0}", num);
		int worldLevelCatchBonus = GetWorldLevelCatchBonus(config.type, out var areaId);
		stringBuilder.AppendFormat(" area={0} worldBonus={1}", areaId, worldLevelCatchBonus);
		int x = config.catchModulus + foodFortuneVal + worldLevelCatchBonus;
		GetCurTotalHp(data, out var totalCurHp, out var totalMaxHp);
		int d = LuaShitManager.L_CatalogStore.DoFunc<int, int>("getPetIdSurveycoefficient", GetDataPetId(data));
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		float result = CalcCatchRate(config, data, x, catchModulus, totalCurHp / totalMaxHp, catchRadianModulus, d, level, data.level, bIncludeGuarantee: true, bClamp: false, stringBuilder);
		stringBuilder.AppendFormat(" local={0:F2}%", ClampAndFormatDisplayRate(result));
		return stringBuilder.ToString();
	}

	public static string GetCatchRateDebugInfo(TDPetCatchitem config, int catchModulus, int catchRadianModulus, AliveData data, int foodFortuneVal, int nestCoopVal = 0)
	{
		if (config == null || data == null)
		{
			return string.Empty;
		}
		CheckInitParams();
		int worldLevelCatchBonus = GetWorldLevelCatchBonus(config.type, out var areaId);
		int num = config.catchModulus + foodFortuneVal + nestCoopVal + worldLevelCatchBonus;
		GetCurTotalHp(data, out var totalCurHp, out var totalMaxHp);
		float num2 = ((totalMaxHp > 0f) ? (totalCurHp / totalMaxHp) : 0f);
		int level = data.level;
		int num3 = LuaShitManager.L_CatalogStore.DoFunc<int, int>("getPetIdSurveycoefficient", GetDataPetId(data));
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(CatchCurrencyId);
		int num4 = level + (int)(num2 * 100f * (float)catchRadianModulus / 10000f) - num3 + 1;
		int levelDecreaseParam = GetLevelDecreaseParam(GetMonsterType(data), (int)(level - currencyNum));
		LuaTable table = LuaShitManager.GetTable("L_WorldMapLvStore");
		int num5 = ((table != null) ? GetCatchWorldDifficulty(AzurWorld.Instance.CurWorldId, table) : (-999));
		return $"hp={totalCurHp:F0}/{totalMaxHp:F0}({num2:P1}) x={num}(world+{worldLevelCatchBonus}) y(lv)={level} z={num4} h={catchRadianModulus} d={num3} l={currencyNum} i={levelDecreaseParam} n_d={catchModulus} diff={num5} area={areaId}";
	}

	private static float ClampAndFormatDisplayRate(float result)
	{
		if (result >= 100f)
		{
			result = 100f;
		}
		else if (result >= 1f)
		{
			result = Mathf.Floor(result * 100f + 0.5f) / 100f;
		}
		else if (result < 1f)
		{
			float num = Mathf.Floor(result * 100f + 0.5f);
			num = ((num <= 0f) ? 1f : num);
			result = num / 100f;
		}
		result = Mathf.Clamp(result, 0f, 100f);
		return result;
	}

	public static int GetLevelDecreaseParam(EMonsterType monsterType, int levelDelta)
	{
		if (levelDelta <= 0)
		{
			return 10000;
		}
		TDPetLevelDecay data = TDBaseTable<TDPetLevelDecayTable, TDPetLevelDecay, int>.GetData(levelDelta);
		return monsterType switch
		{
			EMonsterType.BOSS => data.bossCatchDeacy, 
			EMonsterType.Elite => data.elitelCatchDeacy, 
			_ => data.normalCatchDeacy, 
		};
	}

	private static float LimitCatchRateValueInfo(float value)
	{
		float num = value;
		if (num >= 1f)
		{
			num = Mathf.Floor(num * 10f) / 10f;
		}
		else if (num < 1f)
		{
			num = Mathf.Floor(num * 100f) / 100f;
		}
		return num;
	}

	private static int GetPropX(TDPetCatchitem config)
	{
		int num = config.type - 1;
		if (num < 1)
		{
			return config.catchModulus / 2;
		}
		return TDPetCatchitemTable.GetPetCatchitem(num).catchModulus;
	}

	private static float GetPropHP(float curHpPer)
	{
		int intVal = TDGameTable.GetData("PET_STARLINK_STEP_REMAIN_HP").intVal;
		return math.min(curHpPer * 100f + (float)intVal, 100f) / 100f;
	}

	private static int GetPropD(int curD)
	{
		int intVal = TDGameTable.GetData("PET_STARLINK_STEP_D").intVal;
		return math.max(curD - intVal, 1);
	}

	private static int GetTrendX(TDPetCatchitem config)
	{
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(config.type + 1);
		if (petCatchitem != null)
		{
			return petCatchitem.catchModulus;
		}
		return config.catchModulus;
	}

	private static float GetTrendHP(float curHpPer)
	{
		int intVal = TDGameTable.GetData("PET_STARLINK_STEP_REMAIN_HP").intVal;
		return math.max(curHpPer * 100f - (float)intVal, 1f) / 100f;
	}

	private static int GetTrendD(int curD)
	{
		int intVal = TDGameTable.GetData("PET_STARLINK_STEP_D").intVal;
		return math.min(curD + intVal, 21);
	}

	private static int GetTrendLp(int curLp)
	{
		int intVal = TDGameTable.GetData("PET_STARLINK_STEP_Lpa").intVal;
		int intVal2 = TDGameTable.GetData("PET_STARLINK_STEP_Lpb").intVal;
		float num = ((float)intVal - (float)curLp) / (float)intVal2;
		return curLp + math.max((int)num, 1);
	}

	private static bool IsValidDataType(AliveData data)
	{
		if (data is MonsterData || data is KiBoBossData)
		{
			return true;
		}
		MJLog.LogError("不支持星结计算的实体数据类型！");
		return false;
	}

	private static void GetCurTotalHp(AliveData data, out float totalCurHp, out float totalMaxHp)
	{
		totalCurHp = data.GetTotalHp();
		totalMaxHp = data.GetTotalMaxHp();
	}

	private static int GetDataPetId(AliveData data)
	{
		if (data is MonsterData { config: var config })
		{
			return config.GetBasePetId();
		}
		if (data is KiBoBossData { config: var config2 })
		{
			return config2.GetBasePetId();
		}
		return 0;
	}

	private static EMonsterType GetMonsterType(AliveData data)
	{
		if (data is MonsterData monsterData)
		{
			return monsterData.monsterType;
		}
		if (data is KiBoBossData)
		{
			return EMonsterType.BOSS;
		}
		return EMonsterType.Normal;
	}
}
