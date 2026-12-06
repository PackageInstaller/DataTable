using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

public abstract class DarKovCutsceneTrackBase : TrackAsset
{
	public abstract string TrackKey { get; }

	public virtual int CastId
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		DarKovCutsceneClipBase darKovCutsceneClipBase = LPGLJLFKGKP.asset as DarKovCutsceneClipBase;
		if (darKovCutsceneClipBase != null)
		{
			LPGLJLFKGKP.displayName = darKovCutsceneClipBase.DisplayTitle;
		}
	}
}
