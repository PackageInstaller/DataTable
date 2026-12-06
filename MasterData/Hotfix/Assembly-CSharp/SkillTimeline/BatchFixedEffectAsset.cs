using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

public class BatchFixedEffectAsset : FixedEffectAsset, GGKONDPPILA
{
	public BatchFixedEffectConfig BatchConfig;

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<IMHOKKHMNDD>.Create(AGPJGJBJACB);
	}

	public override double IFLHMKCLFLB(double GAOCHIINDPA)
	{
		return BatchConfig.IFLHMKCLFLB(GAOCHIINDPA);
	}
}
