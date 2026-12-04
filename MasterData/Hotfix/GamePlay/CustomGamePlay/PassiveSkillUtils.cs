#define LOG_PUBLISH
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class PassiveSkillUtils
{
	private static List<PassiveSkillBase> _removeSkillList = new List<PassiveSkillBase>();

	public static PassiveDataAnalysis PassiveDataAnalysis { get; set; }

	public static void AddPassiveSkillGroup(World world, PassiveGroupFromParams pParams, List<int>? addStackList = null, bool isServerPawnSetup = false, EPassiveGroupSource passiveGroupSource = EPassiveGroupSource.Default)
	{
		Entity entity = world.GetEntity(pParams.CasterEntityId);
		Entity entity2 = world.GetEntity(pParams.TargetEntityID);
		if (pParams.PassiveGroupID == 0 || !world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.DataMap.TryGetValue(pParams.PassiveGroupID, out var value))
		{
			return;
		}
		List<int> groupSkill = value.GroupSkill;
		int num = addStackList?.Count ?? 0;
		for (int i = 0; i < groupSkill.Count; i++)
		{
			int addStack = 1;
			if (i < num)
			{
				addStack = addStackList[i];
			}
			int rankFactorThousand = ((value.RankFactor == 0) ? 1000 : value.RankFactor);
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = entity2;
			fromParams.casterEntity = entity;
			fromParams.skillId = groupSkill[i];
			fromParams.addStack = addStack;
			fromParams.BDSource = (pParams.BDSource.IsEmpty() ? BDSource.GetPassiveSource((uint)pParams.PassiveGroupID, passiveGroupSource) : pParams.BDSource);
			fromParams.RankFactorThousand = rankFactorThousand;
			fromParams.isServerPawnSetup = isServerPawnSetup;
			AddPassiveSkill(world, fromParams);
		}
		if (world.IsRunningDedicatedServer())
		{
			GameBDEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameBDEvent>();
			oneObject.BDConfigId = (uint)pParams.PassiveGroupID;
			oneObject.CarrierEntityId = pParams.TargetEntityID;
			GameStatisEventUtil.AddEvent(world, oneObject);
		}
	}

	public static void RemovePassiveSkillGroup(World world, uint carrierID, uint casterID, int skillGroupId)
	{
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.DataMap.TryGetValue(skillGroupId, out var value))
		{
			List<int> groupSkill = value.GroupSkill;
			for (int i = 0; i < groupSkill.Count; i++)
			{
				RemovePassiveSKill(world, carrierID, casterID, groupSkill[i], 0, BDSource.GetPassiveSource((uint)skillGroupId));
			}
		}
	}

	public static void RemovePassiveSkillByTag(World world, uint carrierID, uint casterID, GamePlayTagContainerCfg matchTag, EGamePlayTagMatchType matchType)
	{
		Entity entity = world.GetEntity(carrierID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int num = component.PassiveSkillComp.AllSkillList.Count - 1; num >= 0; num--)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[num];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, matchTag, matchType))
			{
				list.Add(passiveSkillBase.SkillID);
			}
		}
		foreach (int item in list)
		{
			RemovePassiveSKill(world, carrierID, casterID, item);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public static void RemoveAllPassiveSkillData(World world, uint targetEntityId)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null)
		{
			PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
			component?.PassiveSkillComp.Reset();
			entity.GetComponent<BuffComponent, Game>()?.AppendBuffData.Reset();
			PassiveCommandIDComponent component2 = entity.GetComponent<PassiveCommandIDComponent, Game>();
			if (component != null)
			{
				component2.commandHandles.Clear();
			}
		}
	}

	public static void RefreshPassiveSkillCdByTag(World world, uint carrierID, uint casterID, GamePlayTagContainerCfg matchTag, EGamePlayTagMatchType matchType)
	{
		Entity entity = world.GetEntity(carrierID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, matchTag, matchType))
			{
				passiveSkillBase.RefreshLifeTime();
			}
		}
	}

	public static void AddPassiveSkill(World world, PassiveSkillFromParams fromParams)
	{
		if (fromParams.RankFactorThousand == 0)
		{
			Log.Error($"[AddPassiveSkill][exception] RankFactorThousand is 0, id:{fromParams.skillId}");
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AddPassiveSkill_Server(world, fromParams);
		}
		else
		{
			world.IsRunningClient();
		}
	}

	public static void AddPassiveSkill_ClientRequest(World world, Entity targetEntity, Entity casterEntity, int skillGroupId, BDSource bdSource, List<int>? addStack = null)
	{
		if (!world.IsRunningClient() || !(ReliableMsgManager.Alloc(ReliableEventIndex<SendPassiveAddInfoReliable>.Index) is SendPassiveAddInfoReliable sendPassiveAddInfoReliable))
		{
			return;
		}
		if (casterEntity != null)
		{
			sendPassiveAddInfoReliable.CasterId = casterEntity.ID;
		}
		sendPassiveAddInfoReliable.TargetId = targetEntity.ID;
		sendPassiveAddInfoReliable.SkillId = skillGroupId;
		sendPassiveAddInfoReliable.BDSource = bdSource;
		if (addStack != null)
		{
			sendPassiveAddInfoReliable.AddStack.Clear();
			for (int i = 0; i < addStack.Count; i++)
			{
				sendPassiveAddInfoReliable.AddStack.Add(addStack[i]);
			}
		}
		ReliableEventUtil.ClientSendReliableEvent(world, sendPassiveAddInfoReliable);
	}

	public static void AddPassiveSkill_ClientNotify(World world, FAddSkillNetInfo skillNetInfo)
	{
		int skillID = skillNetInfo.SkillID;
		int changeStack = skillNetInfo.ChangeStack;
		BDSource bDSource = (skillNetInfo.BDSource.IsEmpty() ? BDSource.GetPassiveSource((uint)skillID) : skillNetInfo.BDSource);
		int rankFactorThousand = skillNetInfo.RankFactorThousand;
		Entity entity = world.GetEntity(skillNetInfo.CarrierEntityID);
		Entity entity2 = world.GetEntity(skillNetInfo.CasterEntityId);
		if (entity != null && entity.HasComponent<PassiveSkillComponent, Game>())
		{
			if (entity.GetComponent<PassiveSkillComponent, Game>().PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value) && !value.GetIsActive())
			{
				FRemoveSkillNetInfo skillNetInfo2 = new FRemoveSkillNetInfo
				{
					SkillID = skillNetInfo.SkillID,
					CarrierEntityID = skillNetInfo.CarrierEntityID,
					CasterEntityId = skillNetInfo.CasterEntityId,
					ChangeStack = 0
				};
				RemovePassiveSkill_ClientNotify(world, skillNetInfo2);
			}
			PassiveSkillFromParams fromParams = new PassiveSkillFromParams
			{
				targetEntity = entity,
				casterEntity = entity2,
				skillId = skillID,
				addStack = changeStack,
				BDSource = bDSource,
				isServerPawnSetup = false,
				RankFactorThousand = rankFactorThousand
			};
			RealAddPassiveSkill(world, fromParams);
		}
	}

	public static void AddPassiveSkill_ClientEntitySetup(World world, PawnPassiveSetupParam passiveParam)
	{
		Entity entity = world.GetEntity(passiveParam.CasterEntityId);
		Entity entity2 = world.GetEntity(passiveParam.CarrierEntityID);
		if (entity2 != null)
		{
			PassiveSkillFromParams fromParams = new PassiveSkillFromParams
			{
				targetEntity = entity2,
				casterEntity = entity,
				skillId = passiveParam.SkillID,
				addStack = passiveParam.ChangeStack,
				BDSource = passiveParam.BDSource,
				isServerPawnSetup = false,
				RankFactorThousand = passiveParam.RankFactorThousand
			};
			RealAddPassiveSkill(world, fromParams);
		}
	}

	public static void RemovePassiveSKill(World world, uint carrierID, uint casterID, int skillID, int removeStack = 0, BDSource BDSource = default(BDSource))
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			RemovePassiveSKill_Server(world, carrierID, casterID, skillID, removeStack, BDSource);
		}
		else
		{
			world.IsRunningClient();
		}
	}

	public static void AddPassiveSkillNetInfoToBattleKeyInfos<TMsg, TInfo>(World world, Entity? targetEntity, ref TInfo fSkillNetInfo) where TMsg : BattleKeyInfoBase, ISkillNetInfoMsg<TInfo> where TInfo : struct
	{
		if (targetEntity != null)
		{
			TMsg oneObject = CommonObjectPool.Instance().GetOneObject<TMsg>();
			oneObject.SetInfo(ref fSkillNetInfo);
			BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
		}
	}

	public static void AddPassiveSkillNetInfoToBattleKeyInfos(World world, Entity? targetEntity, ref FAddSkillNetInfo fAddSkillNetInfo)
	{
		AddPassiveSkillNetInfoToBattleKeyInfos<BattlePassiveSkillAddNetNotifyKeyMsg, FAddSkillNetInfo>(world, targetEntity, ref fAddSkillNetInfo);
	}

	public static void AddPassiveSkillNetInfoToBattleKeyInfos(World world, Entity? targetEntity, ref FTriggerSkillNetInfo fTriggerSkillNetInfo)
	{
		AddPassiveSkillNetInfoToBattleKeyInfos<BattlePassiveSkillTriggerNetNotifyKeyMsg, FTriggerSkillNetInfo>(world, targetEntity, ref fTriggerSkillNetInfo);
	}

	public static void AddPassiveSkillNetInfoToBattleKeyInfos(World world, Entity? targetEntity, ref FRemoveSkillNetInfo fRemoveSkillNetInfo)
	{
		AddPassiveSkillNetInfoToBattleKeyInfos<BattlePassiveSkillRemoveNetNotifyKeyMsg, FRemoveSkillNetInfo>(world, targetEntity, ref fRemoveSkillNetInfo);
	}

	public static void RebuildPassiveSkillByForceRepInfo(World world, VersionList<FPassiveSkillForceRepInfo> infoList)
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, PassiveSkillComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			PassiveSkillComponent component = entities[i].GetComponent<PassiveSkillComponent, Game>();
			for (int j = 0; j < component.PassiveSkillComp.AllSkillList.Count; j++)
			{
				component.PassiveSkillComp.AllSkillList[j].IsValidAfterRebuild = false;
			}
		}
		foreach (FPassiveSkillForceRepInfo info in infoList)
		{
			RebuildSinglePassiveSkillByForceRepInfo(world, info);
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int k = 0; k < entities.Length; k++)
		{
			list.Clear();
			PassiveSkillComponent component2 = entities[k].GetComponent<PassiveSkillComponent, Game>();
			foreach (PassiveSkillBase allSkill in component2.PassiveSkillComp.AllSkillList)
			{
				if (!allSkill.IsValidAfterRebuild)
				{
					list.Add(allSkill.SkillID);
				}
			}
			foreach (int item in list)
			{
				if (component2.PassiveSkillComp.AllSkillDic.TryGetValue(item, out PassiveSkillBase value))
				{
					if (value.bIsActive())
					{
						value.OnRemove(world.CommandFrame);
						component2.PassiveSkillComp.OnSkillRemove?.Invoke(value);
					}
					component2.PassiveSkillComp.AllSkillList.Remove(value);
					component2.PassiveSkillComp.AllSkillDic.Remove(item);
					CommonObjectPool.Instance().RecycleToPool(ref value);
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public static void RemovePassiveSkillWhenRoundSwitch(World world, uint carrierID)
	{
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			return;
		}
		Entity entity = world.GetEntity(carrierID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int num = component.PassiveSkillComp.AllSkillList.Count - 1; num >= 0; num--)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[num];
			if (passiveSkillBase.GetCfg().RemoveWhenRoundSwitch > 0)
			{
				list.Add(passiveSkillBase.SkillID);
			}
		}
		foreach (int item in list)
		{
			RemovePassiveSKill(world, carrierID, carrierID, item);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private static void RebuildSinglePassiveSkillByForceRepInfo(World world, FPassiveSkillForceRepInfo info)
	{
		Entity entity = world.GetEntity(info.mEntityBelongTo);
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (entity == null || !tables.TbPassiveSkill.DataMap.ContainsKey(info.passiveSkillConfigID))
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component != null)
		{
			if (component.PassiveSkillComp.AllSkillDic.TryGetValue(info.passiveSkillConfigID, out PassiveSkillBase value))
			{
				value.OverrideInfoBySkillForceRepInfo(info);
				value.IsValidAfterRebuild = true;
				return;
			}
			PassiveSkillBase oneObject = CommonObjectPool.Instance().GetOneObject<PassiveSkillBase>();
			oneObject.LoadCfg(world, info.passiveSkillConfigID, info.RankFactorThousand);
			oneObject.Init(info.mEntityFrom, info.mEntityBelongTo, world.CommandFrame, info.BDSource, isServerPawnSetup: false);
			oneObject.OverrideInfoBySkillForceRepInfo(info);
			component.PassiveSkillComp.AllSkillDic[oneObject.GetCfg().Id] = oneObject;
			component.PassiveSkillComp.AllSkillList.Add(oneObject);
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9013u, entity.ID, new PassiveSkillAddMsgArgs
			{
				PassiveSkillBase = oneObject,
				IsNew = true
			});
			oneObject.IsValidAfterRebuild = true;
		}
	}

	private static void AddPassiveSkill_Server(World world, PassiveSkillFromParams fromParams)
	{
		if (fromParams.targetEntity != null)
		{
			RealAddPassiveSkill(world, fromParams);
		}
	}

	private static void SendAddPassiveSkillEvent_Server(World world, PassiveSkillFromParams fromParams)
	{
		if (world.IsRunningDedicatedServer())
		{
			Entity targetEntity = fromParams.targetEntity;
			Entity casterEntity = fromParams.casterEntity;
			int skillId = fromParams.skillId;
			int addStack = fromParams.addStack;
			BDSource bDSource = fromParams.BDSource;
			bool isServerPawnSetup = fromParams.isServerPawnSetup;
			int rankFactorThousand = fromParams.RankFactorThousand;
			if (!isServerPawnSetup)
			{
				FAddSkillNetInfo fAddSkillNetInfo = new FAddSkillNetInfo
				{
					CasterEntityId = (casterEntity?.ID ?? 0),
					CarrierEntityID = (targetEntity?.ID ?? 0),
					SkillID = skillId,
					ChangeStack = addStack,
					BDSource = bDSource,
					RankFactorThousand = rankFactorThousand
				};
				AddPassiveSkillNetInfoToBattleKeyInfos(world, targetEntity, ref fAddSkillNetInfo);
			}
			else
			{
				PawnPassiveSetupParam item = new PawnPassiveSetupParam
				{
					CasterEntityId = (casterEntity?.ID ?? 0),
					CarrierEntityID = (targetEntity?.ID ?? 0),
					SkillID = skillId,
					ChangeStack = addStack,
					BDSource = bDSource,
					RankFactorThousand = rankFactorThousand
				};
				targetEntity.GetComponent<PawnSetupParamComponent>()?.SetupPassiveList.Add(item);
			}
		}
	}

	private static void RealAddPassiveSkill(World world, PassiveSkillFromParams fromParams)
	{
		Entity targetEntity = fromParams.targetEntity;
		int skillId = fromParams.skillId;
		if (targetEntity != null && targetEntity.HasComponent<PassiveSkillComponent, Game>())
		{
			PassiveSkillComponent component = targetEntity.GetComponent<PassiveSkillComponent, Game>();
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			if (component.PassiveSkillComp.AllSkillDic.TryGetValue(skillId, out PassiveSkillBase value))
			{
				HandleExistingPassiveSkill(world, fromParams, value, component, service);
			}
			else
			{
				HandleNewPassiveSkill(world, fromParams, component, service);
			}
		}
	}

	private static void HandleExistingPassiveSkill(World world, PassiveSkillFromParams fromParams, PassiveSkillBase passive, PassiveSkillComponent passiveSkillComponent, IMessageSystem msgService)
	{
		Entity targetEntity = fromParams.targetEntity;
		Entity casterEntity = fromParams.casterEntity;
		int num = fromParams.addStack;
		BDSource bDSource = fromParams.BDSource;
		int rankFactorThousand = fromParams.RankFactorThousand;
		_ = passive.SkillID;
		_removeSkillList.Clear();
		if (!CheckBlockTags(world, passive, passiveSkillComponent) || !CheckOppositionSkills(world, passive, passive.GetCfg(), passiveSkillComponent))
		{
			return;
		}
		if (_removeSkillList.Count > 0)
		{
			foreach (PassiveSkillBase removeSkill in _removeSkillList)
			{
				RemovePassiveSKill(world, removeSkill.GetCarrierId(), removeSkill.GetCasterId(), removeSkill.SkillID);
			}
		}
		if ((world.IsRunningDedicatedServer() || world.IsStandalone) && fromParams.casterEntity != null)
		{
			_ = passive.GetSkillCfg().PassiveGamePlayTagContainer.Alltags;
			num = (int)GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.CasterPassiveSkillStackCoe, num, casterEntity.ID, passive.GetSkillCfg().PassiveGamePlayTagContainer);
			num = (fromParams.addStack = passive.GetLegalAddStackNum(num));
		}
		SendAddPassiveSkillEvent_Server(world, fromParams);
		uint unitIDFrom = casterEntity?.ID ?? 0;
		passive.OverrideRankFactor(rankFactorThousand);
		passive.AddStack(num, unitIDFrom);
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		if (targetEntity != null && passive.IsAllocated)
		{
			uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, targetEntity.ID);
			(singletonComponent?.TryGetPlayerStatisDetail(playerEntityIdByRoleId))?.OpenDamageRaiseData(world, bDSource);
			msgService.DoBroadCast(9013u, targetEntity.ID, new PassiveSkillAddMsgArgs
			{
				PassiveSkillBase = passive,
				IsNew = false
			});
		}
	}

	private static void HandleNewPassiveSkill(World world, PassiveSkillFromParams fromParams, PassiveSkillComponent passiveSkillComponent, IMessageSystem msgService)
	{
		int skillId = fromParams.skillId;
		int rankFactorThousand = fromParams.RankFactorThousand;
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkill.DataMap.ContainsKey(skillId))
		{
			return;
		}
		PassiveSkillBase obj = CommonObjectPool.Instance().GetOneObject<PassiveSkillBase>();
		obj.LoadCfg(world, skillId, rankFactorThousand);
		PassiveSkill cfg = obj.GetCfg();
		_removeSkillList.Clear();
		if (!CheckBlockTags(world, obj, passiveSkillComponent))
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			return;
		}
		if (!CheckOppositionSkills(world, obj, cfg, passiveSkillComponent))
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			return;
		}
		if (_removeSkillList.Count > 0)
		{
			foreach (PassiveSkillBase removeSkill in _removeSkillList)
			{
				RemovePassiveSKill(world, removeSkill.GetCarrierId(), removeSkill.GetCasterId(), removeSkill.SkillID);
			}
		}
		AddNewPassiveSkill(world, fromParams, obj, passiveSkillComponent, msgService);
	}

	private static bool CheckBlockTags(World world, PassiveSkillBase skillBase, PassiveSkillComponent passiveSkillComponent)
	{
		SkillCfg skillCfg = skillBase.GetSkillCfg();
		List<PassiveSkillBase> allSkillList = passiveSkillComponent.PassiveSkillComp.AllSkillList;
		for (int i = 0; i < allSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = allSkillList[i];
			if (passiveSkillBase.GetSkillCfg().BlockTagContainer != null && skillCfg.PassiveGamePlayTagContainer.HasTagByMatchType(world, passiveSkillBase.GetSkillCfg().BlockTagContainer, passiveSkillBase.GetSkillCfg().BlockTagMatchType))
			{
				return false;
			}
		}
		return true;
	}

	private static bool CheckOppositionSkills(World world, PassiveSkillBase skillBase, PassiveSkill skillConfig, PassiveSkillComponent passiveSkillComponent)
	{
		foreach (int oppositionID in skillConfig.OppositionIDList)
		{
			if (passiveSkillComponent.PassiveSkillComp.AllSkillDic.TryGetValue(oppositionID, out PassiveSkillBase value) && !HandleOpposition(skillConfig.OppositionDeal, value))
			{
				return false;
			}
		}
		SkillCfg skillCfg = skillBase.GetSkillCfg();
		if (skillCfg.OppositionTagContainer != null && skillCfg.OppositionTagContainer.Count > 0)
		{
			EGamePlayTagMatchType oppositionTagMatchType = (EGamePlayTagMatchType)skillCfg.OppositionTagMatchType;
			foreach (PassiveSkillBase allSkill in passiveSkillComponent.PassiveSkillComp.AllSkillList)
			{
				if (allSkill.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, skillCfg.OppositionTagContainer, oppositionTagMatchType) && !HandleOpposition(skillConfig.OppositionDeal, allSkill))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool HandleOpposition(int oppositionDeal, PassiveSkillBase skill)
	{
		switch (oppositionDeal)
		{
		case 0:
			return false;
		case 1:
			_removeSkillList.Add(skill);
			return true;
		default:
			return true;
		}
	}

	private static void AddNewPassiveSkill(World world, PassiveSkillFromParams fromParams, PassiveSkillBase skillBase, PassiveSkillComponent passiveSkillComponent, IMessageSystem msgService)
	{
		Entity targetEntity = fromParams.targetEntity;
		Entity casterEntity = fromParams.casterEntity;
		int num = fromParams.addStack;
		BDSource bDSource = fromParams.BDSource;
		if (targetEntity != null)
		{
			uint num2 = casterEntity?.ID ?? 0;
			if ((world.IsRunningDedicatedServer() || world.IsStandalone) && casterEntity != null)
			{
				num = (int)GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.CasterPassiveSkillStackCoe, num, casterEntity.ID, skillBase.GetSkillCfg().PassiveGamePlayTagContainer);
				num = (fromParams.addStack = skillBase.GetLegalAddStackNum(num));
			}
			SendAddPassiveSkillEvent_Server(world, fromParams);
			GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
			uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, targetEntity.ID);
			(singletonComponent?.TryGetPlayerStatisDetail(playerEntityIdByRoleId)).OpenDamageRaiseData(world, bDSource);
			skillBase.InitStack(num);
			skillBase.Init(num2, targetEntity.ID, world.CommandFrame, bDSource, fromParams.isServerPawnSetup);
			skillBase.m_isFinishAdd = true;
			passiveSkillComponent.PassiveSkillComp.AllSkillDic[skillBase.GetCfg().Id] = skillBase;
			passiveSkillComponent.PassiveSkillComp.AllSkillList.Add(skillBase);
			passiveSkillComponent.PassiveSkillComp.OnSkillAdd?.Invoke(skillBase);
			if (skillBase.IsAllocated)
			{
				passiveSkillComponent.PassiveSkillComp.OnSkillAdd?.Invoke(skillBase);
				msgService.DoBroadCast(9013u, targetEntity.ID, new PassiveSkillAddMsgArgs
				{
					PassiveSkillBase = skillBase,
					IsNew = true
				});
			}
			if (skillBase.IsAllocated && skillBase.m_IsNeedRemoveAfterAdd)
			{
				RemovePassiveSKill(world, targetEntity.ID, num2, skillBase.SkillID);
			}
		}
	}

	private static void RemovePassiveSKill_Server(World world, uint carrierID, uint casterID, int skillID, int removeStack = 0, BDSource BDSource = default(BDSource))
	{
		Entity entity = world.GetEntity(carrierID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component != null && component.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value))
		{
			if (value.GetStack() <= removeStack)
			{
				removeStack = 0;
			}
			if (removeStack == 0)
			{
				RemovePassiveSKillImpl_Server(world, entity, casterID, component, skillID, BDSource);
			}
			else
			{
				StackRemovePassiveSKill_Server(world, entity, casterID, component, skillID, removeStack, BDSource);
			}
			if (world.IsRunningDedicatedServer() && !world.IsStandalone)
			{
				FRemoveSkillNetInfo fRemoveSkillNetInfo = new FRemoveSkillNetInfo
				{
					CasterEntityId = casterID,
					CarrierEntityID = carrierID,
					SkillID = skillID,
					ChangeStack = removeStack
				};
				AddPassiveSkillNetInfoToBattleKeyInfos(world, entity, ref fRemoveSkillNetInfo);
			}
		}
	}

	private static void RemovePassiveSKillImpl_Server(World world, Entity carrierEntity, uint casterID, PassiveSkillComponent passiveSkillComp, int skillID, BDSource BDSource = default(BDSource))
	{
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, carrierEntity.ID);
		(singletonComponent?.TryGetPlayerStatisDetail(playerEntityIdByRoleId)).CloseDamageRaiseData(world, BDSource);
		if (passiveSkillComp.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value))
		{
			value.OnRemove(world.CommandFrame);
			passiveSkillComp.PassiveSkillComp.AllSkillList.Remove(value);
			passiveSkillComp.PassiveSkillComp.AllSkillDic.Remove(value.GetCfg().Id);
			passiveSkillComp.PassiveSkillComp.OnSkillRemove?.Invoke(value);
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	private static void StackRemovePassiveSKill_Server(World world, Entity carrierEntity, uint casterID, PassiveSkillComponent passiveSkillComp, int skillID, int removeStack = 0, BDSource BDSource = default(BDSource))
	{
		if (passiveSkillComp.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value))
		{
			value.RemoveStack(removeStack);
		}
	}

	public static void RemovePassiveSkill_ClientNotify(World world, FRemoveSkillNetInfo skillNetInfo)
	{
		uint carrierEntityID = skillNetInfo.CarrierEntityID;
		int skillID = skillNetInfo.SkillID;
		int changeStack = skillNetInfo.ChangeStack;
		if (world.IsRunningDedicatedServer())
		{
			return;
		}
		Entity entity = world.GetEntity(carrierEntityID);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null || !component.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase obj))
		{
			return;
		}
		if (changeStack != 0 && obj.GetStack() - changeStack >= 1)
		{
			obj.RemoveStack(changeStack);
			return;
		}
		changeStack = 0;
		if (obj.bIsActive())
		{
			obj.OnRemove(world.CommandFrame);
			component.PassiveSkillComp.OnSkillRemove?.Invoke(obj);
		}
		component.PassiveSkillComp.AllSkillList.Remove(obj);
		component.PassiveSkillComp.AllSkillDic.Remove(skillID);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}

	public static void TriggerPassiveSkill_ClientNotify(World world, FTriggerSkillNetInfo skillNetInfo)
	{
		uint carrierEntityID = skillNetInfo.CarrierEntityID;
		int skillID = skillNetInfo.SkillID;
		uint casterEntityId = skillNetInfo.CasterEntityId;
		Entity entity = world.GetEntity(carrierEntityID);
		if (entity != null)
		{
			PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
			if (component != null && component.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value))
			{
				value.ClientTriggerByNotify(world, carrierEntityID, casterEntityId);
			}
		}
	}

	public static void TriggerPassiveSkill_ClientEntitySetup(World world, PawnPassiveTriggerSetupParam pawnPassiveTriggerSetupParam)
	{
		uint carrierEntityID = pawnPassiveTriggerSetupParam.CarrierEntityID;
		int skillID = pawnPassiveTriggerSetupParam.SkillID;
		uint casterEntityId = pawnPassiveTriggerSetupParam.CasterEntityId;
		Entity entity = world.GetEntity(carrierEntityID);
		if (entity != null)
		{
			PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
			if (component != null && component.PassiveSkillComp.AllSkillDic.TryGetValue(skillID, out PassiveSkillBase value))
			{
				value.ClientTriggerByNotify(world, carrierEntityID, casterEntityId);
			}
		}
	}

	public static void DoCommand(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args = null)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			DoCommand_Server(world, sender, receiver, commandID, args);
		}
		else if (world.IsRunningClient())
		{
			DoCommand_Client(world, sender, receiver, commandID, args);
		}
	}

	private static void DoCommand_Server(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args)
	{
		Entity entity = world.GetEntity(receiver);
		if (entity != null)
		{
			entity.GetComponent<PassiveCommandIDComponent>()?.DoCommand(commandID, sender, args);
			RecycleCommanArgs(args);
		}
	}

	private static void DoCommand_Client(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args = null)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<PassiveSkillRPCReliable>.Index) is PassiveSkillRPCReliable passiveSkillRPCReliable)
		{
			passiveSkillRPCReliable.RequestFrame = 0u;
			passiveSkillRPCReliable.sender = sender;
			passiveSkillRPCReliable.receiver = receiver;
			passiveSkillRPCReliable.commandID = commandID;
			ReliableEventUtil.ClientSendReliableEvent(world, passiveSkillRPCReliable);
		}
		RecycleCommanArgs(args);
	}

	private static void RecycleCommanArgs(PassiveCommandArgs? args)
	{
		if (args?.AntiCheatCommandArgs != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref args.AntiCheatCommandArgs);
		}
		CommonObjectPool.Instance().RecycleToPool(ref args);
	}

	public static void DoCommand<T>(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args = null) where T : PassiveSkillRPCReliable
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			DoCommand_Server<T>(world, sender, receiver, commandID, args);
		}
		else if (world.IsRunningClient())
		{
			DoCommand_Client<T>(world, sender, receiver, commandID, args);
		}
	}

	private static void DoCommand_Server<T>(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args) where T : PassiveSkillRPCReliable
	{
		Entity entity = world.GetEntity(receiver);
		if (entity != null)
		{
			entity.GetComponent<PassiveCommandIDComponent>()?.DoCommand(commandID, sender, args);
			RecycleCommanArgs(args);
		}
	}

	private static void DoCommand_Client<T>(World world, uint sender, uint receiver, CommandID commandID, PassiveCommandArgs? args = null) where T : PassiveSkillRPCReliable
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<T>.Index) is T val)
		{
			val.RequestFrame = 0u;
			val.sender = sender;
			val.receiver = receiver;
			val.commandID = commandID;
			if (val is PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore && commandID == CommandID.EWeaponFireBefore && args is WeaponFireBeforeCommandArgs weaponFireBeforeCommandArgs)
			{
				passiveSkillRPCReliable_WeaponFireBefore.Param_1 = (weaponFireBeforeCommandArgs.IsHitTarget ? 1 : 0);
				passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex = weaponFireBeforeCommandArgs.fireTokenIndex;
				passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID = weaponFireBeforeCommandArgs.WeaponEntityID;
			}
			ReliableEventUtil.ClientSendReliableEvent(world, val);
		}
		RecycleCommanArgs(args);
	}

	public static bool IsPassiveSkillExist(World world, uint carrierEntityId, int skillID)
	{
		Entity entity = world.GetEntity(carrierEntityId);
		if (entity == null)
		{
			return false;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.PassiveSkillComp.AllSkillDic.ContainsKey(skillID))
		{
			return true;
		}
		return false;
	}

	public static bool IsPassiveSkillExist(World world, uint carrierEntityId, List<int> skillListID)
	{
		Entity entity = world.GetEntity(carrierEntityId);
		if (entity == null)
		{
			return false;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return false;
		}
		foreach (int key in component.PassiveSkillComp.AllSkillDic.Keys)
		{
			if (skillListID.Contains(key))
			{
				return true;
			}
		}
		return false;
	}

	public static PassiveSkillBase? GetPassiveSkill(World world, uint carrierEntityId, int skillID)
	{
		if (IsPassiveSkillExist(world, carrierEntityId, skillID))
		{
			return world.GetEntity(carrierEntityId).GetComponent<PassiveSkillComponent, Game>().PassiveSkillComp.AllSkillDic[skillID];
		}
		return null;
	}

	public static List<int> GetRandomPassiveSkill(World world, int randomGroupId)
	{
		List<int> skillIdList = new List<int>();
		SkillGroupingLevel skillGroupingLevel = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillGroupingLevel.Get(randomGroupId);
		if (skillGroupingLevel == null)
		{
			return skillIdList;
		}
		_GetRandomSkillList(skillGroupingLevel.BDLNumT1, skillGroupingLevel.BDLMapT1, ref skillIdList);
		_GetRandomSkillList(skillGroupingLevel.BDLNumT2, skillGroupingLevel.BDLMapT2, ref skillIdList);
		if (skillIdList.Count > skillGroupingLevel.BDLMaxLimit)
		{
			skillIdList.RemoveRange(skillGroupingLevel.BDLMaxLimit, skillIdList.Count - skillGroupingLevel.BDLMaxLimit);
		}
		return skillIdList;
	}

	private static void _GetRandomSkillList(Dictionary<int, int> numDict, Dictionary<int, int> skillDict, ref List<int> skillIdList)
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in numDict)
		{
			num2 += item.Value;
		}
		int num3 = RandomUtil.worldRandomInt(0, num2);
		foreach (KeyValuePair<int, int> item2 in numDict)
		{
			num3 -= item2.Value;
			if (num3 <= 0)
			{
				num = item2.Key;
			}
		}
		if (num <= 0)
		{
			return;
		}
		int num4 = 0;
		foreach (KeyValuePair<int, int> item3 in skillDict)
		{
			if (!skillIdList.Contains(item3.Key))
			{
				num4 += item3.Value;
			}
		}
		for (int i = 0; i < num; i++)
		{
			bool flag = false;
			int num5 = RandomUtil.worldRandomInt(0, num4);
			foreach (KeyValuePair<int, int> item4 in skillDict)
			{
				if (!skillIdList.Contains(item4.Key))
				{
					num5 -= item4.Value;
					if (num5 <= 0)
					{
						skillIdList.Add(item4.Key);
						num4 -= item4.Value;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				break;
			}
		}
	}

	public static void ExcuteSkillAction(World world, uint entityId, uint senderId, uint casterId, SkillActionConfig skillActionConfig, FSkillActionExecuteParam executeParam)
	{
		if (skillActionConfig != null && world.GetSingletonComponent<PassiveSkillInfoComponent>().SkillActionTypeToClass.TryGetValue((ESkillActionType)skillActionConfig.ActionType, out SkillActionBase value))
		{
			value.Execute(entityId, senderId, casterId, skillActionConfig, executeParam);
		}
	}

	public static SkillActionContextBase AllocSkillActionContextBase(World world, SkillActionConfig skillActionConfig)
	{
		if (skillActionConfig == null)
		{
			return null;
		}
		if (world.GetSingletonComponent<PassiveSkillInfoComponent>().SkillActionTypeToClass.TryGetValue((ESkillActionType)skillActionConfig.ActionType, out SkillActionBase value))
		{
			return value.AllocSkillActionContextBase();
		}
		return null;
	}

	[Conditional("DEBUG_PRINT_PASSIVE")]
	private static void PassivePrintLog(World world, uint carrierID, string log)
	{
		_ = ((EntityIdentity)carrierID).EntityType;
		_ = 12;
	}
}
