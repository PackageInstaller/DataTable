using UnityEngine;

namespace CustomGamePlay;

public struct DirectionGuideSpawnData
{
	public uint Index;

	public int NavigationId;

	public EDirectionGuideLevelType LevelType;

	public EDirectionGuideTargetType NavigationType;

	public uint SourceId;

	public long SubSourceId;

	public uint TargetEntityId;

	public Vector3 ForceTargetPos;

	public Vector3 TargetShift;

	public string TargetEventName;

	public GameTagEnumExtend TargetEntityTag;
}
