using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class ActivationCommanderClip : PlayableAsset, ITimelineClipAsset
{
	[Header("男性指挥官")]
	public ExposedReference<GameObject> MaleObject;

	[Header("女性指挥官")]
	public ExposedReference<GameObject> FeMaleObject;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<ALNGANPIDNG> scriptPlayable = ScriptPlayable<ALNGANPIDNG>.Create(AGPJGJBJACB);
		ALNGANPIDNG behaviour = scriptPlayable.GetBehaviour();
		behaviour.KJKNJOMJOOA = MaleObject.Resolve(AGPJGJBJACB.GetResolver());
		behaviour.HGHGNECHHIC = FeMaleObject.Resolve(AGPJGJBJACB.GetResolver());
		return scriptPlayable;
	}

	public ActivationCommanderClip()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
