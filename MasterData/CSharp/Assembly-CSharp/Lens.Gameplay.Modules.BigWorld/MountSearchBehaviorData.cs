using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MountSearchBehaviorData : SkillBehaviorData
{
	public ESearchTargetType searchTargetType = ESearchTargetType.All;

	public ESearchTargetInfoType searchTargetInfoType;

	public int searchCount;

	public ESearchType searchType;

	public int searchRange;

	public int searchLastTime;

	public override Type runtimeType => typeof(MountSearchBehavior);

	public override bool runOnRemote => false;
}
