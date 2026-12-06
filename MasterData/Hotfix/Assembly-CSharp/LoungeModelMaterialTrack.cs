using System;
using UnityEngine;
using UnityEngine.Timeline;

[Serializable]
[TrackBindingType(typeof(Material))]
[MenuCategory("小休息室")]
[TrackClipType(typeof(LoungeModelMaterialAsset))]
public class LoungeModelMaterialTrack : PlayableTrack
{
	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		LPGLJLFKGKP.displayName = "Face Material";
	}

	public LoungeModelMaterialTrack()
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
