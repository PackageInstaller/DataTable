#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.AI;

namespace CustomGamePlay;

public class AICombatSystem : ExecuteSystemBase<Game>
{
	public AICombatSystem()
		: base((IMatcher)Matcher<Game>.AllOf<AICombatComponent>())
	{
	}

	public override void Execute()
	{
		base.Execute();
		GetSingletonComponent<AIPerceptionSingletonComponent>().SenseReplaceContainer.Clear();
	}

	protected override void Execute(Entity entity)
	{
		AICombatComponent component = entity.GetComponent<AICombatComponent, Game>();
		AIReplicationStateComponent component2 = entity.GetComponent<AIReplicationStateComponent, Game>();
		ClearInvalidSource(component.SenseSourceList);
		ClearInvalidSource(component.SightSenseSourceList);
		UpdateChecker(entity);
		UpdateGaugeState(entity, component, component2);
		AICombatSate currentCombatState = component2.CurrentCombatState;
		if ((uint)(currentCombatState - 3) <= 2u)
		{
			OnCombatingOrCombatInvestigationOrReadyUpdate(entity, component, component2);
		}
	}

	private void UpdateChecker(Entity entity)
	{
		AISpecialStateComponent component = entity.GetComponent<AISpecialStateComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < component.Checkers.Count; i++)
		{
			if (component.Checkers[i].Check(GetWorld()))
			{
				component.RemovalCheckerIndex.Add(i);
			}
		}
		for (int num = component.RemovalCheckerIndex.Count - 1; num >= 0; num--)
		{
			component.Checkers.RemoveAt(component.RemovalCheckerIndex[num]);
		}
		component.RemovalCheckerIndex.Clear();
	}

	private void ClearInvalidSource(List<AISenseSourceInfo> sourceList)
	{
		if (sourceList == null || sourceList.Count <= 0)
		{
			return;
		}
		for (int num = sourceList.Count - 1; num >= 0; num--)
		{
			AISenseSourceInfo item = sourceList[num];
			if (!item.IsValid)
			{
				sourceList.Remove(item);
			}
		}
	}

	private void UpdateGaugeState(Entity entity, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		AIGaugeState gaugeState = combatComponent.GaugeState;
		UpdateGaugeStateValue(entity, combatComponent);
		HandleLostPerception(combatComponent, gaugeState);
		UpdateGaugeValue(combatComponent, replicationStateComponent);
		UpdateCombatStateCheck(entity, combatComponent, replicationStateComponent);
	}

	private void UpdateGaugeStateValue(Entity entity, AICombatComponent combatComponent)
	{
		if (!combatComponent.EnableGauge)
		{
			combatComponent.GaugeState = AIGaugeState.None;
		}
		else if (entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorMonster combatActorMonster && combatActorMonster.HasAnyValidTargetExceptTeamHearing())
		{
			combatComponent.GaugeState = ((!combatActorMonster.HasAnySeenCloseTarget()) ? AIGaugeState.LowIncrease : AIGaugeState.FastIncrease);
		}
		else
		{
			combatComponent.GaugeState = AIGaugeState.Decrease;
		}
	}

	private void HandleLostPerception(AICombatComponent combatComponent, AIGaugeState previousGaugeState)
	{
		if ((previousGaugeState & AIGaugeState.Increase) != 0 && combatComponent.GaugeState == AIGaugeState.Decrease)
		{
			combatComponent.RemainingKeepGaugeDuration = combatComponent.LoseSenseMaintainGaugeDuration;
		}
		if (combatComponent.RemainingKeepGaugeDuration > 0f && (combatComponent.GaugeState & AIGaugeState.Increase) == 0)
		{
			combatComponent.RemainingKeepGaugeDuration -= DeltaTime;
			combatComponent.GaugeState = AIGaugeState.None;
		}
		else
		{
			combatComponent.RemainingKeepGaugeDuration = 0f;
		}
	}

	private void UpdateGaugeValue(AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		float num = 0f;
		switch (combatComponent.GaugeState)
		{
		case AIGaugeState.FastIncrease:
			num = DeltaTime * combatComponent.FastIncreaseGaugeRate;
			break;
		case AIGaugeState.LowIncrease:
			num = DeltaTime * combatComponent.IncreaseGaugeRate;
			break;
		case AIGaugeState.Decrease:
			num = (0f - DeltaTime) * combatComponent.DecreaseGaugeRate;
			break;
		}
		if (num != 0f)
		{
			AICombatUtility.SetGaugeValue(combatComponent, replicationStateComponent, replicationStateComponent.CurrentGauge + num);
		}
	}

	public void UpdateCombatStateCheck(Entity entity, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		UpdateCombatState(entity, combatComponent, replicationStateComponent);
	}

	private void UpdateCombatState(Entity entity, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		if (entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorMonster combatActorMonster)
		{
			combatActorMonster.DefaultUpdateCombatStateFunc();
		}
		AICombatUtility.SetCombatState(GetWorld(), combatComponent, replicationStateComponent, combatComponent.DesiredCombatState);
	}

	private void OnCombatingOrCombatInvestigationOrReadyUpdate(Entity entity, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		if (replicationStateComponent.CurrentTargetEntityId == 0 || combatComponent.CurrentRoleTargetDirty)
		{
			combatComponent.CurrentRoleTargetDirty = false;
			UpdateRoleTarget(entity, combatComponent.SelectRoleDirtyType, combatComponent, replicationStateComponent);
			return;
		}
		Entity entity2 = GetWorld().GetEntity(replicationStateComponent.CurrentTargetEntityId);
		bool flag = AIPerceptionUtility.HasPerceptionSource(entity2);
		if (entity2 != null && !PawnUtil.IsDead(entity2) && flag)
		{
			return;
		}
		if (GetSingletonComponent<AIPerceptionSingletonComponent>().SenseReplaceContainer.TryGetValue(replicationStateComponent.CurrentTargetEntityId, out var value))
		{
			if (AIPerceptionUtility.HasPerceptionSource(GetWorld().GetEntity(value)))
			{
				SetCurrentTarget(entity, value);
			}
			else
			{
				AICombatUtility.MarkCurrentRoleTarget(GetWorld(), combatComponent.SelectRoleDirtyType, entity.ID);
			}
		}
		else
		{
			AICombatUtility.MarkCurrentRoleTarget(GetWorld(), combatComponent.SelectRoleDirtyType, entity.ID);
		}
	}

	private void UpdateRoleTarget(Entity entity, ESelectRoleDirtyType selectRoleDirtyType, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		UpdateCurrentRoleTarget(entity, combatComponent.SelectRoleDirtyType, combatComponent, replicationStateComponent);
	}

	private void SortSourceInfo(AICombatComponent combatComponent)
	{
		combatComponent.SenseSourceList.Sort();
	}

	private void UpdateCurrentRoleTarget(Entity entity, ESelectRoleDirtyType selectRoleDirtyType, AICombatComponent combatComponent, AIReplicationStateComponent replicationStateComponent)
	{
		combatComponent.CurrentRoleTargetDirty = false;
		CalculateScore(entity, combatComponent, combatComponent.SenseSourceList);
		SortSourceInfo(combatComponent);
		CombatActorMonster combatActorMonster = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor as CombatActorMonster;
		IBrain brain = (entity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain();
		if (combatActorMonster != null && !combatActorMonster.HasAnyValidTarget())
		{
			Entity entity2 = GetWorld().GetEntity(replicationStateComponent.CurrentTargetEntityId);
			if (entity2 != null && PawnUtil.IsDead(entity2))
			{
				AIPerceptionUtility.ForgetSource(entity, replicationStateComponent.CurrentTargetEntityId);
				AICombatUtility.SetGaugeValue(combatComponent, replicationStateComponent, combatComponent.CombatGauge);
			}
			return;
		}
		AISenseSourceInfo aISenseSourceInfo = combatComponent.SenseSourceList[0];
		for (int i = 0; i < combatComponent.SenseSourceList.Count; i++)
		{
			if (combatComponent.SenseSourceList[i].IsHostile)
			{
				aISenseSourceInfo = combatComponent.SenseSourceList[i];
				break;
			}
		}
		if (aISenseSourceInfo.SourceId != FAISenseSourceId.InvalidSource)
		{
			if (AIPerceptionUtility.GetSourceTransform(GetWorld(), aISenseSourceInfo.SourceId, out var _))
			{
				SetCurrentTarget(entity, aISenseSourceInfo.SourceId.EntityId);
			}
			else
			{
				Log.Error("[AI][Monster]无法通过sourceId找到注册的Source，是否忘记注册？");
			}
		}
		brain?.SetBlackboardVariableAsFloat3("LastSenseLocation", aISenseSourceInfo.LastUpdateInfo.LastSenseLocation);
	}

	private void SetCurrentTarget(Entity entity, uint entityId)
	{
		entity.GetComponent<AIReplicationStateComponent, Game>().CurrentTargetEntityId = entityId;
		_ = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor;
		IBrain brain = (entity.GetEntityActor<IEntityActor>() as IBrainGetter)?.GetIBrain();
		brain?.SetBlackboardVariableAsTargeID("CurrentTarget", entityId);
		brain?.SetBlackboardVariableValue("CurrentTargetId", (int)entityId);
	}

	public void ClearScore(List<AISenseSourceInfo> sourceInfos)
	{
		for (int i = 0; i < sourceInfos.Count; i++)
		{
			AISenseSourceInfo value = sourceInfos[i];
			value.Score = 0f;
			sourceInfos[i] = value;
		}
	}

	private void CalculateScore(Entity entity, AICombatComponent combatComponent, List<AISenseSourceInfo> sourceInfos)
	{
		ClearScore(sourceInfos);
		if (entity == null)
		{
			Log.Error("[Monster]  CalculateScore monsterEntity null");
			return;
		}
		AIHatredConfig hatredConfig = combatComponent.HatredConfig;
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		for (int i = 0; i < sourceInfos.Count; i++)
		{
			float distance = GetDistance(sourceInfos[i], logicPosition);
			float num = 0f;
			Entity entity2 = GetWorld().GetEntity(sourceInfos[i].SourceId.EntityId);
			if (entity2 != null)
			{
				if (PawnUtil.IsMonster(entity2))
				{
					MonsterInfoComponent component = entity2.GetComponent<MonsterInfoComponent>();
					if (component != null && component.HasInitialized)
					{
						num = component.BaseProperty.BaseThreatValue * (float)combatComponent.TauntMultiplier;
					}
				}
				else if (PawnUtil.GetCombatActor(entity2) is IThreatValue threatValue)
				{
					num = threatValue.GetBaseThreatValue();
				}
			}
			MonsterInfoComponent component2 = entity.GetComponent<MonsterInfoComponent>();
			float distance2 = GetDistance(sourceInfos[i], component2.SpawnInfo.SpawnPos);
			if (component2.InstanceInfo.EQSLimitDis && distance2 > component2.BaseProperty.DisengagementDistance)
			{
				AISenseSourceInfo value = sourceInfos[i];
				value.Score = AISenseSourceInfo.InvalidScore;
				sourceInfos[i] = value;
			}
			else if (distance < (float)hatredConfig.HatredDistance)
			{
				float num2 = distance * (float)hatredConfig.DistanceCoefficient + num;
				if (sourceInfos[i].IsValid)
				{
					AISenseSourceInfo value2 = sourceInfos[i];
					float postProcessedSumThreatValue = value2.GetPostProcessedSumThreatValue(hatredConfig);
					value2.Score = value2.Score + postProcessedSumThreatValue + num2;
					value2.DistanceScore = distance * (float)hatredConfig.DistanceCoefficient;
					value2.SenseScore = postProcessedSumThreatValue;
					sourceInfos[i] = value2;
				}
				else
				{
					AISenseSourceInfo value3 = sourceInfos[i];
					value3.Score = AISenseSourceInfo.InvalidScore;
					sourceInfos[i] = value3;
				}
			}
			else
			{
				AISenseSourceInfo value4 = sourceInfos[i];
				value4.Score = AISenseSourceInfo.InvalidScore;
				sourceInfos[i] = value4;
			}
		}
	}

	private float GetDistance(AISenseSourceInfo info, float3 selfPosition)
	{
		if (!AIPerceptionUtility.GetSourceTransform(GetWorld(), info.SourceId, out var pos))
		{
			return 0f;
		}
		return math.distance(pos, selfPosition);
	}

	public bool CanSenseValidTarget(AICombatComponent combatComponent, FAISenseSourceId targetId)
	{
		return combatComponent.SenseSourceList.Exists((AISenseSourceInfo info) => (info.IsValid && info.SourceId == targetId && info.LastUpdateInfo.Stimulus.SuccessfullySensed) ? true : false);
	}
}
