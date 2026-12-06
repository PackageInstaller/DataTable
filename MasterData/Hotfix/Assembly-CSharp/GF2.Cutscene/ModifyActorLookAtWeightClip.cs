using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class ModifyActorLookAtWeightClip : PlayableAsset, ITimelineClipAsset
{
	public int ActorId;

	[Range(0f, 1f)]
	public float bodyWeight = 0.5f;

	[Range(0f, 1f)]
	public float headWeight = 0.5f;

	[Range(0f, 1f)]
	public float eyesWeight = 1f;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		MFDLBMOFOBA template = new MFDLBMOFOBA
		{
			NHGCACJKGEC = ActorId,
			DOKPCPNAOMK = bodyWeight,
			ECCNIFIJJOA = headWeight,
			NKPIIHJIHNN = eyesWeight
		};
		return ScriptPlayable<MFDLBMOFOBA>.Create(AGPJGJBJACB, template);
	}
}
