using System;

namespace UnityEngine.Timeline;

[Serializable]
public class PlayableTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		if (clip.asset != null)
		{
			clip.displayName = clip.asset.GetType().Name;
		}
	}

	public PlayableTrack()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((int)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
