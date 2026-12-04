using System;
using CSnap.Math;

namespace CustomGamePlay;

public struct AISightDigestedProperties(AISenseSightConfig sightSenseConfig)
{
	public readonly float PeripheralVisionAngleCos = math.cos(math.clamp(math.radians(sightSenseConfig.PeripheralVisionAngleDegrees / 2f), 0f, MathF.PI));

	public readonly float SightRadiusSq = sightSenseConfig.SightRadius * sightSenseConfig.SightRadius;

	public readonly float AutoSuccessRangeSqFromLastSeenLocation = ((math.abs(sightSenseConfig.AutoSuccessRangeFromLastSeenLocation - -1f) < 1E-05f) ? (-1f) : (sightSenseConfig.AutoSuccessRangeFromLastSeenLocation * sightSenseConfig.AutoSuccessRangeFromLastSeenLocation));

	public readonly float LoseSightRadiusSq = sightSenseConfig.LoseSightRadius * sightSenseConfig.LoseSightRadius;

	public readonly float PointOfViewBackwardOffset = sightSenseConfig.PointOfViewBackwardOffset;

	public readonly float NearClippingRadiusSq = sightSenseConfig.NearClippingRadius * sightSenseConfig.NearClippingRadius;

	public readonly int AffiliationFlags = sightSenseConfig.DetectionByAffiliation.GetAsFlags();

	public readonly float CloseSightRadius = sightSenseConfig.CloseSightRadius;
}
