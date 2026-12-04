using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class MoveRoadTargetData : IResetable
{
	public int OriginalIndex;

	public int CurrentIndex;

	public EMoveRoadTargetType OriginalRoadTargetType;

	public EMoveRoadTargetType CurrentRoadTargetType;

	public float3 Position;

	public bool CheckOriginalRoadTargetType(EMoveRoadTargetType _checkType)
	{
		return _checkType == OriginalRoadTargetType;
	}

	public bool CheckCurrentRoadTargetType(EMoveRoadTargetType _checkType)
	{
		return _checkType == CurrentRoadTargetType;
	}

	public void Reset()
	{
		OriginalIndex = -1;
		CurrentIndex = -1;
		OriginalRoadTargetType = EMoveRoadTargetType.None;
		CurrentRoadTargetType = EMoveRoadTargetType.None;
	}
}
