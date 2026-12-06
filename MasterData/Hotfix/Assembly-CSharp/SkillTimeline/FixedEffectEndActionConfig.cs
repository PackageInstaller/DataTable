using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public class FixedEffectEndActionConfig
{
	public bool InitAtStart;

	public BuffTierCondition BuffTierCondition;

	public FixedEffectConfig Config;

	[Min(0f)]
	public int DurationFrames = 60;
}
