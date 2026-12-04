using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot 获取实体数量、位置", 0)]
[Category("行为树/Bot")]
[Description("获取指定坐标、指定范围内的实体数量")]
public class BATA_GetEntityCount : BT_ActionTask
{
	[ParadoxNotion.Design.Header("类型选择")]
	public RangeType RangeType;

	[ParadoxNotion.Design.Header("中心坐标")]
	public BBParameter<Vector3> Position;

	[ParadoxNotion.Design.Header("圆形半径")]
	public BBParameter<float> Radius = 2f;

	[ParadoxNotion.Design.Header("方形长宽高")]
	public BBParameter<Vector3> RectData;

	[ParadoxNotion.Design.Header("方形朝向四元数")]
	public BBParameter<Quaternion> QuaternionData;

	public TeamType Team;

	public BBParameter<int> Num;

	[ParadoxNotion.Design.Header("选择目标")]
	public SelectType TargetType;

	[ParadoxNotion.Design.Header("目标位置")]
	public BBParameter<Vector3> TargetPosition;

	private List<uint> targetList;

	protected override void OnExecute()
	{
		BaseCombatActorComponent component = Context.OwnerEntity.GetComponent<BaseCombatActorComponent, Game>();
		if (component?.BaseCombatActor == null)
		{
			EndAction(success: false);
			return;
		}
		targetList = CollectionPool<List<uint>, uint>.Get();
		Context context = Context.AttachedEntityWorld.GetContexts().GetContext<Game>();
		INoneOfMatcher matcher = Matcher.AllOfTags(1001, 46).NoneOfTags(17);
		INoneOfMatcher matcher2 = Matcher.AllOfTags(1003).NoneOfTags(17, 1025);
		int num = CountEntities(context.GetGroup(matcher).GetEntities(), component.BaseCombatActor) + CountEntities(context.GetGroup(matcher2).GetEntities(), component.BaseCombatActor);
		Num.value = num;
		if (num > 0)
		{
			float3 pos = AIUtility.InvalidLocation;
			switch (TargetType)
			{
			case SelectType.Random:
			{
				int index = UnityEngine.Random.Range(0, targetList.Count);
				uint id = targetList.get_Item(index);
				CombatActor combatActor = PawnUtil.GetCombatActor(Context.AttachedEntityWorld.GetEntity(id));
				if (combatActor != null)
				{
					pos = combatActor.GetLogicPos();
				}
				break;
			}
			case SelectType.Nearest:
				GetNearestEntity(ref pos);
				break;
			case SelectType.Farthest:
				GetFarthestEntity(ref pos);
				break;
			}
			TargetPosition.value = pos.ToVector3();
		}
		CollectionPool<List<uint>, uint>.Release(targetList);
		EndAction(success: true);
	}

	private int CountEntities(Entity[] entities, CombatActor selfActor)
	{
		EGameHostileMode hostileMode = GameConfigManager.GetCurModeConfigData(Context.AttachedEntityWorld).HostileMode;
		float sqrRadius = Radius.value * Radius.value;
		int num = 0;
		foreach (Entity entity in entities)
		{
			CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor != null)
			{
				TeamAttitude teamAttitude = TeamUtils.GetTeamAttitude(Context.AttachedEntityWorld, selfActor, combatActor, hostileMode);
				if (IsTargetTeam(teamAttitude) && InRange(combatActor, sqrRadius))
				{
					targetList.Add(entity.ID);
					num++;
				}
			}
		}
		return num;
	}

	private bool IsTargetTeam(TeamAttitude attitude)
	{
		return Team switch
		{
			TeamType.Teammate => attitude == TeamAttitude.Friendly, 
			TeamType.Enemy => attitude == TeamAttitude.Hostile, 
			TeamType.Both => attitude == TeamAttitude.Friendly || attitude == TeamAttitude.Hostile, 
			_ => false, 
		};
	}

	private bool InRange(CombatActor actor, float sqrRadius)
	{
		if (RangeType == RangeType.Circle)
		{
			return math.lengthsq(actor.GetLogicPos() - Position.value.ToFloat3()) <= sqrRadius;
		}
		if (RangeType == RangeType.Rectangle)
		{
			float3 logicPos = actor.GetLogicPos();
			return IsPointInsideCube(logicPos.ToVector3());
		}
		return false;
	}

	private bool IsPointInsideCube(in Vector3 playerPos)
	{
		Vector3 vector = Quaternion.Inverse(QuaternionData.value) * (playerPos - Position.value);
		if (Mathf.Abs(vector.x / RectData.value.x) <= 0.5f && Mathf.Abs(vector.y / RectData.value.y) <= 0.5f)
		{
			return Mathf.Abs(vector.z / RectData.value.z) <= 0.5f;
		}
		return false;
	}

	private void GetNearestEntity(ref float3 pos)
	{
		float num = float.MaxValue;
		foreach (uint target in targetList)
		{
			CombatActor combatActor = Context.AttachedEntityWorld.GetEntity(target).GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor != null)
			{
				float3 logicPos = combatActor.GetLogicPos();
				float num2 = math.distance(logicPos, Position.value.ToFloat3());
				if (num2 < num)
				{
					num = num2;
					pos = logicPos;
				}
			}
		}
	}

	private void GetFarthestEntity(ref float3 pos)
	{
		float num = float.MinValue;
		foreach (uint target in targetList)
		{
			CombatActor combatActor = Context.AttachedEntityWorld.GetEntity(target).GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor != null)
			{
				float3 logicPos = combatActor.GetLogicPos();
				float num2 = math.distance(logicPos, Position.value.ToFloat3());
				if (num2 > num)
				{
					num = num2;
					pos = logicPos;
				}
			}
		}
	}
}
