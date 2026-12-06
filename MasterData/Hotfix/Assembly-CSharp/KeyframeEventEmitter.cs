using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(PlayableDirector))]
public class KeyframeEventEmitter : MonoBehaviour, INotificationReceiver
{
	private PlayableDirector DGHDEHALJAN;

	private TimelineAsset KGBALHALDGA;

	public event Action<string> BJMHHKALLOJ;

	public event Action<PlayableDirector, string> JFMLFAJCIFG;

	private void FFBAEFNLLDE(TimelineAsset OKNBAOEBDKL)
	{
		MarkerTrack markerTrack = OKNBAOEBDKL.markerTrack;
		if (!(markerTrack != null))
		{
			return;
		}
		List<KeyframeEvent> list = new List<KeyframeEvent>();
		foreach (IMarker marker in markerTrack.GetMarkers())
		{
			if (marker is KeyframeEvent item)
			{
				list.Add(item);
			}
		}
		foreach (KeyframeEvent item2 in list)
		{
			markerTrack.DeleteMarker(item2);
		}
	}

	public static void OFIEPGNICCF(PlayableDirector GJLMNAGABCP, double LMPKNNDBFFF, string FCMKJABEDAA = null)
	{
		if (!(GJLMNAGABCP == null))
		{
			TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
			if (!(timelineAsset == null))
			{
				timelineAsset.markerTrack.CreateMarker<KeyframeDynamicEvent>(LMPKNNDBFFF).content = FCMKJABEDAA;
				GJLMNAGABCP.RebuildGraph();
			}
		}
	}

	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		if (BOAMMIIAFCI is KeyframeEvent keyframeEvent)
		{
			if (BJMHHKALLOJ != null)
			{
				BJMHHKALLOJ(keyframeEvent.content);
			}
		}
		else if (BOAMMIIAFCI is KeyframeDynamicEvent keyframeDynamicEvent && JFMLFAJCIFG != null)
		{
			JFMLFAJCIFG(DGHDEHALJAN, keyframeDynamicEvent.content);
		}
	}

	private void Awake()
	{
		DGHDEHALJAN = GetComponent<PlayableDirector>();
		if (DGHDEHALJAN == null)
		{
			return;
		}
		KGBALHALDGA = DGHDEHALJAN.playableAsset as TimelineAsset;
		if (!(KGBALHALDGA != null))
		{
			return;
		}
		FFBAEFNLLDE(KGBALHALDGA);
		MarkerTrack markerTrack = KGBALHALDGA.markerTrack;
		if (markerTrack == null)
		{
			KGBALHALDGA.CreateMarkerTrack();
			markerTrack = KGBALHALDGA.markerTrack;
		}
		List<KeyframeMarker> list = new List<KeyframeMarker>();
		foreach (PlayableBinding output in KGBALHALDGA.outputs)
		{
			if (!(output.sourceObject != null) || !(output.sourceObject is TrackAsset trackAsset))
			{
				continue;
			}
			foreach (IMarker marker in trackAsset.GetMarkers())
			{
				if (marker is KeyframeMarker item)
				{
					list.Add(item);
				}
			}
		}
		foreach (IMarker marker2 in markerTrack.GetMarkers())
		{
			if (marker2 is KeyframeMarker item2)
			{
				list.Add(item2);
			}
		}
		foreach (KeyframeMarker item3 in list)
		{
			markerTrack.CreateMarker<KeyframeEvent>(item3.time).content = item3.content;
		}
		DGHDEHALJAN.RebuildGraph();
	}

	private void OnDestroy()
	{
		if (KGBALHALDGA != null)
		{
			FFBAEFNLLDE(KGBALHALDGA);
			OLNPJMJKKHG(KGBALHALDGA);
		}
	}

	private void OLNPJMJKKHG(TimelineAsset OKNBAOEBDKL)
	{
		MarkerTrack markerTrack = OKNBAOEBDKL.markerTrack;
		if (!(markerTrack != null))
		{
			return;
		}
		List<KeyframeDynamicEvent> list = new List<KeyframeDynamicEvent>();
		foreach (IMarker marker in markerTrack.GetMarkers())
		{
			if (marker is KeyframeDynamicEvent item)
			{
				list.Add(item);
			}
		}
		foreach (KeyframeDynamicEvent item2 in list)
		{
			markerTrack.DeleteMarker(item2);
		}
	}

	public static void LDBPIOJEBJH(PlayableDirector GJLMNAGABCP)
	{
		if (GJLMNAGABCP == null)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		MarkerTrack markerTrack = timelineAsset.markerTrack;
		if (!(markerTrack != null))
		{
			return;
		}
		List<KeyframeDynamicEvent> list = new List<KeyframeDynamicEvent>();
		foreach (IMarker marker in markerTrack.GetMarkers())
		{
			if (marker is KeyframeDynamicEvent item)
			{
				list.Add(item);
			}
		}
		foreach (KeyframeDynamicEvent item2 in list)
		{
			markerTrack.DeleteMarker(item2);
		}
	}

	public KeyframeEventEmitter()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
