using CustomGamePlay;
using Flux.AbilityTrack;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/Create Creature", typeof(FAbilityCreateCreatureTrack))]
public class FAbilityCreateCreatureEvent : FAbilityInstantEvent
{
	[Header("参数")]
	public ECreatureType CreatureType;

	public ESpawnPositionType SpawnPositionType;

	public ESpawnRotationType SpawnRotationType;

	public ETargetPositionType TargetPositionType;

	public string FirePointName = string.Empty;

	public Vector3 Location = Vector3.zero;

	public Vector3 TargetLocation = Vector3.zero;

	public Vector3 Rotation = Vector3.zero;

	public Vector3 TargetRotationEuler = Vector3.zero;

	public Vector3 Scale = Vector3.one;

	[Header("子弹")]
	public int BulletTypeId;

	public float AngleOffset;

	public float OverridePitch;

	public bool UseProjectile;

	public float ProjectilePitchAngle;

	public float ProjectileGravity = 9.81f;

	[Header("AOE")]
	public int AOEId;

	[Header("怪物")]
	public int MonsterInstanceId;

	public int PatrolSplineIndex = -1;

	public bool DerivedCombat;

	[Header("Point Distribution")]
	public int PointDistributionId;

	public int TargetPointDistributionId;

	[Header("Summoned")]
	public int SummonedInstanceId;

	public override string Text
	{
		get
		{
			if (BulletTypeId != 0)
			{
				return "子弹 " + BulletTypeId;
			}
			if (AOEId != 0)
			{
				return "AOE " + AOEId;
			}
			if (MonsterInstanceId != 0)
			{
				return "怪物 " + MonsterInstanceId;
			}
			if (PointDistributionId != 0)
			{
				return "点分布 " + PointDistributionId;
			}
			if (SummonedInstanceId != 0)
			{
				return "召唤物 " + SummonedInstanceId;
			}
			return string.Empty;
		}
		set
		{
		}
	}

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		AbilityCreateCreatureParam param = new AbilityCreateCreatureParam
		{
			CreatureType = CreatureType,
			SpawnPositionType = SpawnPositionType,
			SpawnRotationType = SpawnRotationType,
			TargetPositionType = TargetPositionType,
			FirePointName = FirePointName,
			StartLocation = Location,
			TargetLocation = TargetLocation,
			StartRotationEuler = Rotation,
			TargetRotationEuler = TargetRotationEuler,
			Scale = Scale,
			BulletTypeId = BulletTypeId,
			AngleOffset = AngleOffset,
			OverridePitch = OverridePitch,
			UseProjectile = UseProjectile,
			ProjectilePitchAngle = ProjectilePitchAngle,
			ProjectileGravity = ProjectileGravity,
			AOEId = AOEId,
			MonsterInstanceId = MonsterInstanceId,
			PatrolSplineIndex = PatrolSplineIndex,
			DerivedCombat = DerivedCombat,
			SpawnPointDistributionId = PointDistributionId,
			TargetPointDistributionId = TargetPointDistributionId,
			SummonedInstanceId = SummonedInstanceId
		};
		return new TimelineCreateCreatureEvent
		{
			ExecuteFrame = Start,
			param = param
		};
	}
}
