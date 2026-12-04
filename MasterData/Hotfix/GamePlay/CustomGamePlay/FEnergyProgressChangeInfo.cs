using System;

namespace CustomGamePlay;

[Serializable]
public struct FEnergyProgressChangeInfo
{
	public int ConfigId;

	public float Percent;

	public int CurrentTriggerCount;
}
