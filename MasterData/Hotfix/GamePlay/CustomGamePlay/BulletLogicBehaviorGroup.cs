using System.Collections.Generic;

namespace CustomGamePlay;

public class BulletLogicBehaviorGroup
{
	public Dictionary<EBulletBehaviorType, List<BulletBehaviorBase>> BulletBehaviorGroupDic = new Dictionary<EBulletBehaviorType, List<BulletBehaviorBase>>();
}
