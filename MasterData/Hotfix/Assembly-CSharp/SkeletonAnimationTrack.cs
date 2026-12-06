using Spine.Unity;
using UnityEngine.Timeline;

[TrackClipType(typeof(SkeletonAnimationAsset))]
[TrackBindingType(typeof(SkeletonAnimation))]
public class SkeletonAnimationTrack : PlayableTrack
{
	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		LPGLJLFKGKP.displayName = "SkeletonAnimation";
	}

	public SkeletonAnimationTrack()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(short)checked((ulong)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
