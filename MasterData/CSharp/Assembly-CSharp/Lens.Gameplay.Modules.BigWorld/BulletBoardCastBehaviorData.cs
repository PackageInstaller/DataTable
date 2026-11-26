using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BulletBoardCastBehaviorData : SkillBehaviorData
{
	public int bulletCastType;

	public override Type runtimeType => typeof(BulletBoardCastBehavior);

	public override bool runOnRemote => false;
}
