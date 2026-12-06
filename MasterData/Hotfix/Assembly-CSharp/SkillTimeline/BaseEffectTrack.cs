using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
public class BaseEffectTrack : TrackAsset
{
	protected override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		TimerRootAssets timerRootAssets = (TimerRootAssets)LPGLJLFKGKP.asset;
		timerRootAssets.Track = this;
		timerRootAssets.Clip = LPGLJLFKGKP;
		return base.CreatePlayable(AGPJGJBJACB, LLJMDMEOLKJ, LPGLJLFKGKP);
	}

	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		LPGLJLFKGKP.duration = 1.0;
	}
}
