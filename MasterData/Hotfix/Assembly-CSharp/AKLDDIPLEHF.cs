using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class AKLDDIPLEHF
{
	public AKLDDIPLEHF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static MEPLDHENFLK KDJNDCEFLKE(GameObject PJIBLJBPEAO, string HDMDHPJBBHP, string LJOKKHADJFE)
	{
		/*Error: Read out of bounds.*/;
	}

	public static void ICHNEEJOAPC<T>(PlayableDirector GJLMNAGABCP, T LDAMKCKCHFA) where T : JGGEDAGNJIA
	{
		if (GJLMNAGABCP == null || LDAMKCKCHFA == null)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		List<TimelineClip> list = new List<TimelineClip>();
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			IDBAJKCEPEI(rootTrack, list);
		}
		foreach (TimelineClip item in list)
		{
			if (item.asset is CKOMNBDOMGO cKOMNBDOMGO)
			{
				cKOMNBDOMGO.APMOJDEBEGB(LDAMKCKCHFA);
			}
		}
	}

	private static void IDBAJKCEPEI(TrackAsset ELNHEKLHDIE, List<TimelineClip> ANLACFKGLCI)
	{
		if (ELNHEKLHDIE == null)
		{
			return;
		}
		foreach (TimelineClip clip in ELNHEKLHDIE.GetClips())
		{
			ANLACFKGLCI.Add(clip);
		}
		foreach (TrackAsset childTrack in ELNHEKLHDIE.GetChildTracks())
		{
			IDBAJKCEPEI(childTrack, ANLACFKGLCI);
		}
	}
}
