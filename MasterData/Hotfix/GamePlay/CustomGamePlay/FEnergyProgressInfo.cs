using System;

namespace CustomGamePlay;

[Serializable]
public struct FEnergyProgressInfo
{
	public uint targetId;

	public EnergyProgressType ProgressType;

	public float SyncChangeVal;

	public float SyncChangeVal2;

	public float SyncChangeVal3;
}
