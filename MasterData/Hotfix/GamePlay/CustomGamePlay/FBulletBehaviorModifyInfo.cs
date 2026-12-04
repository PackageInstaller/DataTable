using System.Collections.Generic;

namespace CustomGamePlay;

public struct FBulletBehaviorModifyInfo
{
	public int SkillID;

	public float ApplyRate;

	public int ApplyTimes;

	public int BehaviorGroupID;

	public EBehaviorGroupModifyType ModifyType;

	public List<int> ModifyBulletTags;
}
