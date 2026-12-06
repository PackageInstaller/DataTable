using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class EnableLightClip : PlayableAsset, ITimelineClipAsset
{
	public bool IsCameraParent = true;

	public Vector3 Euler;

	public Color Color = Color.white;

	public LightType LightType = LightType.Directional;

	public float LightIntensity = 1f;

	public LayerMask LayerMask;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		BKIGLFCDGAG template = new BKIGLFCDGAG
		{
			ENOMFDAKMEP = IsCameraParent,
			HNLAGKMMKHI = Euler,
			LFPLAOOIIHC = Color,
			CDAEABNNGCP = LightType,
			HCKPGECEOFK = LayerMask,
			FNGDOILAODK = LightIntensity
		};
		return ScriptPlayable<BKIGLFCDGAG>.Create(AGPJGJBJACB, template);
	}
}
