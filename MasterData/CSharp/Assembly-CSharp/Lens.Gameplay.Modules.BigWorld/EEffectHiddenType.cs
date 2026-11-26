using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EEffectHiddenType
{
	None = 0,
	KiBoCatch = 1,
	ModelHidden = 2,
	BackGround = 4,
	SkillHidden = 8,
	EffectFxVisibleHidden = 0x10,
	EffectFxExceptTimelineHidden = 0x20,
	PetControlHidden = 0x40,
	AllHidden = 0x80
}
