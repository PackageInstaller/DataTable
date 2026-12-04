using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class NukeDefuseGameModeComponent : BaseComponent
{
	public VersionList<int> PasswordResults = new VersionList<int>();

	[DontSerialize]
	public Dictionary<uint, int> PasswordBoxEntityReward = new Dictionary<uint, int>();

	[DontSerialize]
	public Dictionary<uint, List<PasswordCollection>> TeamPasswordCollectionInfo = new Dictionary<uint, List<PasswordCollection>>();

	public float redZoneRadius;

	public float yellowZoneRadius;

	public float blueZoneRadius;

	public float redZoneExpansionRate;

	public float redZoneDamagePerSeconds;

	public float yellowZoneExpansionRate;

	public float yellowZoneDamagePerSeconds;

	public float blueZoneExpansionRate;

	public float blueZoneDamagePerSeconds;

	[DontSerialize]
	public float redZoneResultRadius;

	[DontSerialize]
	public float yellowZoneResultRadius;

	[DontSerialize]
	public float blueZoneResultRadius;

	public uint StartFrame;

	public uint FinishFrame;

	public float3 RedCenterPos = float3.zero;

	public float3 YellowCenterPos = float3.zero;

	public float3 BlueCenterPos = float3.zero;

	public override void OnReset()
	{
		StartFrame = 0u;
		FinishFrame = 0u;
		redZoneExpansionRate = 0f;
		redZoneDamagePerSeconds = 0f;
		yellowZoneExpansionRate = 0f;
		yellowZoneDamagePerSeconds = 0f;
		blueZoneExpansionRate = 0f;
		blueZoneDamagePerSeconds = 0f;
		redZoneResultRadius = 0f;
		yellowZoneResultRadius = 0f;
		blueZoneResultRadius = 0f;
		redZoneRadius = 0f;
		yellowZoneRadius = 0f;
		blueZoneRadius = 0f;
		RedCenterPos = float3.zero;
		YellowCenterPos = float3.zero;
		BlueCenterPos = float3.zero;
		PasswordBoxEntityReward.Clear();
		PasswordResults.Clear();
		TeamPasswordCollectionInfo.Clear();
	}
}
