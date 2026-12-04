using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;
using cfg.common;

namespace CSnap.Core;

[Name("Bot 吃血包", 0)]
[Category("行为树/Bot")]
public class BTAT_MoveToNearestHealthRecover : BT_ActionTask
{
	public BBParameter<bool> needGallop;

	public NavMeshPathStatus navMeshPathStatus = NavMeshPathStatus.PathPartial;

	public BBParameter<Vector3> goalPosition;

	public BBParameter<float> keepDistance = 0.1f;

	private Vector3? lastRequest;

	private float3 TargetPosition;

	private uint TargetInteract;

	private bool IsHealthPack;

	private bool NeedWaitHealthPackCD;

	private bool IsReachPosWaitingForCD;

	protected int _pathId;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (!TryFindHealthRecover())
		{
			EndAction(success: false);
		}
	}

	private bool TryFindHealthRecover()
	{
		lastRequest = null;
		if (HandleFindNearestHealthRecover())
		{
			goalPosition.value = TargetPosition.ToVector3();
			return true;
		}
		return false;
	}

	protected override void OnUpdate()
	{
		if (CheckTargetIsGetBySelfRecently())
		{
			EndAction(success: true);
			return;
		}
		if (!IsReachPosWaitingForCD)
		{
			if (lastRequest != goalPosition.value)
			{
				AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
				RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
				bool flag = needGallop.value && RandomUtil.worldRandomFloat(0f, 1f) < iConfigData.GetAIGallopRate(component.AiId);
				if (!Context.AICommand.ComputePath(goalPosition.value.ToFloat3(), out _pathId, (int)navMeshPathStatus, flag))
				{
					EndAction(success: false);
					return;
				}
			}
			else if (!Context.AICommand.HasPath())
			{
				Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
				if (IsHealthPack && CheckTargetIsGetBySelfRecently())
				{
					EndAction(success: true);
				}
				else
				{
					EndAction(success: false);
				}
				return;
			}
			lastRequest = goalPosition.value;
			if (math.distance(Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, goalPosition.value.ToFloat3()) < keepDistance.value)
			{
				Context.AICommand.ClearNavMeshPath(_pathId);
				if (CheckTargetIsGetBySelfRecently())
				{
					EndAction(success: true);
					return;
				}
				if (IsHealthPack)
				{
					IsReachPosWaitingForCD = true;
				}
				else
				{
					EndAction(success: false);
				}
			}
		}
		if (!CheckTargetIsValid() && !TryFindHealthRecover())
		{
			EndAction(success: false);
		}
	}

	protected override void OnPause()
	{
		OnStop();
	}

	protected override void OnStop()
	{
		if (lastRequest.HasValue && Context.OwnerEntity != null)
		{
			Context.AICommand.ClearNavMeshPath(_pathId);
		}
		lastRequest = null;
	}

	private bool CheckTargetIsGetBySelfRecently()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity(TargetInteract);
		if (entity == null)
		{
			return false;
		}
		InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.LastHandleSuccessEntityId == Context.OwnerEntity.ID && component.TimeChangeTargetState > 0 && Context.AttachedEntityWorld.CommandFrameTime - component.LastHandleOverTime < 3f)
		{
			return true;
		}
		return false;
	}

	private bool CheckTargetIsValid()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity(TargetInteract);
		if (entity == null)
		{
			return false;
		}
		if (!(entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorInteract))
		{
			return false;
		}
		if (GetHealthCoverLeftCD(Context.AttachedEntityWorld, entity, out var _))
		{
			if (NeedWaitHealthPackCD)
			{
				return true;
			}
			return false;
		}
		if (NeedWaitHealthPackCD)
		{
			NeedWaitHealthPackCD = false;
		}
		if (IsReachPosWaitingForCD)
		{
			IsReachPosWaitingForCD = false;
			lastRequest = null;
		}
		return true;
	}

	private bool HandleFindNearestHealthRecover()
	{
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1009);
		Context context = Context.AttachedEntityWorld.GetContexts().GetContext<Game>();
		float3 logicPosition = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		Entity[] entities = context.GetEntities(matcher);
		NeedWaitHealthPackCD = false;
		IsReachPosWaitingForCD = false;
		float3 float5 = AIUtility.InvalidLocation;
		float num = float.MaxValue;
		List<float3> paths = CollectionPool<List<float3>, float3>.Get();
		float speed = GetSpeed();
		SearchForEnemyTurret(out var center, out var radius);
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
			if (component == null || (component.InstanceXls.SubType != 3 && component.InstanceXls.SubType != 14))
			{
				continue;
			}
			bool needWaitHealthPackCD = false;
			float num2 = float.MaxValue;
			float num3 = 1f;
			bool flag = false;
			paths.Clear();
			CombatActorInteract combatActorInteract = null;
			if (component.InstanceXls.SubType == 14)
			{
				combatActorInteract = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
				num2 = math.sqrMagnitude(combatActorInteract.GetLogicPos() - logicPosition);
				flag = true;
				if (GetHealthCoverLeftCD(Context.AttachedEntityWorld, entity, out var leftCDTime))
				{
					needWaitHealthPackCD = true;
					float num4 = leftCDTime * speed;
					num4 *= num4;
					if (num4 > num2)
					{
						num2 = num4;
					}
				}
				if (num2 >= num)
				{
					continue;
				}
				if (radius > 0f)
				{
					Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7).CalculatePath(logicPosition, combatActorInteract.GetLogicPos(), ref paths);
					if (CheckAcrossCircle(paths, center, radius))
					{
						RoleAvatarInfoComponent component2 = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
						if (component2 != null)
						{
							AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
							if (GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, entity.ID, EPropertyEnum.Health) < (float)iConfigData.GetAIAcrossTurretMinHp(component2.AiId))
							{
								continue;
							}
							int aIAcrossTurretAddDis = iConfigData.GetAIAcrossTurretAddDis(component2.AiId);
							float num5 = Mathf.Sqrt(num2) + (float)aIAcrossTurretAddDis;
							num2 = num5 * num5;
						}
					}
				}
			}
			else if (component.InstanceXls.SubType == 3 && TeamUtils.IsTeamMate(Context.OwnerEntity, entity))
			{
				combatActorInteract = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
				num2 = math.sqrMagnitude(combatActorInteract.GetLogicPos() - logicPosition);
			}
			if (combatActorInteract == null)
			{
				continue;
			}
			num2 *= num3;
			if (num2 < num)
			{
				if (flag)
				{
					_ = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
					NeedWaitHealthPackCD = needWaitHealthPackCD;
					IsHealthPack = true;
				}
				else
				{
					NeedWaitHealthPackCD = false;
					IsHealthPack = false;
				}
				TargetInteract = entity.ID;
				float5 = combatActorInteract.GetLogicPos();
				num = num2;
			}
		}
		CollectionPool<List<float3>, float3>.Release(paths);
		if (AIUtility.IsValidLocation(float5))
		{
			TargetPosition = float5;
			return true;
		}
		return false;
	}

	private bool GetHealthCoverLeftCD(World world, Entity interactEntity, out float leftCDTime)
	{
		leftCDTime = 0f;
		InteractHandleStateComponent component = interactEntity.GetComponent<InteractHandleStateComponent>();
		if (component == null)
		{
			return false;
		}
		if (!(interactEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorInteract combatActorInteract))
		{
			return false;
		}
		if (combatActorInteract.CheckHandleable(Context.OwnerEntity.ID))
		{
			return false;
		}
		if (component.TimeChangeTargetState < 0)
		{
			return false;
		}
		leftCDTime = component.LastHandleOverTime + component.TimeChangeTotalTime - world.CommandFrameTime;
		return leftCDTime > 0f;
	}

	private float GetSpeed()
	{
		float result = 5f;
		if (!(Context.OwnerEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			return result;
		}
		MovementConfigBase moveConfigByState = combatBasePawnActor.GetMoveConfigByState(EMoveState.Walk);
		if (!(moveConfigByState is WalkMoveConfig))
		{
			return result;
		}
		return (moveConfigByState as WalkMoveConfig).normalMaxSpeedConfig.maxSpeedForward;
	}

	private bool SearchForEnemyTurret(out float3 center, out float radius)
	{
		center = AIUtility.InvalidLocation;
		radius = -1f;
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = Context.AttachedEntityWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (!TeamUtils.IsHostile(Context.AttachedEntityWorld, Context.OwnerEntity, entity))
			{
				continue;
			}
			CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
			if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(Context.AttachedEntityWorld, entity))
			{
				int uniqueID = entity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
				Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(Context.AttachedEntityWorld).GetTurretConfig(uniqueID);
				if (turretConfig != null)
				{
					center = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
					radius = turretConfig.AttackRange;
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckAcrossCircle(List<float3> paths, float3 center, float radius)
	{
		bool flag = false;
		for (int i = 0; i < paths.Count; i++)
		{
			if (flag)
			{
				return true;
			}
			if (CheckDistance(paths.get_Item(i), center, radius))
			{
				flag = true;
				return true;
			}
			if (i > 0)
			{
				flag |= MathExtendUtils.DoesPathCrossCircle(paths.get_Item(i - 1).ToVector3(), paths.get_Item(i).ToVector3(), center.ToVector3(), radius);
			}
		}
		return flag;
	}

	private bool CheckDistance(float3 point, float3 center, float radius)
	{
		float3 x = point - center;
		if (math.abs(x.x) > radius)
		{
			return false;
		}
		if (math.abs(x.y) > radius)
		{
			return false;
		}
		if (math.abs(x.z) > radius)
		{
			return false;
		}
		if (math.sqrMagnitude(x) <= radius * radius)
		{
			return true;
		}
		return false;
	}
}
