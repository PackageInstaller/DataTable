using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public static class AISenseUtility
{
	public static void ReportDamageEvent(World world, ApplyDamageInfo damageInfo, bool inInCrosshair = false, float threatValue = 0f, string optionalTag = "")
	{
		AISenseDamage.ReportDamageEvent(world, damageInfo, inInCrosshair, threatValue, optionalTag);
	}

	public static void ReportNoiseEvent(World world, uint instigatorEntityId, float3 inNoiseLocation, uint reportEntityId = 0u, float inLoudness = 1f, float inMaxRange = 0f, bool forceIgnoreHearRange = false, string inOptionalTag = "", int hearFlags = 0, float addDelay = 0f)
	{
		AISenseHearing.ReportNoiseEvent(world, instigatorEntityId, inNoiseLocation, reportEntityId, inLoudness, inMaxRange, forceIgnoreHearRange, inOptionalTag, hearFlags, addDelay);
	}
}
