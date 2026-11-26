using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class HideTargetBehaviorData : SkillBehaviorData
{
	public enum HideTargetType
	{
		None = 0,
		Terrain = 2,
		MainHero = 4,
		Hero = 8,
		MainFormation = 0x10,
		Formation = 0x20,
		Enemy = 0x40,
		SkillTarget = 0x80
	}

	public HideTargetType hideTargets;

	public override Type runtimeType => typeof(HideTargetBehavior);

	public override bool runOnRemote => false;
}
