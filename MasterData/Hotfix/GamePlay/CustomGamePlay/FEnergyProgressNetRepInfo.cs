using CSnap.Math;

namespace CustomGamePlay;

public struct FEnergyProgressNetRepInfo
{
	public EnergyProgressType ProgressType;

	public float CurrentValue;

	public float TriggerValue;

	public float MaxValue;

	public float MinValue;

	public int DataID;

	public uint ProgressStateType;

	public bool ForceDownSnapNetSync;

	public bool IsValueEqual(ref FEnergyProgressNetRepInfo repInfo)
	{
		if (ProgressType != repInfo.ProgressType)
		{
			return false;
		}
		if (math.abs(CurrentValue - repInfo.CurrentValue) >= 0.0001f)
		{
			return false;
		}
		if (math.abs(TriggerValue - repInfo.TriggerValue) >= 0.0001f)
		{
			return false;
		}
		if (math.abs(MaxValue - repInfo.MaxValue) >= 0.0001f)
		{
			return false;
		}
		if (math.abs(MinValue - repInfo.MinValue) >= 0.0001f)
		{
			return false;
		}
		return true;
	}
}
