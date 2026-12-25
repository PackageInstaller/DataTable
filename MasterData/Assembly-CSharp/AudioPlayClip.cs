using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class AudioPlayClip : PlayableAsset, ITimelineClipAsset
{
	public AudioPlayBehaviour m_audio = new AudioPlayBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		return ScriptPlayable<AudioPlayBehaviour>.Create(p1, m_audio);
	}
}
