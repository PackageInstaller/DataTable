using System;
using System.Linq;
using System.Reflection;
using CriWare;
using CriWare.CriTimeline.Atom;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(CriwareAudioClip))]
[TrackBindingType(typeof(CriAtomSourceBase))]
public class CriwareAudioTrack : CriAtomTrack
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject owner, int inputCount)
	{
		ScriptPlayable<CriwareAudioMixerBehaviour> scriptPlayable = ScriptPlayable<CriwareAudioMixerBehaviour>.Create(graph, inputCount);
		CriwareAudioMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			Type typeFromHandle = typeof(CriAtomMixerBehaviour);
			FieldInfo field = typeFromHandle.GetField("m_Director", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field2 = typeFromHandle.GetField("m_Clips", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field3 = typeFromHandle.GetField("m_Bind", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field4 = typeFromHandle.GetField("m_AisacControls", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field5 = typeFromHandle.GetField("m_StopOnWrapping", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field6 = typeFromHandle.GetField("m_StopAtGraphEnd", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field7 = typeFromHandle.GetField("m_ApplyPlayableSpeed", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field8 = typeFromHandle.GetField("m_CheckPosWithinClip", BindingFlags.Instance | BindingFlags.NonPublic);
			PlayableDirector component = owner.GetComponent<PlayableDirector>();
			field.SetValue(behaviour, component);
			TimelineClip[] array = GetClips() as TimelineClip[];
			if (array == null)
			{
				array = GetClips().ToArray();
			}
			field2.SetValue(behaviour, array);
			CriAtomSourceBase criAtomSourceBase = component.GetGenericBinding(this) as CriAtomSourceBase;
			field3.SetValue(behaviour, criAtomSourceBase);
			if (criAtomSourceBase != null)
			{
				TimelineClip[] array2 = array;
				foreach (TimelineClip timelineClip in array2)
				{
					CriAtomClipBase criAtomClipBase = timelineClip.asset as CriAtomClipBase;
					if (criAtomClipBase != null)
					{
						criAtomClipBase.SetCueFromAtomSource(criAtomSourceBase);
						timelineClip.displayName = criAtomClipBase.CueName;
					}
				}
			}
			field4.SetValue(behaviour, m_AisacControls);
			field5.SetValue(behaviour, m_StopOnWrapping);
			field6.SetValue(behaviour, m_StopAtGraphEnd);
			field7.SetValue(behaviour, m_ApplyPlayableSpeed);
			field8.SetValue(behaviour, m_CheckPosWithinClip);
			behaviour.Initialize(array);
		}
		return scriptPlayable;
	}
}
