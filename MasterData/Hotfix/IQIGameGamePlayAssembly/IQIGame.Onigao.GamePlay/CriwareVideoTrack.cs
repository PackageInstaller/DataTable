using System.Linq;
using CriWare;
using CriWare.CriTimeline.Mana;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackBindingType(typeof(CriManaMovieMaterialBase))]
[TrackClipType(typeof(CriManaClipBase))]
public class CriwareVideoTrack : CriManaTrack
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<CriwareVideoMixedBehaviour> scriptPlayable = ScriptPlayable<CriwareVideoMixedBehaviour>.Create(graph, inputCount);
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (component != null)
		{
			CriManaMovieMaterialBase criManaMovieMaterialBase = component.GetGenericBinding(this) as CriManaMovieMaterialBase;
			CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.m_clips = GetClips() as TimelineClip[];
			if (behaviour.m_clips == null)
			{
				behaviour.m_clips = GetClips().ToArray();
			}
			behaviour.m_PlayableDirector = component;
			behaviour.m_frameSync = frameSync;
			TimelineClip[] array = behaviour.m_clips;
			foreach (TimelineClip timelineClip in array)
			{
				CriManaClipBase criManaClipBase = timelineClip.asset as CriManaClipBase;
				criManaClipBase.m_clip = timelineClip;
				timelineClip.displayName = criManaClipBase.MovieName;
			}
			if (criManaMovieMaterialBase != null)
			{
				int instanceID = criManaMovieMaterialBase.GetInstanceID();
				if (CriManaTrack.bindDict.ContainsKey(instanceID) && CriManaTrack.bindDict.get_Item(instanceID) != guid)
				{
					component.SetGenericBinding(this, null);
					criManaMovieMaterialBase = null;
					LogGame.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
				}
				else
				{
					if (CriManaTrack.bindDict.ContainsKey(instanceID))
					{
						try
						{
							CriManaTrack.bindDict.Remove(instanceID);
						}
						catch
						{
							LogGame.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
					CriManaTrack.RemoveTrackFromBindDict(this);
					try
					{
						CriManaTrack.bindDict.Add(instanceID, guid);
					}
					catch
					{
						Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
					}
				}
			}
			else
			{
				CriManaTrack.RemoveTrackFromBindDict(this);
			}
			behaviour.m_boundMovieMaterial = criManaMovieMaterialBase;
			behaviour.m_CheckPosWithinClip = checkPosWithinClip;
		}
		return scriptPlayable;
	}
}
