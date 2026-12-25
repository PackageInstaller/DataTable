using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class SceneLightClip : PlayableAsset, ITimelineClipAsset
{
	[Header("类型")]
	public SceneLightBehaviour.FadeType m_fadeType;

	[Header("持续时间")]
	public float m_duration;

	[Header("强度(小于1变黑，大于1变白)")]
	public float m_intensity;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph p1, GameObject p2)
	{
		SceneLightBehaviour template = new SceneLightBehaviour
		{
			m_fadeType = m_fadeType,
			m_duration = m_duration,
			m_intensity = m_intensity
		};
		return ScriptPlayable<SceneLightBehaviour>.Create(p1, template);
	}
}
