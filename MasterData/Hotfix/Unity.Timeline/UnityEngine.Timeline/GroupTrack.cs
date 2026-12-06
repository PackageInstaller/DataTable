using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
[TrackClipType(typeof(TrackAsset))]
[SupportsChildTracks(null, int.MaxValue)]
[ExcludeFromPreset]
public class GroupTrack : TrackAsset
{
	public unsafe override IEnumerable<PlayableBinding> outputs
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and F4
			if ((float)/*Error near IL_0004: Stack underflow*/ < ((float[])/*Error near IL_0002: Stack underflow*/)[*(double*)(nint)/*Error near IL_0001: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	internal override bool CanCompileClips()
	{
		return false;
	}

	public GroupTrack()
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
