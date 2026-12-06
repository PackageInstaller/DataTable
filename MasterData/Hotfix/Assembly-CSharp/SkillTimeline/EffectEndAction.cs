using System;

namespace SkillTimeline;

[Serializable]
public class EffectEndAction
{
	public GFHDLMHFPFG Type;

	public AnimationActionConfig Animation = new AnimationActionConfig();

	public FixedEffectEndActionConfig FixedEffect = new FixedEffectEndActionConfig();

	private bool IsAnimation => Type == GFHDLMHFPFG.Animation;

	private bool IsFixedEffect => Type == GFHDLMHFPFG.FixedEffect;
}
