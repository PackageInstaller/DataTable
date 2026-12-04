using CSnap.Math;

namespace CustomGamePlay;

public struct AOEFromParams
{
	public AOECreateFromType CreateFromType;

	public AOECreateType CreateType;

	public int AOEId;

	public uint CasterId;

	public uint OwnerId;

	public uint ReferId;

	public BDSource BDSource;

	public float3 spawnPosition;

	public quaternion spawnRotation;

	public float3 forwardVector;

	public int DebugIntParams1;

	public int DebugIntParams2;

	public string DebugStrParams1;

	public string DebugStrParams2;

	public FAoeDynSpawnParameter dynParams;

	public override string ToString()
	{
		return $"[AOEFromParams]: [AOEId:{AOEId}] | [CreateType:{CreateType}] | [AOECreateFromType:{CreateFromType}]  | [CasterId:{CasterId}] | [OwnerId:{OwnerId}] | [SourceBDId:{BDSource.BDSourceId}]  --|--  [DebugStrParams1:{DebugStrParams1}] | [DebugStrParams2:{DebugStrParams2} | [DebugIntParams1:{DebugIntParams1}] | [DebugIntParams2:{DebugIntParams2}] ]";
	}

	public void OnReset()
	{
		CreateFromType = AOECreateFromType.Undefind;
		CreateType = AOECreateType.Normal;
		AOEId = 0;
		CasterId = 0u;
		OwnerId = 0u;
		ReferId = 0u;
		BDSource = default;
		spawnPosition = float3.zero;
		spawnRotation = quaternion.identity;
		forwardVector = float3.zero;
		dynParams = default;
		DebugIntParams1 = 0;
		DebugIntParams2 = 0;
		DebugStrParams1 = string.Empty;
		DebugStrParams2 = string.Empty;
	}
}
