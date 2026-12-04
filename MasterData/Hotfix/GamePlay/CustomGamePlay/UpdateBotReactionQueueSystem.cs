using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public class UpdateBotReactionQueueSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, IPostExecuteSystem
{
	public struct AIHateScorePara
	{
		public float distanceA = 0f;

		public float distanceB = 0f;

		public float hpA = 0f;

		public float hpB = 0f;

		public float attackedBonus = 1f;

		public float currentTargetBonus = 1f;

		public float switchProbability = 1f;

		public AIHateScorePara()
		{
		}
	}

	private IMatcher queryableMatch;

	private int environmentCheckFlagTeam1;

	private int environmentCheckFlagTeam2;

	private HashSet<uint> advantageRequests = new HashSet<uint>();

	private IMatcher _roleMatch;

	private IMatcher _advantageMatcher;

	public UpdateBotReactionQueueSystem()
		: base((IMatcher)Matcher<Game>.AllOf<BotPerceptionComponent>())
	{
	}

	public void Initialize()
	{
		queryableMatch = Matcher.AnyOfTags(1001, 1015, 1028, 1026, 1027).NoneOfTags(47, 17, 1025);
		IPhysicsService service = GetWorld().GetService<IPhysicsService>(EServiceType.PhysicsService);
		int result2;
		int result = (result2 = PhysicsLayerDefine.GetEnvironmentCheckAllFlag());
		PhysicsLayerDefine.AddObstacleItemTraceFlagByTeam(ref result2, ETeam.TeamPlayer1);
		PhysicsLayerDefine.AddObstacleItemTraceFlagByTeam(ref result, ETeam.TeamPlayer2);
		environmentCheckFlagTeam1 = service.GetLayerMask(result2);
		environmentCheckFlagTeam2 = service.GetLayerMask(result);
		_roleMatch = Matcher.AllOfTags(1001, 46).NoneOfTags(35, 17);
		_advantageMatcher = Matcher.AllOfTags(1001, 46).NoneOfTags(17);
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetGroup(queryableMatch).GetEntities();
		Entity[] entities2 = m_Context.GetGroup(m_Matcher).GetEntities();
		foreach (Entity entity in entities2)
		{
			if (PawnUtil.IsAlive(entity))
			{
				StartRayQuery(world, entity, entities);
			}
		}
		if (advantageRequests.Count > 0)
		{
			Entity[] entities3 = m_Context.GetGroup(_advantageMatcher).GetEntities();
			entities2 = m_Context.GetGroup(_roleMatch).GetEntities();
			foreach (Entity botEntity in entities2)
			{
				StartRayQuery(world, botEntity, entities3);
			}
		}
	}

	protected void StartRayQuery(World world, Entity botEntity, Entity[] queryableEntities)
	{
		RoleAvatarInfoComponent component = botEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		AiAttr aIRoleAttrConfigWithAiID = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world).GetAIRoleAttrConfigWithAiID(component.AiId);
		AdvantageScoreComponent component2 = botEntity.GetComponent<AdvantageScoreComponent, Game>();
		TransformPositionComponent component3 = botEntity.GetComponent<TransformPositionComponent, Game>();
		IRayQueryService service = world.GetService<IRayQueryService>(World.GetServiceType("RayQueryService"));
		int mask = ((TeamUtils.GetTeamGroupId(world, botEntity) == 1) ? environmentCheckFlagTeam1 : environmentCheckFlagTeam2);
		foreach (Entity entity in queryableEntities)
		{
			if (entity == null || entity.ID == botEntity.ID || !PawnUtil.IsAlive(entity) || !TeamUtils.IsHostile(world, botEntity, entity))
			{
				continue;
			}
			TransformPositionComponent component4 = entity.GetComponent<TransformPositionComponent, Game>();
			float num = math.distancesq(component3.LogicPosition, component4.LogicPosition);
			float num2 = 900f;
			float num3 = 180f;
			if (aIRoleAttrConfigWithAiID != null)
			{
				float num4 = (float)aIRoleAttrConfigWithAiID.ViewRange * 0.001f;
				num2 = num4 * num4;
				num3 = (float)aIRoleAttrConfigWithAiID.ViewAngle * 0.001f;
			}
			if (!(num >= num2))
			{
				float3 zero = float3.zero;
				float num5 = 0f;
				BlipRayData blipData = CalcPlayerScoutUtil.GetBlipData(botEntity);
				BlipRayData blipData2 = CalcPlayerScoutUtil.GetBlipData(entity);
				zero = math.normalize(blipData2.Position - blipData.Position);
				num5 = math.distance(blipData.Position, blipData2.Position);
				float num6 = math.dot(blipData.AimDirection, zero);
				float num7 = math.cos(math.clamp(math.radians(num3 / 2f), 0f, MathF.PI));
				if (!(num6 < num7))
				{
					int item = service.RegisterQuery(new Query
					{
						origin = blipData.Position,
						direction = zero,
						distance = num5,
						mask = mask,
						queryEntityID = entity.ID
					});
					component2.RayQueryNums.Add(item);
				}
			}
		}
	}

	protected void ProcessQueryableEntities(World world, Entity botEntity)
	{
		BotPerceptionComponent component = botEntity.GetComponent<BotPerceptionComponent, Game>();
		Entity entity = FindMostDangerousThreat(world, component, botEntity);
		int enemyQueueIndex = component.EnemyQueueIndex;
		ReactionState value = component.EnemyQueue.get_Item(enemyQueueIndex);
		if (entity != null)
		{
			value.EntityId = entity.ID;
		}
		else
		{
			value.EntityId = 0u;
		}
		component.EnemyQueue.set_Item(enemyQueueIndex, value);
		int enemyQueueAttendIndex = enemyQueueIndex;
		component.EnemyQueueAttendIndex = enemyQueueAttendIndex;
		if (!component.IsTargetEnemyEmpty(world))
		{
			UpdateActionType(world, botEntity, component);
		}
		else if (component.ActionType != AIActionType.Disturb && component.ActionType != AIActionType.Retreat)
		{
			_ = component.ActionType;
			_ = 3;
		}
	}

	protected Entity? FindMostDangerousThreat(World world, BotPerceptionComponent botPerceptionComp, Entity botEntity)
	{
		float num = 0f;
		int threatCount = 0;
		BotCloseInfo[] array = new BotCloseInfo[20];
		int num2 = botPerceptionComp.EnemyQueueIndex - 1;
		if (num2 < 0)
		{
			num2 = 19;
		}
		BotTagComponent component = botEntity.GetComponent<BotTagComponent, Game>();
		uint entityId = botPerceptionComp.EnemyQueue.get_Item(num2).EntityId;
		IRayQueryService service = world.GetService<IRayQueryService>(World.GetServiceType("RayQueryService"));
		AdvantageScoreComponent component2 = botEntity.GetComponent<AdvantageScoreComponent, Game>();
		component2.VisionList.Clear();
		uint attackerId = component.attackerId;
		bool flag = attackerId != 0 && world.CommandFrame - component.attackedFrmae < 90;
		foreach (int rayQueryNum in component2.RayQueryNums)
		{
			service.GetResult(rayQueryNum, out var query, out var result);
			Entity entity = world.GetEntity(query.queryEntityID);
			if (query.queryEntityID == attackerId)
			{
				flag = false;
			}
			if (entity != null && !PawnUtil.IsDead(entity) && result.hit != 1)
			{
				InsertThreat(world, array, entity, query.distance, component.aiAttr, botEntity.ID, entityId, ref threatCount);
				component2.AddToVisions(query.queryEntityID);
			}
		}
		component2.RayQueryNums.Clear();
		if (flag)
		{
			Entity entity2 = world.GetEntity(attackerId);
			if (entity2 != null && PawnUtil.IsAlive(entity2) && queryableMatch.Matches(entity2))
			{
				float3 logicPos = PawnUtil.GetCombatActor(botEntity).GetLogicPos();
				float3 logicPos2 = PawnUtil.GetCombatActor(entity2).GetLogicPos();
				float range = math.distance(logicPos, logicPos2);
				_ = component.aiAttr.ViewRange;
				InsertThreat(world, array, entity2, range, component.aiAttr, botEntity.ID, entityId, ref threatCount);
			}
		}
		int num3 = 0;
		int num4 = 1000;
		Entity entity3 = null;
		if (component.aiAttr != null && component.aiAttr.SwitchProbability > 0 && threatCount >= 2)
		{
			num4 = component.aiAttr.HatredAttenuationBonus;
			float score = array[0].score;
			float num5 = array[1].score * (float)component.aiAttr.SwitchProbability * 0.001f;
			float max = score + num5;
			num3 = ((RandomUtil.worldRandomFloat(0f, max) > score) ? 1 : 0);
		}
		if (array.Length != 0 && array[num3].enemyID != 0)
		{
			num = array[num3].score;
			entity3 = world.GetEntity(array[num3].enemyID);
			bool flag2 = true;
			if (botPerceptionComp.LastSene.EntityId != 0)
			{
				bool flag3 = true;
				BotCloseInfo[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i].enemyID == botPerceptionComp.LastSene.EntityId)
					{
						flag3 = false;
						break;
					}
				}
				if (flag3)
				{
					botPerceptionComp.LastSene.UpdateHatred(world.CommandFrameTime, (float)num4 * 0.001f);
				}
			}
			if (flag2 && num > 0f && entity3 != null)
			{
				BotSeneInfo lastSene = new BotSeneInfo(entity3.ID, num, entity3.GetComponent<TransformPositionComponent, Game>().LogicPosition);
				botPerceptionComp.LastSene = lastSene;
			}
		}
		return entity3;
	}

	private void InsertThreat(World world, BotCloseInfo[] threatList, Entity enemy, float range, AiAttr aiAttr, uint botEntityId, uint currentThreatEntityId, ref int threatCount)
	{
		float num = GetTargetHateScore(world, enemy);
		if (aiAttr != null)
		{
			float num2 = 1f;
			if (aiAttr.HpA > 0)
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, enemy.ID, EPropertyEnum.Health);
				float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, enemy.ID, EPropertyEnum.Armor);
				num2 = math.clamp((float)aiAttr.HpA * 0.001f / ((float)aiAttr.HpB * 0.001f + finalPropertyValue + finalPropertyValue2), 0.1f, 1000f);
			}
			float num3 = math.pow((float)aiAttr.DistanceA * 0.001f * range, (float)aiAttr.DistanceB * 0.001f);
			float num4 = math.clamp(1f - num3, 0.1f, 1000f);
			float num5 = 1f;
			if (currentThreatEntityId == enemy.ID)
			{
				num5 = math.clamp((float)aiAttr.CurrentTargetBonus * 0.001f, 0.1f, 1000f);
			}
			float num6 = 1f;
			if (GetKillCreditEntity(world, enemy.ID, botEntityId, 20u))
			{
				num6 = math.clamp((float)aiAttr.AttackedBonus * 0.001f, 0.1f, 1000f);
			}
			num = num * num2 * num4 * num5 * num6;
			if (PawnUtil.IsTurret(enemy) && enemy.GetComponent<AIReplicationStateComponent, Game>().CurrentTargetEntityId == 0)
			{
				num *= 0f;
			}
		}
		int i;
		for (i = 0; i < threatCount && num <= threatList[i].score; i++)
		{
		}
		if (i < 16)
		{
			if (threatCount < 16)
			{
				threatCount++;
			}
			for (int num7 = math.min(threatCount, 16) - 1; num7 > i; num7--)
			{
				threatList[num7] = threatList[num7 - 1];
			}
			threatList[i] = new BotCloseInfo
			{
				enemyID = enemy.ID,
				range = range,
				score = num
			};
		}
	}

	public int GetTargetHateScore(World world, Entity entity)
	{
		int gameMode = (int)world.GetSingletonComponent<GameStateComponent>().GameMode;
		AiGameModeTableInterface iConfigData = GameConfigManager.GetIConfigData<AiGameModeTableInterface>(world);
		if (iConfigData == null)
		{
			return 0;
		}
		AIGameMode aIGameModeConfig = iConfigData.GetAIGameModeConfig(gameMode);
		if (aIGameModeConfig == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, int> item in aIGameModeConfig.HateScoreMap)
		{
			if (entity.HasTag(item.Key))
			{
				return item.Value;
			}
		}
		return 0;
	}

	public void PostExecute()
	{
		World world = GetWorld();
		if (advantageRequests.Count > 0)
		{
			foreach (uint advantageRequest in advantageRequests)
			{
				CalculateSingleAdvantageScore(world, advantageRequest);
			}
			advantageRequests.Clear();
		}
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		foreach (Entity entity in entities)
		{
			if (PawnUtil.IsAlive(entity))
			{
				ProcessQueryableEntities(world, entity);
			}
		}
	}

	private bool GetKillCreditEntity(World world, uint attackerEntityId, uint hitEntityId, uint killCreditWindow)
	{
		AliveHurtCountInfo aliveHurtCountInfo = world.GetSingletonComponent<GameStaticsDetailComponent>().TryGetAliveHurtCountInfo(hitEntityId);
		if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
		{
			return false;
		}
		for (int num = aliveCounters.Count - 1; num >= 0; num--)
		{
			AliveCounter aliveCounter = aliveCounters[num];
			if (aliveCounter.HatredEntityID == attackerEntityId && aliveCounter.CommandFrame >= world.CommandFrame - killCreditWindow)
			{
				return true;
			}
		}
		return false;
	}

	private float CalculateKillScore(World world, Entity entity, Entity targetEntity, AiAttr aiAttr, AiAttr? targetAiAttr)
	{
		float result = 1f;
		if (targetEntity == null || aiAttr == null || entity == null)
		{
			return result;
		}
		float healthPercent = BotUtility.GetHealthPercent(world, entity);
		float healthPercent2 = BotUtility.GetHealthPercent(world, targetEntity);
		int weaponType = BotUtility.GetWeaponType(world, entity);
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			return result;
		}
		Tables tables = service.GetTables();
		if (tables == null)
		{
			return result;
		}
		TbWeaponType tbWeaponType = tables.TbWeaponType;
		if (tbWeaponType == null)
		{
			return result;
		}
		cfg.common.WeaponType weaponType2 = tbWeaponType.Get(weaponType);
		if (weaponType2 == null)
		{
			return result;
		}
		int value = 1000;
		if (PawnUtil.IsRole(targetEntity))
		{
			int weaponType3 = BotUtility.GetWeaponType(world, targetEntity);
			if (weaponType2.RestraintCoefficient == null || !weaponType2.RestraintCoefficient.TryGetValue(weaponType3, out value))
			{
				return result;
			}
		}
		else if (weaponType2.OtherRestraints != null)
		{
			foreach (KeyValuePair<int, int> otherRestraint in weaponType2.OtherRestraints)
			{
				if (targetEntity.HasTag(otherRestraint.Key))
				{
					value = otherRestraint.Value;
					break;
				}
			}
		}
		float num = (float)value / 1000f;
		float num2 = (GetHurtWithinTheTimeLimit(world, entity) ? 1f : 0f);
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 logicPosition2 = targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float num3 = math.length(logicPosition - logicPosition2);
		if (num3 == 0f)
		{
			num3 = 0.01f;
		}
		float num4 = math.min((float)aiAttr.ShootRange / 1000f / num3, 1f);
		float num5 = 1f;
		if (targetAiAttr != null)
		{
			num5 = math.min((float)targetAiAttr.ShootRange / 1000f / num3, 1f);
		}
		float num6 = (BotUtility.IsHostCompletelyWithRoleEntity(world, entity) ? 0f : 1f);
		float num7 = (float)aiAttr.SneakAttacGgain / 1000f;
		float num8 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.TimidRate) / 1000f;
		float num9 = (float)aiAttr.CustodyConservativeRate / 1000f;
		int num10 = 2;
		if (targetAiAttr != null)
		{
			num10 = (int)GamePlayStaticUtils.GetFinalPropertyValue(world, targetEntity.ID, EPropertyEnum.PutDeath);
		}
		return num * (math.pow(healthPercent, num8 + num9 * num6) / (math.pow(healthPercent, num8 + num9 * num6) + math.max(math.pow(healthPercent2, num10) - num7 * num2, 0f))) * (2f * num4 / (num4 + num5));
	}

	private void CalculateSingleAdvantageScore(World world, uint target)
	{
		Entity entity = world.GetEntity(target);
		if (entity == null || PawnUtil.IsDead(entity))
		{
			return;
		}
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity[] entities = m_Context.GetGroup(_advantageMatcher).GetEntities();
		foreach (Entity entity2 in entities)
		{
			if (!TeamUtils.IsHostile(world, entity2, entity))
			{
				continue;
			}
			AdvantageScoreComponent component2 = entity2.GetComponent<AdvantageScoreComponent, Game>();
			RoleAvatarInfoComponent component3 = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component3 == null)
			{
				continue;
			}
			int aiId = component3.AiId;
			AiAttr aiAttr = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world)?.GetAIRoleAttrConfigWithAiID(aiId);
			if (aiAttr == null)
			{
				continue;
			}
			float num = 0f;
			num = ((!component2.VisionList.Contains(target)) ? ((float)aiAttr.VisibilityWeight / 1000f) : 1f);
			TransformPositionComponent component4 = entity2.GetComponent<TransformPositionComponent, Game>();
			if (component4 != null)
			{
				float3 logicPosition = component4.LogicPosition;
				float3 logicPosition2 = component.LogicPosition;
				float num2 = math.length(logicPosition - logicPosition2);
				if (num2 <= 0f)
				{
					num2 = 0.01f;
				}
				float healthPercent = BotUtility.GetHealthPercent(world, entity2);
				float num3 = math.min((float)aiAttr.ShootRange / 1000f / num2, 1f);
				float score = healthPercent * num3 * num;
				component2.SetAdvantageScore(world, target, score);
			}
		}
	}

	private bool GetAdvantageScore(World world, Entity targetEntity, out float score)
	{
		bool result = true;
		score = 0f;
		Entity[] entities = m_Context.GetGroup(_advantageMatcher).GetEntities();
		foreach (Entity entity in entities)
		{
			if (TeamUtils.IsHostile(world, entity, targetEntity))
			{
				if (!entity.GetComponent<AdvantageScoreComponent, Game>().TryGetScore(targetEntity.ID, out var score2))
				{
					result = false;
					break;
				}
				if (world.CommandFrame - score2.frame > 3)
				{
					result = false;
					break;
				}
				score += score2.score;
			}
		}
		return result;
	}

	private bool GetHurtWithinTheTimeLimit(World world, Entity entity, float time = 2f)
	{
		AliveHurtCountInfo aliveHurtCountInfo = world.GetSingletonComponent<GameStaticsDetailComponent>().TryGetAliveHurtCountInfo(entity.ID);
		if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
		{
			return false;
		}
		int num = aliveCounters.Count - 1;
		if (num >= 0)
		{
			return (float)(world.CommandFrame - aliveCounters[num].CommandFrame) * world.ConstantCommandFrameInterval <= time;
		}
		return false;
	}

	private void UpdateActionType(World world, Entity botEntity, BotPerceptionComponent botPerceptionComp)
	{
		TbDecisionMakingBehavior tbDecisionMakingBehavior = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDecisionMakingBehavior;
		if (tbDecisionMakingBehavior == null)
		{
			return;
		}
		uint targetEnemyId = botPerceptionComp.GetTargetEnemyId();
		Entity entity = world.GetEntity(targetEnemyId);
		if (entity == null)
		{
			return;
		}
		RoleAvatarInfoComponent component = botEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		AiAttr aIRoleAttrConfigWithAiID = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world).GetAIRoleAttrConfigWithAiID(component.AiId);
		AiAttr targetAiAttr = null;
		RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component2 != null)
		{
			targetAiAttr = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world).GetAIRoleAttrConfigWithAiID(component2.AiId);
		}
		float num = CalculateKillScore(world, botEntity, entity, aIRoleAttrConfigWithAiID, targetAiAttr);
		float num2 = -1f;
		AIActionType aIActionType = AIActionType.Max;
		botEntity.GetComponent<BotTagComponent, Game>();
		float3 logicPosition = botEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3 logicPosition2 = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		foreach (DecisionMakingBehavior data in tbDecisionMakingBehavior.DataList)
		{
			if (data.KillScore == null || data.KillScore.Count < 2 || data.KillScore[0] > num || data.KillScore[1] <= num)
			{
				continue;
			}
			if (data.AdvantageScore != null && data.AdvantageScore.Count >= 2)
			{
				if (num2 < 0f)
				{
					if (!GetAdvantageScore(world, entity, out var score))
					{
						advantageRequests.Add(entity.ID);
						advantageRequests.Add(botEntity.ID);
						break;
					}
					GetAdvantageScore(world, botEntity, out var score2);
					float num3 = (float)aIRoleAttrConfigWithAiID.JobIntensity / 1000f;
					float num4 = score + score2;
					num2 = ((!(num4 > 0f)) ? 0f : (score / num4 * num3));
				}
				if (data.AdvantageScore[0] > num2 || data.AdvantageScore[1] <= num2)
				{
					continue;
				}
			}
			if (data.RangeCondition != 0)
			{
				float num5 = (float)aIRoleAttrConfigWithAiID.ShootRange / 1000f;
				if (((math.distancesq(logicPosition, logicPosition2) <= num5 * num5) ? 1 : 2) != data.RangeCondition)
				{
					continue;
				}
			}
			aIActionType = (AIActionType)data.ExecutionBehavior;
			break;
		}
		if (aIActionType != AIActionType.Max)
		{
			botPerceptionComp.ActionType = aIActionType;
		}
	}
}
