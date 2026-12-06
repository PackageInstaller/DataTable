using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

public class BatchMultiProjectileAsset : MultiProjectileAsset, GGKONDPPILA
{
	public BatchProjectileConfig BatchConfig;

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<LOMFGABMMDA>.Create(AGPJGJBJACB);
	}
}
