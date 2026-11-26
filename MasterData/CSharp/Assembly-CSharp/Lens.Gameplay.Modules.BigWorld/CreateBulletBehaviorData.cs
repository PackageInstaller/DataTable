using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public class CreateBulletBehaviorData : SkillBehaviorData
{
	public List<string> shootNames;

	public List<int> shootTemplateIds;

	public List<BulletShootDataConfig> bulletShootDataConfigs;

	public int damageEffectId;

	public override Type runtimeType => typeof(CreateBulletBehavior);

	public override bool runOnRemote => false;
}
