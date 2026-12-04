using CSnap.Math;

namespace CustomGamePlay;

public interface IAIVisible
{
	bool CanBeSeenFrom(float3 observerLocation, out float3 outSeenLocation, ref int numberOfLoSChecksPerformed, out float outSightStrength, ref bool wasVisible)
	{
		outSeenLocation = float3.zero;
		outSightStrength = 0f;
		return false;
	}
}
