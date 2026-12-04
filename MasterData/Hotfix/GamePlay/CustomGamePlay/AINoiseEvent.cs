using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public struct AINoiseEvent
{
	public float3 NoiseLocation;

	public float Loudness;

	public float MaxRange;

	public uint InstigatorEntityId;

	public uint ReportEntityId;

	public string OptionalTag;

	public bool forceIgnoreHearRange;

	public int flags;

	public GenericTeamId ReportTeamId;

	public GenericTeamId InstigatorTeamId;

	public float AddDelay;

	public AINoiseEvent(World world, uint instigatorEntityId, uint reportEntityId, float3 inNoiseLocation, float inLoudNess = 1f, float inMaxRange = 0f, bool inForceIgnoreHearRange = false, string inOptionalTag = "", int hearFlags = 0, float addDelay = 0f)
	{
		InstigatorEntityId = instigatorEntityId;
		NoiseLocation = inNoiseLocation;
		Loudness = inLoudNess;
		MaxRange = inMaxRange;
		OptionalTag = inOptionalTag;
		ReportTeamId = TeamUtils.GetGenericTeamId(world, reportEntityId);
		InstigatorTeamId = TeamUtils.GetGenericTeamId(world, instigatorEntityId);
		ReportEntityId = reportEntityId;
		forceIgnoreHearRange = inForceIgnoreHearRange;
		flags = hearFlags;
		AddDelay = addDelay;
		PostCompileData();
	}

	private void PostCompileData()
	{
	}
}
