#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class BDUtils
{
	public static List<BdWeightData> DrawCards(World world, Entity playerEntity, int bdModeId, int bdTriggerSeq, bool isRoleBD, int num, List<int> exclusion = null)
	{
		List<BdWeightData> bdIds = CollectionPool<List<BdWeightData>, BdWeightData>.Get();
		if (playerEntity == null)
		{
			return bdIds;
		}
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return bdIds;
		}
		List<int> bDLibraryByBDMode = GetBDLibraryByBDMode(world, playerEntity, component, bdModeId);
		if (bDLibraryByBDMode.Count == 0)
		{
			return bdIds;
		}
		int baseRoleId = 0;
		if (isRoleBD)
		{
			baseRoleId = GetPlayerRoleId(playerEntity);
		}
		ModePassiveSkillThrow modePassiveSkillThrow = GetModePassiveSkillThrow(world, bdModeId, bdTriggerSeq);
		PassiveSkillGrouping passiveSkillGrouping = GetPassiveSkillGrouping(world, bdModeId);
		List<BdWeightData> list = CalculateWeights(world, playerEntity, bDLibraryByBDMode, modePassiveSkillThrow, passiveSkillGrouping, isRoleBD, baseRoleId, exclusion);
		SelectBDs(world, list, num, ref bdIds);
		if (bdIds.Count < num && exclusion != null && exclusion.Count > 0)
		{
			int x = num - bdIds.Count;
			x = math.min(x, exclusion.Count);
			for (int i = bdIds.Count; i < num; i++)
			{
				int index = exclusion.Count - x;
				BdWeightData item = new BdWeightData
				{
					BdId = exclusion[index]
				};
				bdIds.Add(item);
			}
		}
		CollectionPool<List<BdWeightData>, BdWeightData>.Release(list);
		return bdIds;
	}

	public static List<BdWeightData> DrawStoreCards(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, int bdModeId, int bdTriggerSeq, bool isRoleBD, int num, List<int> exclusion, HashSet<int> penaltySet, List<uint> conuterPlayerIds, out int maxRecommand)
	{
		List<BdWeightData> bdIds = CollectionPool<List<BdWeightData>, BdWeightData>.Get();
		maxRecommand = 0;
		if (playerEntity == null)
		{
			return bdIds;
		}
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return bdIds;
		}
		List<int> bDLibraryByBDMode = GetBDLibraryByBDMode(world, playerEntity, component, bdModeId);
		if (bDLibraryByBDMode.Count == 0)
		{
			return bdIds;
		}
		int playerRoleId = GetPlayerRoleId(playerEntity);
		ModePassiveSkillThrow modePassiveSkillThrow = GetModePassiveSkillThrow(world, bdModeId, bdTriggerSeq);
		PassiveSkillGrouping passiveSkillGrouping = GetPassiveSkillGrouping(world, bdModeId);
		List<BdWeightData> list = CalculateRecommandWeights(world, playerEntity, globalStoreComp, bDLibraryByBDMode, modePassiveSkillThrow, passiveSkillGrouping, isRoleBD, playerRoleId, exclusion, penaltySet, conuterPlayerIds, out maxRecommand);
		SelectBDs(world, list, num, ref bdIds);
		if (bdIds.Count < num && exclusion != null && exclusion.Count > 0)
		{
			int x = num - bdIds.Count;
			x = math.min(x, exclusion.Count);
			for (int i = bdIds.Count; i < num; i++)
			{
				int index = exclusion.Count - x;
				BdWeightData item = new BdWeightData
				{
					BdId = exclusion[index]
				};
				bdIds.Add(item);
			}
		}
		CollectionPool<List<BdWeightData>, BdWeightData>.Release(list);
		return bdIds;
	}

	public static List<int> GetBDLibraryByBDMode(World world, Entity playerEntity, PlayerBDDataComponent bdDataComp, int bdModeId)
	{
		if (bdDataComp.BDLibrary == null)
		{
			bdDataComp.BDLibrary = new Dictionary<int, List<int>>();
		}
		if (!bdDataComp.BDLibrary.TryGetValue(bdModeId, out List<int> value))
		{
			value = CollectionPool<List<int>, int>.Get();
			bdDataComp.BDLibrary.Add(bdModeId, value);
			VersionList<RoleInfo> roleDatas = playerEntity.GetComponent<PlayerRoleConfigComponent, Game>().RoleDatas;
			Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
			ModePassiveSkillGroupGradePick modePassiveSkillGroupGradePick = tables.TbModePassiveSkillGroupGradePick.Get(bdModeId);
			if (modePassiveSkillGroupGradePick == null)
			{
				return value;
			}
			PassiveSkillGrouping passiveSkillGrouping = tables.TbPassiveSkillGrouping.Get(modePassiveSkillGroupGradePick.BDGroup);
			if (passiveSkillGrouping == null)
			{
				return value;
			}
			if (passiveSkillGrouping.BlockAccountBD)
			{
				value.AddRange(passiveSkillGrouping.BdMap.Keys);
				return value;
			}
			for (int i = 0; i < roleDatas.Count; i++)
			{
				RoleInfo roleInfo = roleDatas.get_Item(i);
				if (roleInfo.RoleId == 0)
				{
					continue;
				}
				GlobalContextComponent globalComponent = world.GetGlobalComponent<GlobalContextComponent>();
				if ((globalComponent != null && globalComponent.CmdLineArgs.IsDirectTest) || roleInfo.BDGrpIdList.Count == 0)
				{
					value.AddRange(passiveSkillGrouping.BdMap.Keys);
					continue;
				}
				foreach (int bDGrpId in roleInfo.BDGrpIdList)
				{
					if (bDGrpId == 0)
					{
						continue;
					}
					AccountSkillPassive accountSkillPassive = tables.TbAccountSkillPassive.Get(bDGrpId);
					if (accountSkillPassive == null)
					{
						continue;
					}
					foreach (int bdGroup in accountSkillPassive.BdGroupList)
					{
						if (passiveSkillGrouping.BdMap.ContainsKey(bdGroup))
						{
							value.Add(bdGroup);
						}
					}
				}
			}
		}
		return value;
	}

	private static List<BdWeightData> CalculateWeights(World world, Entity playerEntity, List<int> oriBDLibrary, ModePassiveSkillThrow modePassiveSkillThrow, PassiveSkillGrouping passiveSkillGrouping, bool isRole, int baseRoleId = 0, List<int> exclusion = null, HashSet<int> penaltySet = null, int penaltyFactor = 0)
	{
		List<BdWeightData> list = CollectionPool<List<BdWeightData>, BdWeightData>.Get();
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return list;
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbPassiveSkillGroup tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = tables.TbPassiveSkillGroupWeight;
		Dictionary<int, int> gradeWeightDic = null;
		ChooseGrade(modePassiveSkillThrow, 1, ref gradeWeightDic);
		VersionList<int> versionList = (isRole ? component.RoleBDGrooveList : component.BDGrooveList);
		foreach (int item2 in oriBDLibrary)
		{
			if (versionList.Contains(item2) || (exclusion != null && exclusion.Contains(item2)))
			{
				continue;
			}
			PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup.Get(item2);
			if (passiveSkillGroup == null)
			{
				continue;
			}
			PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(item2);
			if (passiveSkillGroupWeight == null)
			{
				Log.Error($"[BDUtils] 配置异常，_tbPassiveSkillGroupWeight缺失，{item2}");
			}
			else
			{
				if ((isRole && passiveSkillGroup.RoleBaseID != baseRoleId) || CheckExcluCond(passiveSkillGroupWeight, versionList) > 0)
				{
					continue;
				}
				int num = 0;
				int value = 0;
				passiveSkillGrouping.BdMap.TryGetValue(item2, out value);
				if (gradeWeightDic.ContainsKey(passiveSkillGroup.GradeLevel))
				{
					num = value * gradeWeightDic[passiveSkillGroup.GradeLevel];
				}
				BdWeightData item = new BdWeightData(item2);
				if (num > 0)
				{
					int num2 = CheckPreCond(passiveSkillGroupWeight, versionList);
					if (num2 <= 0 && num2 < 0)
					{
						if (passiveSkillGroupWeight.PreWeight <= 0)
						{
							continue;
						}
						num = (int)((float)(num * passiveSkillGroupWeight.PreWeight) / 1000f);
					}
					if (penaltySet != null && penaltySet.Contains(item2))
					{
						num = (int)((float)(num * penaltyFactor) / 1000f);
					}
					item.Weight = num;
				}
				list.Add(item);
			}
		}
		return list;
	}

	private static List<BdWeightData> CalculateRecommandWeights(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, List<int> oriBDLibrary, ModePassiveSkillThrow modePassiveSkillThrow, PassiveSkillGrouping passiveSkillGrouping, bool isRole, int baseRoleId, List<int> exclusion, HashSet<int> penaltySet, List<uint> conuterPlayerIds, out int maxRecommand)
	{
		List<BdWeightData> list = CollectionPool<List<BdWeightData>, BdWeightData>.Get();
		maxRecommand = 0;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return list;
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbPassiveSkillGroup tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = tables.TbPassiveSkillGroupWeight;
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		Dictionary<int, int> gradeWeightDic = null;
		ChooseGrade(modePassiveSkillThrow, 1, ref gradeWeightDic);
		VersionList<int> versionList = (isRole ? component.RoleBDGrooveList : component.BDGrooveList);
		RoleBaseConfig roleBaseConfig = tbRoleBase.Get(baseRoleId);
		List<PlayerBDDataComponent> list2 = null;
		List<int> list3 = null;
		if (conuterPlayerIds != null)
		{
			list2 = CollectionPool<List<PlayerBDDataComponent>, PlayerBDDataComponent>.Get();
			list3 = CollectionPool<List<int>, int>.Get();
			foreach (uint conuterPlayerId in conuterPlayerIds)
			{
				Entity entity = world.GetEntity(conuterPlayerId);
				if (entity != null)
				{
					PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
					if (component2 != null)
					{
						list2.Add(component2);
					}
					int playerRoleId = GetPlayerRoleId(entity);
					RoleBaseConfig roleBaseConfig2 = tbRoleBase.Get(playerRoleId);
					if (roleBaseConfig2 != null)
					{
						list3.Add(roleBaseConfig2.TypeOfBD);
					}
				}
			}
		}
		foreach (int item2 in oriBDLibrary)
		{
			if (versionList.Contains(item2) || (exclusion != null && exclusion.Contains(item2)))
			{
				continue;
			}
			PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup.Get(item2);
			if (passiveSkillGroup == null)
			{
				continue;
			}
			PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(item2);
			if (passiveSkillGroupWeight == null)
			{
				Log.Error($"[BDUtils] 配置异常，_tbPassiveSkillGroupWeight缺失，{item2}");
			}
			else
			{
				if ((isRole && passiveSkillGroup.RoleBaseID != baseRoleId) || CheckExcluCond(passiveSkillGroupWeight, versionList) > 0)
				{
					continue;
				}
				int num = 0;
				int value = 0;
				passiveSkillGrouping.BdMap.TryGetValue(item2, out value);
				if (gradeWeightDic.ContainsKey(passiveSkillGroup.GradeLevel))
				{
					num = value * gradeWeightDic[passiveSkillGroup.GradeLevel];
				}
				BdWeightData item = new BdWeightData(item2);
				if (num > 0)
				{
					bool flag = false;
					int num2 = CheckPreCond(passiveSkillGroupWeight, versionList);
					if (num2 > 0)
					{
						flag = true;
						item.RecommendWeight = passiveSkillGroupWeight.PreRecommendCoef;
					}
					else if (num2 < 0)
					{
						item.RecommendWeight = 1000;
						if (passiveSkillGroupWeight.PreWeight <= 0)
						{
							continue;
						}
						num = (int)((float)(num * passiveSkillGroupWeight.PreWeight) / 1000f);
					}
					else
					{
						item.RecommendWeight = 1000;
					}
					if (penaltySet != null && penaltySet.Contains(item2))
					{
						if (globalStoreComp.DemotionFactor == 0)
						{
							num = 0;
						}
						else
						{
							num = (int)((float)(num * globalStoreComp.DemotionFactor) / 1000f);
							num = math.max(num, 1);
						}
					}
					bool flag2 = passiveSkillGroupWeight.MaxWeightRate > 0;
					bool flag3 = passiveSkillGroupWeight.MaxRecommend > 0;
					if (flag2 | flag3)
					{
						int num3 = 1000;
						int num4 = 1000;
						foreach (int roleBDGroove in component.RoleBDGrooveList)
						{
							if (flag2 && passiveSkillGroupWeight.CoWeightRate.ContainsKey(roleBDGroove))
							{
								num3 = (int)((float)num3 * ((float)passiveSkillGroupWeight.CoWeightRate[roleBDGroove] / 1000f));
							}
							if (flag3 && passiveSkillGroupWeight.CoRecommend.ContainsKey(roleBDGroove))
							{
								num4 = (int)((float)num4 * ((float)passiveSkillGroupWeight.CoRecommend[roleBDGroove] / 1000f));
							}
						}
						foreach (int bDGroove in component.BDGrooveList)
						{
							if (flag2 && passiveSkillGroupWeight.CoWeightRate.ContainsKey(bDGroove))
							{
								num3 = (int)((float)num3 * ((float)passiveSkillGroupWeight.CoWeightRate[bDGroove] / 1000f));
							}
							if (flag3 && passiveSkillGroupWeight.CoRecommend.ContainsKey(bDGroove))
							{
								num4 = (int)((float)num4 * ((float)passiveSkillGroupWeight.CoRecommend[bDGroove] / 1000f));
							}
						}
						if (flag2 && passiveSkillGroupWeight.RoleWeightRate.ContainsKey(roleBaseConfig.TypeOfBD))
						{
							float num5 = (float)passiveSkillGroupWeight.RoleWeightRate[roleBaseConfig.TypeOfBD] / 1000f;
							num3 = (int)((float)num3 * num5);
						}
						if (flag3 && passiveSkillGroupWeight.RoleRecommend.ContainsKey(roleBaseConfig.TypeOfBD))
						{
							float num6 = (float)passiveSkillGroupWeight.RoleRecommend[roleBaseConfig.TypeOfBD] / 1000f;
							num4 = (int)((float)num4 * num6);
						}
						if (conuterPlayerIds != null && conuterPlayerIds.Count > 0)
						{
							if (flag2)
							{
								foreach (KeyValuePair<int, int> item3 in passiveSkillGroupWeight.EnemyWeightRate)
								{
									int num7 = 0;
									for (int i = 0; i < list2.Count; i++)
									{
										PlayerBDDataComponent playerBDDataComponent = list2[i];
										if (playerBDDataComponent.RoleBDGrooveList.Contains(item3.Key))
										{
											num7 += globalStoreComp.CounterRatio[i];
										}
										if (playerBDDataComponent.BDGrooveList.Contains(item3.Key))
										{
											num7 += globalStoreComp.CounterRatio[i];
										}
									}
									if (num7 > 0)
									{
										num3 = (int)((float)num3 * ((float)(item3.Value * (1000 + num7)) / 1000000f));
									}
								}
								foreach (KeyValuePair<int, int> item4 in passiveSkillGroupWeight.EnemyRoleWeightRate)
								{
									int num8 = 0;
									for (int j = 0; j < list3.Count; j++)
									{
										if (list3[j] == item4.Key)
										{
											num8 += globalStoreComp.CounterRatio[j];
										}
									}
									if (num8 > 0)
									{
										num3 = (int)((float)num3 * ((float)(item4.Value * (1000 + num8)) / 1000000f));
									}
								}
							}
							if (flag3)
							{
								foreach (KeyValuePair<int, int> item5 in passiveSkillGroupWeight.EnemyRecommend)
								{
									int num9 = 0;
									for (int k = 0; k < list2.Count; k++)
									{
										PlayerBDDataComponent playerBDDataComponent2 = list2[k];
										if (playerBDDataComponent2.RoleBDGrooveList.Contains(item5.Key))
										{
											num9 += globalStoreComp.RecommandCounterRatio[k];
										}
										if (playerBDDataComponent2.BDGrooveList.Contains(item5.Key))
										{
											num9 += globalStoreComp.RecommandCounterRatio[k];
										}
									}
									if (num9 > 0)
									{
										num4 = (int)((float)num4 * ((float)(item5.Value * (1000 + num9)) / 1000000f));
									}
								}
								foreach (KeyValuePair<int, int> item6 in passiveSkillGroupWeight.EnemyRoleRecommend)
								{
									int num10 = 0;
									for (int l = 0; l < list3.Count; l++)
									{
										if (list3[l] == item6.Key)
										{
											num10 += globalStoreComp.RecommandCounterRatio[l];
										}
									}
									if (num10 > 0)
									{
										num4 = (int)((float)num4 * ((float)(item6.Value * (1000 + num10)) / 1000000f));
									}
								}
							}
						}
						if (flag2)
						{
							num3 = ((num3 >= 0) ? math.clamp(num3, 0, passiveSkillGroupWeight.MaxWeightRate) : passiveSkillGroupWeight.MaxWeightRate);
							num = (int)((float)num * ((float)num3 / 1000f));
						}
						num4 = ((num4 >= 0) ? math.clamp(num4, 0, passiveSkillGroupWeight.MaxRecommend) : passiveSkillGroupWeight.MaxRecommend);
						if (num4 > 1000)
						{
							flag = true;
						}
						if (flag && item.RecommendWeight > 0)
						{
							float num11 = (float)(item.RecommendWeight * num4) / 1000f;
							item.RecommendWeight = (int)num11;
							if (item.RecommendWeight > maxRecommand)
							{
								maxRecommand = item.RecommendWeight;
							}
						}
						else
						{
							item.RecommendWeight = 0;
						}
					}
					item.Weight = num;
				}
				list.Add(item);
			}
		}
		return list;
	}

	public static void CheckAndCalcuRecommand(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, bool isRole, int baseRoleId, List<uint> conuterPlayerIds)
	{
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbPassiveSkillGroup tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = tables.TbPassiveSkillGroupWeight;
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		VersionList<int> groovyBdList = (isRole ? component.RoleBDGrooveList : component.BDGrooveList);
		RoleBaseConfig roleBaseConfig = tbRoleBase.Get(baseRoleId);
		List<PlayerBDDataComponent> list = null;
		List<int> list2 = null;
		if (conuterPlayerIds != null)
		{
			list = CollectionPool<List<PlayerBDDataComponent>, PlayerBDDataComponent>.Get();
			list2 = CollectionPool<List<int>, int>.Get();
			foreach (uint conuterPlayerId in conuterPlayerIds)
			{
				Entity entity = world.GetEntity(conuterPlayerId);
				if (entity != null)
				{
					PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
					if (component2 != null)
					{
						list.Add(component2);
					}
					int playerRoleId = GetPlayerRoleId(entity);
					RoleBaseConfig roleBaseConfig2 = tbRoleBase.Get(playerRoleId);
					if (roleBaseConfig2 != null)
					{
						list2.Add(roleBaseConfig2.TypeOfBD);
					}
				}
			}
		}
		VersionList<GoodsInfo> versionList = (isRole ? playerStoreComp.roleBDGoodsList : playerStoreComp.normalBDGoodsList);
		int num = (isRole ? playerStoreComp.maxRoleRecommand : playerStoreComp.maxNormalRecommand);
		bool flag = false;
		int num2 = (int)((float)(num * globalStoreComp.RecommendFactor) / 1000f);
		for (int i = 0; i < versionList.Count; i++)
		{
			GoodsInfo value = versionList.get_Item(i);
			if (tbPassiveSkillGroup.Get(value.actuaId) == null)
			{
				continue;
			}
			PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(value.actuaId);
			if (passiveSkillGroupWeight == null)
			{
				Log.Error($"[BDUtils] 配置异常，_tbPassiveSkillGroupWeight缺失，{value.actuaId}");
				continue;
			}
			bool flag2 = false;
			if (CheckPreCond(passiveSkillGroupWeight, groovyBdList) > 0)
			{
				flag2 = true;
				value.weight = passiveSkillGroupWeight.PreRecommendCoef;
			}
			else
			{
				value.weight = 1000;
			}
			if (passiveSkillGroupWeight.MaxRecommend > 0)
			{
				int num3 = 1000;
				foreach (int roleBDGroove in component.RoleBDGrooveList)
				{
					if (passiveSkillGroupWeight.CoRecommend.ContainsKey(roleBDGroove))
					{
						num3 = (int)((float)num3 * ((float)passiveSkillGroupWeight.CoRecommend[roleBDGroove] / 1000f));
					}
				}
				foreach (int bDGroove in component.BDGrooveList)
				{
					if (passiveSkillGroupWeight.CoRecommend.ContainsKey(bDGroove))
					{
						num3 = (int)((float)num3 * ((float)passiveSkillGroupWeight.CoRecommend[bDGroove] / 1000f));
					}
				}
				if (passiveSkillGroupWeight.RoleRecommend.ContainsKey(roleBaseConfig.TypeOfBD))
				{
					float num4 = (float)passiveSkillGroupWeight.RoleRecommend[roleBaseConfig.TypeOfBD] / 1000f;
					num3 = (int)((float)num3 * num4);
				}
				if (conuterPlayerIds != null && conuterPlayerIds.Count > 0)
				{
					foreach (KeyValuePair<int, int> item in passiveSkillGroupWeight.EnemyRecommend)
					{
						int num5 = 0;
						for (int j = 0; j < list.Count; j++)
						{
							PlayerBDDataComponent playerBDDataComponent = list[j];
							if (playerBDDataComponent.RoleBDGrooveList.Contains(item.Key))
							{
								num5 += globalStoreComp.CounterRatio[j];
							}
							if (playerBDDataComponent.BDGrooveList.Contains(item.Key))
							{
								num5 += globalStoreComp.CounterRatio[j];
							}
						}
						if (num5 > 0)
						{
							num3 = (int)((float)num3 * ((float)(item.Value * (1000 + num5)) / 1000000f));
						}
					}
					foreach (KeyValuePair<int, int> item2 in passiveSkillGroupWeight.EnemyRoleRecommend)
					{
						int num6 = 0;
						for (int k = 0; k < list2.Count; k++)
						{
							if (list2[k] == item2.Key)
							{
								num6 += globalStoreComp.CounterRatio[k];
							}
						}
						if (num6 > 0)
						{
							num3 = (int)((float)num3 * ((float)(item2.Value * (1000 + num6)) / 1000000f));
						}
					}
				}
				num3 = ((num3 >= 0) ? math.clamp(num3, 0, passiveSkillGroupWeight.MaxRecommend) : passiveSkillGroupWeight.MaxRecommend);
				if (num3 > 1000)
				{
					flag2 = true;
				}
				if (flag2)
				{
					float num7 = (float)(value.weight * num3) / 1000f;
					value.weight = (int)num7;
					if (value.weight < num2)
					{
						value.weight = 0;
					}
					else if (value.weight > num)
					{
						num = value.weight;
						flag = true;
						if (isRole)
						{
							playerStoreComp.maxRoleRecommand = value.weight;
						}
						else
						{
							playerStoreComp.maxNormalRecommand = value.weight;
						}
					}
				}
				else
				{
					value.weight = 0;
				}
			}
			versionList.set_Item(i, value);
		}
		if (!flag)
		{
			return;
		}
		num2 = (int)((float)(num * globalStoreComp.RecommendFactor) / 1000f);
		for (int l = 0; l < versionList.Count; l++)
		{
			GoodsInfo goodsInfo = versionList.get_Item(l);
			if (goodsInfo.weight != 0 && goodsInfo.weight < num2)
			{
				goodsInfo.weight = 0;
			}
		}
	}

	public static GoodsInfo CalculateRecommand(World world, Entity playerEntity, GoodsInfo goodsInfo, bool isRole, int baseRoleId, List<int> conuterPlayerRate, List<uint> conuterPlayerIds)
	{
		goodsInfo.weight = 0;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return goodsInfo;
		}
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbPassiveSkillGroup tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = tables.TbPassiveSkillGroupWeight;
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		VersionList<int> groovyBdList = (isRole ? component.RoleBDGrooveList : component.BDGrooveList);
		RoleBaseConfig roleBaseConfig = tbRoleBase.Get(baseRoleId);
		List<PlayerBDDataComponent> list = null;
		List<int> list2 = null;
		if (conuterPlayerIds != null)
		{
			list = CollectionPool<List<PlayerBDDataComponent>, PlayerBDDataComponent>.Get();
			list2 = CollectionPool<List<int>, int>.Get();
			foreach (uint conuterPlayerId in conuterPlayerIds)
			{
				Entity entity = world.GetEntity(conuterPlayerId);
				if (entity != null)
				{
					PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
					if (component2 != null)
					{
						list.Add(component2);
					}
					int playerRoleId = GetPlayerRoleId(entity);
					RoleBaseConfig roleBaseConfig2 = tbRoleBase.Get(playerRoleId);
					if (roleBaseConfig2 != null)
					{
						list2.Add(roleBaseConfig2.TypeOfBD);
					}
				}
			}
		}
		if (tbPassiveSkillGroup.Get(goodsInfo.actuaId) == null)
		{
			return goodsInfo;
		}
		PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(goodsInfo.actuaId);
		if (passiveSkillGroupWeight == null)
		{
			Log.Error($"[BDUtils] 配置异常，_tbPassiveSkillGroupWeight缺失，{goodsInfo.actuaId}");
			return goodsInfo;
		}
		bool flag = false;
		if (CheckPreCond(passiveSkillGroupWeight, groovyBdList) > 0)
		{
			flag = true;
			goodsInfo.weight = passiveSkillGroupWeight.PreRecommendCoef;
		}
		else
		{
			goodsInfo.weight = 1000;
		}
		if (passiveSkillGroupWeight.MaxRecommend > 0)
		{
			int num = 1000;
			foreach (int roleBDGroove in component.RoleBDGrooveList)
			{
				if (passiveSkillGroupWeight.CoRecommend.ContainsKey(roleBDGroove))
				{
					num = (int)((float)num * ((float)passiveSkillGroupWeight.CoRecommend[roleBDGroove] / 1000f));
				}
			}
			foreach (int bDGroove in component.BDGrooveList)
			{
				if (passiveSkillGroupWeight.CoRecommend.ContainsKey(bDGroove))
				{
					num = (int)((float)num * ((float)passiveSkillGroupWeight.CoRecommend[bDGroove] / 1000f));
				}
			}
			if (passiveSkillGroupWeight.RoleRecommend.ContainsKey(roleBaseConfig.TypeOfBD))
			{
				float num2 = (float)passiveSkillGroupWeight.RoleRecommend[roleBaseConfig.TypeOfBD] / 1000f;
				num = (int)((float)num * num2);
			}
			if (conuterPlayerIds != null && conuterPlayerIds.Count > 0)
			{
				foreach (KeyValuePair<int, int> item in passiveSkillGroupWeight.EnemyRecommend)
				{
					int num3 = 0;
					for (int i = 0; i < list.Count; i++)
					{
						PlayerBDDataComponent playerBDDataComponent = list[i];
						if (playerBDDataComponent.RoleBDGrooveList.Contains(item.Key))
						{
							num3 += conuterPlayerRate[i];
						}
						if (playerBDDataComponent.BDGrooveList.Contains(item.Key))
						{
							num3 += conuterPlayerRate[i];
						}
					}
					if (num3 > 0)
					{
						num = (int)((float)num * ((float)(item.Value * (1000 + num3)) / 1000000f));
					}
				}
				foreach (KeyValuePair<int, int> item2 in passiveSkillGroupWeight.EnemyRoleRecommend)
				{
					int num4 = 0;
					for (int j = 0; j < list2.Count; j++)
					{
						if (list2[j] == item2.Key)
						{
							num4 += conuterPlayerRate[j];
						}
					}
					if (num4 > 0)
					{
						num = (int)((float)num * ((float)(item2.Value * (1000 + num4)) / 1000000f));
					}
				}
			}
			num = ((num >= 0) ? math.clamp(num, 0, passiveSkillGroupWeight.MaxRecommend) : passiveSkillGroupWeight.MaxRecommend);
			if (num > 1000)
			{
				flag = true;
			}
			if (flag)
			{
				float num5 = (float)(goodsInfo.weight * num) / 1000f;
				goodsInfo.weight = (int)num5;
			}
			else
			{
				goodsInfo.weight = 0;
			}
		}
		return goodsInfo;
	}

	public static void ChooseGrade(ModePassiveSkillThrow modePassiveSkillThrow, int BDOrder, ref Dictionary<int, int> gradeWeightDic)
	{
		if (gradeWeightDic == null)
		{
			gradeWeightDic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		gradeWeightDic.Clear();
		if (BDOrder == 1)
		{
			for (int i = 0; i < modePassiveSkillThrow.Weight1.Count; i++)
			{
				if (modePassiveSkillThrow.Weight1[i] > 0)
				{
					gradeWeightDic.Add(modePassiveSkillThrow.BDGroupGrade1[i], modePassiveSkillThrow.Weight1[i]);
				}
			}
		}
		if (BDOrder != 2)
		{
			return;
		}
		for (int j = 0; j < modePassiveSkillThrow.Weight2.Count; j++)
		{
			if (modePassiveSkillThrow.Weight2[j] > 0)
			{
				gradeWeightDic.Add(modePassiveSkillThrow.BDGroupGrade2[j], modePassiveSkillThrow.Weight2[j]);
			}
		}
	}

	public static int CheckExcluCond(PassiveSkillGroupWeight config, List<int> groovyBdList)
	{
		int result = 0;
		if (config.ExclusiveGroup.Count > 0)
		{
			if (config.ExclusiveDeal == 0)
			{
				foreach (int item in config.ExclusiveGroup)
				{
					if (groovyBdList.Contains(item))
					{
						result = 1;
						break;
					}
				}
			}
			else
			{
				result = 1;
				foreach (int item2 in config.ExclusiveGroup)
				{
					if (!groovyBdList.Contains(item2))
					{
						result = -1;
						break;
					}
				}
			}
		}
		return result;
	}

	public static int CheckPreCond(PassiveSkillGroupWeight config, List<int> groovyBdList)
	{
		int result = 0;
		if (config.PrerequisiteGroup.Count > 0)
		{
			if (config.PreDeal == 0)
			{
				result = -1;
				foreach (int item in config.PrerequisiteGroup)
				{
					if (groovyBdList.Contains(item))
					{
						result = 1;
						break;
					}
				}
			}
			else
			{
				result = 1;
				foreach (int item2 in config.PrerequisiteGroup)
				{
					if (!groovyBdList.Contains(item2))
					{
						result = -1;
						break;
					}
				}
			}
		}
		return result;
	}

	private static void SelectBDs(World _world, List<BdWeightData> finalBDLibrary, int num, ref List<BdWeightData> bdIds)
	{
		BDConfigs bdConfigs = GameConfigManager.GetBdConfigs(_world);
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < num; i++)
		{
			int num2 = RandomByWeight(bdConfigs.GetRandom(), finalBDLibrary);
			if (num2 >= 0 && num2 < finalBDLibrary.Count)
			{
				bdIds.Add(finalBDLibrary[num2]);
				list.Add(num2);
				BdWeightData value = finalBDLibrary[num2];
				value.Weight = 0;
				finalBDLibrary[num2] = value;
			}
		}
		if (bdIds.Count < num && finalBDLibrary.Count >= num)
		{
			int num3 = num - bdIds.Count;
			for (int j = 0; j < finalBDLibrary.Count; j++)
			{
				if (num3 <= 0)
				{
					break;
				}
				if (!list.Contains(j))
				{
					bdIds.Add(finalBDLibrary[j]);
					num3--;
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private static int RandomByWeight(System.Random random, List<BdWeightData> weighList)
	{
		int num = 0;
		foreach (BdWeightData weigh in weighList)
		{
			num += weigh.Weight;
		}
		if (num <= 0)
		{
			return -1;
		}
		int num2 = random.Next(0, num) + 1;
		for (int i = 0; i < weighList.Count; i++)
		{
			num2 -= weighList[i].Weight;
			if (num2 <= 0)
			{
				return i;
			}
		}
		return -1;
	}

	private static ModePassiveSkillThrow GetModePassiveSkillThrow(World world, int bdModeID, int bdTriggerSeq)
	{
		TbModePassiveSkillThrow tbModePassiveSkillThrow = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbModePassiveSkillThrow;
		ModePassiveSkillThrow modePassiveSkillThrow = null;
		foreach (ModePassiveSkillThrow data in tbModePassiveSkillThrow.DataList)
		{
			if (data.BDModeID == bdModeID)
			{
				if (data.TriggerSeq == bdTriggerSeq)
				{
					modePassiveSkillThrow = data;
					break;
				}
				if (data.TriggerSeq < bdTriggerSeq && (modePassiveSkillThrow == null || modePassiveSkillThrow.TriggerSeq < data.TriggerSeq))
				{
					modePassiveSkillThrow = data;
				}
			}
		}
		return modePassiveSkillThrow;
	}

	private static PassiveSkillGrouping GetPassiveSkillGrouping(World world, int bdModeID)
	{
		ModePassiveSkillGroupGradePick modePassiveSkillGroupGradePick = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbModePassiveSkillGroupGradePick.Get(bdModeID);
		if (modePassiveSkillGroupGradePick == null)
		{
			return null;
		}
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGrouping.Get(modePassiveSkillGroupGradePick.BDGroup);
	}

	public static int GetPlayerRoleId(Entity playerEntity)
	{
		PlayerRoleConfigComponent component = playerEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		if (component == null || component.RoleDatas.Count == 0)
		{
			return 0;
		}
		RoleInfo roleInfo = component.RoleDatas.get_Item(0);
		if (roleInfo.RoleId != 0)
		{
			return (int)roleInfo.RoleId;
		}
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetByIndex(this List<int> list, int index, int defaultValue = 0)
	{
		if (list.Count <= index)
		{
			return defaultValue;
		}
		return list[index];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string GetByIndex(this List<string> list, int index)
	{
		if (list.Count <= index)
		{
			return string.Empty;
		}
		return list[index];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyEqual(float a, float b)
	{
		return math.abs(a - b) <= 0.001f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyLess(float a, float b)
	{
		return a + 0.001f < b;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyLessEqual(float a, float b)
	{
		return a < b + 0.001f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyGreater(float a, float b)
	{
		return a > b + 0.001f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool ApproximatelyGreaterEqual(float a, float b)
	{
		return a + 0.001f > b;
	}

	public static float3 NormalizeSafe(float3 v)
	{
		return math.normalizesafe(v, float3.forward);
	}

	public static bool CheckNan(float3 v)
	{
		if (!math.isnan(v.x) && !math.isnan(v.y))
		{
			return math.isnan(v.z);
		}
		return true;
	}

	public static void DistanceIgnoreSmallY(ref float3 distance, Entity targetEntity)
	{
		float? num = (targetEntity.GetEntityActor<IEntityActor>() as IColliderDetail)?.GetHeight();
		if (distance.y < num / 4f)
		{
			distance.y = 0f;
		}
	}

	public static void AddSpBDTrigger(World world, uint playerEntityId, int bdModeId, int sequence)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			return;
		}
		PlayerOldBDDataRepComponent component = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
		if (component == null)
		{
			return;
		}
		if (component.SpBD_Times > 0)
		{
			component.SpBD_Times++;
		}
		else
		{
			component.SpBD_Times++;
			component.SpBD_TriggerSequence = sequence;
			List<BdWeightData> list = DrawCards(world, entity, bdModeId, sequence, isRoleBD: true, 1);
			int spBD_NewGet = 0;
			if (list.Count > 0)
			{
				spBD_NewGet = list[0].BdId;
			}
			component.SpBD_NewGet = spBD_NewGet;
		}
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SpBDDispatchS2CReliableMsg>.Index) is SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg)
		{
			spBDDispatchS2CReliableMsg.RequestFrame = world.CommandFrame;
			spBDDispatchS2CReliableMsg.playerEntityId = entity.ID;
			spBDDispatchS2CReliableMsg.spBDTimes = component.SpBD_Times;
			ReliableEventUtil.ServerSendReliableEvent(world, spBDDispatchS2CReliableMsg);
		}
	}

	public static void DropSpBD(World world, Entity playerEntity, int bdId)
	{
		DropItemUtils.DropSpecialBD(world, playerEntity, bdId);
	}

	public static bool EquipSpBD(World world, Entity playerEntity, int bdId, out int uninstallBdId)
	{
		uninstallBdId = 0;
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			return false;
		}
		if (passiveSkillGroup.RoleBaseID == 0)
		{
			return false;
		}
		PlayerRoleConfigComponent component = playerEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		PlayerRoleComponent component2 = playerEntity.GetComponent<PlayerRoleComponent, Game>();
		for (int i = 0; i < component.RoleDatas.Count; i++)
		{
			if (component.RoleDatas.get_Item(i).RoleId == passiveSkillGroup.RoleBaseID)
			{
				PlayerBDDataComponent component3 = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
				uninstallBdId = component3.RoleBDGrooveList.get_Item(i);
				if (uninstallBdId > 0)
				{
					PassiveSkillUtils.RemovePassiveSkillGroup(world, component2.RoleEntityIds.get_Item(i), component2.RoleEntityIds.get_Item(i), uninstallBdId);
				}
				component3.RoleBDGrooveList.set_Item(i, bdId);
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = component2.RoleEntityIds.get_Item(i);
				passiveGroupFromParams.TargetEntityID = component2.RoleEntityIds.get_Item(i);
				passiveGroupFromParams.PassiveGroupID = bdId;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(world, pParams, null, isServerPawnSetup: false, EPassiveGroupSource.Store);
				return true;
			}
		}
		return false;
	}

	public static int GetEquipSpBDByRole(World world, Entity playerEntity, uint roleId)
	{
		if (roleId == 0)
		{
			return -1;
		}
		int result = 0;
		PlayerRoleConfigComponent component = playerEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		for (int i = 0; i < component.RoleDatas.Count; i++)
		{
			if (component.RoleDatas.get_Item(i).RoleId == roleId)
			{
				result = playerEntity.GetComponent<PlayerBDDataComponent, Game>().RoleBDGrooveList.get_Item(i);
			}
		}
		return result;
	}

	public static void EquipNormalBD(World world, Entity requestPlayerEntity, int index, int chooseBdId, out int uninstallBdId)
	{
		PlayerBDDataComponent component = requestPlayerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component.BDGrooveList.Count <= index)
		{
			int num = index - component.BDGrooveList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				component.BDGrooveList.Add(0);
			}
		}
		uninstallBdId = component.BDGrooveList.get_Item(index);
		component.BDGrooveList.set_Item(index, chooseBdId);
		foreach (uint roleEntityId in requestPlayerEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
		{
			PassiveSkillUtils.RemovePassiveSkillGroup(world, roleEntityId, roleEntityId, uninstallBdId);
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = roleEntityId;
			passiveGroupFromParams.TargetEntityID = roleEntityId;
			passiveGroupFromParams.PassiveGroupID = chooseBdId;
			PassiveGroupFromParams pParams = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(world, pParams, null, isServerPawnSetup: false, EPassiveGroupSource.Store);
		}
		SetGrooveBDTimeStamp(world, component, chooseBdId, isAdd: true);
	}

	public static bool UnequipRoleBD(World world, Entity requestPlayerEntity, int chooseBdId)
	{
		PlayerBDDataComponent component = requestPlayerEntity.GetComponent<PlayerBDDataComponent, Game>();
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(chooseBdId);
		if (passiveSkillGroup == null)
		{
			return false;
		}
		if (passiveSkillGroup.RoleBaseID == 0)
		{
			return false;
		}
		PlayerRoleConfigComponent component2 = requestPlayerEntity.GetComponent<PlayerRoleConfigComponent, Game>();
		PlayerRoleComponent component3 = requestPlayerEntity.GetComponent<PlayerRoleComponent, Game>();
		for (int i = 0; i < component2.RoleDatas.Count; i++)
		{
			if (component2.RoleDatas.get_Item(i).RoleId == passiveSkillGroup.RoleBaseID && component.RoleBDGrooveList.get_Item(i) == chooseBdId)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(world, component3.RoleEntityIds.get_Item(i), component3.RoleEntityIds.get_Item(i), chooseBdId);
				component.RoleBDGrooveList.set_Item(i, 0);
				return true;
			}
		}
		return false;
	}

	public static bool UnequipNormalBD(World world, Entity requestPlayerEntity, int index, int chooseBdId)
	{
		PlayerBDDataComponent component = requestPlayerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component.BDGrooveList.Count > index && component.BDGrooveList.get_Item(index) == chooseBdId)
		{
			component.BDGrooveList.set_Item(index, 0);
			foreach (uint roleEntityId in requestPlayerEntity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(world, roleEntityId, roleEntityId, chooseBdId);
			}
			SetGrooveBDTimeStamp(world, component, chooseBdId, isAdd: false);
			return true;
		}
		return false;
	}

	public static void SetGrooveBDTimeStamp(World world, PlayerBDDataComponent comp, int bdid, bool isAdd)
	{
		if (bdid == 0)
		{
			return;
		}
		if (isAdd)
		{
			if (comp.BDGrooveTimestampDic.ContainsKey(bdid))
			{
				if (comp.BDGrooveTimestampDic[bdid] == 0f)
				{
					comp.BDGrooveTimestampDic[bdid] = world.CommandFrameTime;
				}
			}
			else
			{
				comp.BDGrooveTimestampDic.Add(bdid, world.CommandFrameTime);
			}
		}
		else if (comp.BDGrooveTimestampDic.ContainsKey(bdid))
		{
			if (!comp.BDGrooveTimeDic.ContainsKey(bdid))
			{
				comp.BDGrooveTimeDic.Add(bdid, 0f);
			}
			float num = world.CommandFrameTime - comp.BDGrooveTimestampDic[bdid];
			comp.BDGrooveTimeDic[bdid] += num;
			comp.BDGrooveTimestampDic[bdid] = 0f;
		}
	}
}
