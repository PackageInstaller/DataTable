using System;
using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MountControlBehaviorData : SkillBehaviorData
{
	public List<WorldMapPlayerMountStatusType> mountStatus = new List<WorldMapPlayerMountStatusType>();

	public override Type runtimeType => typeof(MountControlBehavior);

	public override bool runOnRemote => false;
}
