using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.ECS;

[DisplayName("DarKovTimeline轨道")]
[MenuCategory("DarKovTimeline")]
[TrackClipType(typeof(ESPlayableAssetBase))]
public class ESTimeline : TrackAsset
{
	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		if (LPGLJLFKGKP.asset is ESPlayableAssetBase eSPlayableAssetBase)
		{
			LPGLJLFKGKP.displayName = eSPlayableAssetBase.displayName;
		}
		base.OnCreateClip(LPGLJLFKGKP);
	}
}
