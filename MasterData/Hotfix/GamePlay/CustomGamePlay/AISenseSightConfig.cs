using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class AISenseSightConfig : AISenseConfig
{
	public float SightRadius;

	public float LoseSightRadius;

	public float PointOfViewBackwardOffset;

	public float NearClippingRadius;

	public float PeripheralVisionAngleDegrees;

	public float AutoSuccessRangeFromLastSeenLocation;

	public float CloseSightRadius;

	[Tooltip("忽视地形碰撞")]
	public bool IgnoreTerrain;

	public AISenseSightConfig()
	{
		SourceType = PerceptionSourceType.kSenseSight;
		AISenseClass = typeof(AISenseSight);
		AutoSuccessRangeFromLastSeenLocation = 0f;
		LoseSightRadius = 20f;
		NearClippingRadius = 0.1f;
		PeripheralVisionAngleDegrees = 45f;
		PointOfViewBackwardOffset = 0f;
		SightRadius = 15f;
		CloseSightRadius = 5f;
		DetectionByAffiliation = new AISenseAffiliationFilter
		{
			DetectedEnemies = 1
		};
	}

	public override bool CloneTo(AISenseConfig to)
	{
		base.CloneTo(to);
		AISenseSightConfig aISenseSightConfig = (AISenseSightConfig)to;
		if (!aISenseSightConfig.SightRadius.Equals(SightRadius))
		{
			aISenseSightConfig.SightRadius = SightRadius;
			aISenseSightConfig.DigestPropertyDirty = true;
		}
		if (!aISenseSightConfig.CloseSightRadius.Equals(CloseSightRadius))
		{
			aISenseSightConfig.CloseSightRadius = CloseSightRadius;
			aISenseSightConfig.DigestPropertyDirty = true;
		}
		if (!aISenseSightConfig.NearClippingRadius.Equals(NearClippingRadius))
		{
			aISenseSightConfig.DigestPropertyDirty = true;
			aISenseSightConfig.NearClippingRadius = NearClippingRadius;
		}
		if (!aISenseSightConfig.LoseSightRadius.Equals(LoseSightRadius))
		{
			aISenseSightConfig.DigestPropertyDirty = true;
			aISenseSightConfig.LoseSightRadius = LoseSightRadius;
		}
		if (!aISenseSightConfig.PointOfViewBackwardOffset.Equals(PointOfViewBackwardOffset))
		{
			aISenseSightConfig.DigestPropertyDirty = true;
			aISenseSightConfig.PointOfViewBackwardOffset = PointOfViewBackwardOffset;
		}
		if (!aISenseSightConfig.PeripheralVisionAngleDegrees.Equals(PeripheralVisionAngleDegrees))
		{
			aISenseSightConfig.PeripheralVisionAngleDegrees = PeripheralVisionAngleDegrees;
			aISenseSightConfig.DigestPropertyDirty = true;
		}
		if (!aISenseSightConfig.AutoSuccessRangeFromLastSeenLocation.Equals(AutoSuccessRangeFromLastSeenLocation))
		{
			aISenseSightConfig.DigestPropertyDirty = true;
			aISenseSightConfig.AutoSuccessRangeFromLastSeenLocation = AutoSuccessRangeFromLastSeenLocation;
		}
		aISenseSightConfig.IgnoreTerrain = IgnoreTerrain;
		return aISenseSightConfig.DigestPropertyDirty;
	}
}
