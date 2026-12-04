using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using cfg.common;

namespace CSnap.Core;

[Name("寻找最近回血点", 0)]
[Category("行为树/Bot")]
public class BTAT_FindNearestHealthRecoverPosition : BT_ActionTask
{
	public BBParameter<Vector3> Position;

	protected override void OnExecute()
	{
		base.OnExecute();
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1009);
		Context context = Context.AttachedEntityWorld.GetContexts().GetContext<Game>();
		float3 logicPosition = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		Entity[] entities = context.GetEntities(matcher);
		float3 float5 = AIUtility.InvalidLocation;
		float num = float.MaxValue;
		List<float3> paths = CollectionPool<List<float3>, float3>.Get();
		SearchForEnemyTurret(out var center, out var radius);
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			InteractModelDataComponent component = entity.GetComponent<InteractModelDataComponent, Game>();
			if (component == null || (component.InstanceXls.SubType != 3 && component.InstanceXls.SubType != 14))
			{
				continue;
			}
			float num2 = 1f;
			paths.Clear();
			CombatActorInteract combatActorInteract = null;
			if (component.InstanceXls.SubType == 14)
			{
				if ((entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorInteract).CheckHandleable(Context.OwnerEntity.ID))
				{
					combatActorInteract = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
					float3 logicPos = combatActorInteract.GetLogicPos();
					if (radius > 0f)
					{
						if (math.sqrMagnitude(logicPos - logicPosition) >= num)
						{
							continue;
						}
						Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7).CalculatePath(logicPosition, logicPos, ref paths);
						if (CheckAcrossCircle(paths, center, radius) && Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>() != null)
						{
							GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
						}
					}
				}
			}
			else if (component.InstanceXls.SubType == 3 && TeamUtils.IsTeamMate(Context.OwnerEntity, entity))
			{
				combatActorInteract = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
			}
			if (combatActorInteract != null)
			{
				float num3 = math.sqrMagnitude(combatActorInteract.GetLogicPos() - logicPosition) * num2;
				if (num3 < num)
				{
					float5 = combatActorInteract.GetLogicPos();
					num = num3;
				}
			}
		}
		CollectionPool<List<float3>, float3>.Release(paths);
		if (AIUtility.IsValidLocation(float5))
		{
			Position.value = float5.ToVector3();
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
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
