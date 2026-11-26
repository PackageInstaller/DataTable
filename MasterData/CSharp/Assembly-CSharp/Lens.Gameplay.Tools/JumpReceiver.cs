using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class JumpReceiver : MonoBehaviour, INotificationReceiver
{
	[SerializeField]
	private PlayableDirector m_director;

	private void Awake()
	{
		if (!m_director)
		{
			m_director = GetComponent<PlayableDirector>();
		}
	}

	public List<DestinationMarker> GetJumpDestinations()
	{
		if (!m_director)
		{
			return null;
		}
		TimelineAsset timelineAsset = m_director.playableAsset as TimelineAsset;
		if (!timelineAsset)
		{
			return null;
		}
		MarkerTrack markerTrack = timelineAsset.markerTrack;
		if (!markerTrack)
		{
			return null;
		}
		IEnumerable<IMarker> markers = markerTrack.GetMarkers();
		if (markers == null)
		{
			return null;
		}
		return markers.OfType<DestinationMarker>().ToList();
	}

	public void OnNotify(Playable origin, INotification notification, object context)
	{
		JumpMarker jumpMarker = notification as JumpMarker;
		if (!(jumpMarker == null))
		{
			DestinationMarker destinationMarker = jumpMarker.destinationMarker;
			if (destinationMarker != null && destinationMarker.active)
			{
				origin.GetGraph().GetRootPlayable(0).SetTime(destinationMarker.time);
			}
		}
	}
}
