using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

public class InstantiateGradeEffectClip : PlayableAsset, ITimelineClipAsset, CKOMNBDOMGO
{
	[SerializeField]
	private uint mGunGrade;

	[SerializeField]
	private GradeEffectConfig mGradeEffectConfig;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public void APMOJDEBEGB(JGGEDAGNJIA OODGHJHLMFL)
	{
		mGunGrade = OODGHJHLMFL.GEHDGIPELJC;
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		InstantiateGradeEffectBehaviour template = new InstantiateGradeEffectBehaviour
		{
			GunGrade = mGunGrade,
			GradeEffectConfig = mGradeEffectConfig
		};
		return ScriptPlayable<InstantiateGradeEffectBehaviour>.Create(AGPJGJBJACB, template);
	}

	public InstantiateGradeEffectClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
