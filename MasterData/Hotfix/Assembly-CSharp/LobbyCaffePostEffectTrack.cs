using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[MenuCategory("大休息室")]
[TrackClipType(typeof(LobbyCaffePostEffectAsset))]
[DisplayName("后处理轨道")]
public class LobbyCaffePostEffectTrack : TrackAsset
{
	protected sealed override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		LobbyCaffePostEffectAsset lobbyCaffePostEffectAsset = LPGLJLFKGKP.asset as LobbyCaffePostEffectAsset;
		if (lobbyCaffePostEffectAsset != null)
		{
			lobbyCaffePostEffectAsset.Duration = (float)LPGLJLFKGKP.duration;
		}
		return base.CreatePlayable(AGPJGJBJACB, LLJMDMEOLKJ, LPGLJLFKGKP);
	}
}
