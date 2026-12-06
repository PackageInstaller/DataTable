using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace DarkSpace;

[MenuCategory("暗区技能系统")]
[TrackClipType(typeof(DzPlayableAssetBase))]
[DisplayName("技能轨道")]
public class DzBaseTrackAsset : TrackAsset
{
	protected sealed override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: ldloc 127 (out-of-bounds)*/;
		/*Error near IL_0006: Read out of bounds.*/;
	}

	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		DzPlayableAssetBase dzPlayableAssetBase = LPGLJLFKGKP.asset as DzPlayableAssetBase;
		if (dzPlayableAssetBase != null)
		{
			LPGLJLFKGKP.displayName = dzPlayableAssetBase.ClipName;
			dzPlayableAssetBase.StartTime = (float)LPGLJLFKGKP.start;
			dzPlayableAssetBase.Duration = (float)LPGLJLFKGKP.duration;
		}
	}
}
