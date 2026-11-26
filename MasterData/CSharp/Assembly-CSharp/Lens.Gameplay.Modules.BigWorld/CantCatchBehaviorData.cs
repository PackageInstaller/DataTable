using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CantCatchBehaviorData : SkillBehaviorData
{
	public bool isCanCatch;

	public override Type runtimeType => typeof(CantCatchBehavior);

	public override bool runOnRemote => false;
}
