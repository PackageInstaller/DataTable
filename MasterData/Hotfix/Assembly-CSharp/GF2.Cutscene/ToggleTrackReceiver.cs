using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

public class ToggleTrackReceiver : MonoBehaviour, INotificationReceiver
{
	private Dictionary<TrackAsset, Object> GNGFBFEFDFF = new Dictionary<TrackAsset, Object>();

	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		if (!(BOAMMIIAFCI is ToggleTrackMarker toggleTrackMarker))
		{
			return;
		}
		PlayableDirector component = GetComponent<PlayableDirector>();
		if (component == null)
		{
			return;
		}
		TimelineAsset timelineAsset = component.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			foreach (PlayableBinding output in timelineAsset.outputs)
			{
				if (!(output.sourceObject != null) || !(output.sourceObject is TrackAsset trackAsset) || !(trackAsset.name == toggleTrackMarker.TargetTrackName))
				{
					continue;
				}
				Object genericBinding = component.GetGenericBinding(trackAsset);
				if (genericBinding != null && !GNGFBFEFDFF.ContainsKey(trackAsset))
				{
					GNGFBFEFDFF.set_Item(trackAsset, genericBinding);
				}
				if (toggleTrackMarker.EnableTrack)
				{
					if (GNGFBFEFDFF.TryGetValue(trackAsset, out var value))
					{
						component.Evaluate();
						component.SetGenericBinding(trackAsset, value);
					}
				}
				else
				{
					component.SetGenericBinding(trackAsset, null);
				}
			}
		}
		if (toggleTrackMarker.StopActorId > 0 && Singleton<HAMNFKMOPPG>.Instance.MHEANADOCDM(toggleTrackMarker.StopActorId) is MNLCOEFAPKJ { JILALONNJLE: GCDEMCOHMAH gCDEMCOHMAH } && !Singleton<HAMNFKMOPPG>.Instance.NJNBKJMCIPE(toggleTrackMarker.StopActorId))
		{
			gCDEMCOHMAH.BBKMBALAPPA();
		}
	}

	private void OnDestroy()
	{
		GNGFBFEFDFF.Clear();
	}
}
