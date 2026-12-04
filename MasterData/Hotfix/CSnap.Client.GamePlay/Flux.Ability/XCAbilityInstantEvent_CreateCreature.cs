using System;
using CustomGamePlay;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineCreateCreatureEvent))]
public class XCAbilityInstantEvent_CreateCreature : XCAbilityInstantEvent
{
	public AbilityCreateCreatureParam param;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityCreateCreatureEvent fAbilityCreateCreatureEvent = fae as FAbilityCreateCreatureEvent;
		param.CreatureType = fAbilityCreateCreatureEvent.CreatureType;
		param.SpawnPositionType = fAbilityCreateCreatureEvent.SpawnPositionType;
		param.SpawnRotationType = fAbilityCreateCreatureEvent.SpawnRotationType;
		param.TargetPositionType = fAbilityCreateCreatureEvent.TargetPositionType;
		param.FirePointName = fAbilityCreateCreatureEvent.FirePointName;
		param.StartLocation = fAbilityCreateCreatureEvent.Location;
		param.TargetLocation = fAbilityCreateCreatureEvent.TargetLocation;
		param.StartRotationEuler = fAbilityCreateCreatureEvent.Rotation;
		param.TargetRotationEuler = fAbilityCreateCreatureEvent.TargetRotationEuler;
		param.Scale = fAbilityCreateCreatureEvent.Scale;
		param.BulletTypeId = fAbilityCreateCreatureEvent.BulletTypeId;
		param.AngleOffset = fAbilityCreateCreatureEvent.AngleOffset;
		param.OverridePitch = fAbilityCreateCreatureEvent.OverridePitch;
		param.UseProjectile = fAbilityCreateCreatureEvent.UseProjectile;
		param.ProjectilePitchAngle = fAbilityCreateCreatureEvent.ProjectilePitchAngle;
		param.ProjectileGravity = fAbilityCreateCreatureEvent.ProjectileGravity;
		param.AOEId = fAbilityCreateCreatureEvent.AOEId;
		param.MonsterInstanceId = fAbilityCreateCreatureEvent.MonsterInstanceId;
		param.PatrolSplineIndex = fAbilityCreateCreatureEvent.PatrolSplineIndex;
		param.DerivedCombat = fAbilityCreateCreatureEvent.DerivedCombat;
		param.SpawnPointDistributionId = fAbilityCreateCreatureEvent.PointDistributionId;
		param.TargetPointDistributionId = fAbilityCreateCreatureEvent.TargetPointDistributionId;
		param.SummonedInstanceId = fAbilityCreateCreatureEvent.SummonedInstanceId;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineCreateCreatureEvent
		{
			ExecuteFrame = Start,
			param = param
		};
	}
}
