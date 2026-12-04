using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CSnap.Client;

[Serializable]
public class WwiseEventAsset : PlayableAsset, ITimelineClipAsset
{
	[Header("Wwise Event Settings")]
	public string eventName;

	[Header("Sound Category")]
	[Tooltip("选择声音类别，用于不同的处理逻辑")]
	public SoundCategory soundCategory = SoundCategory.VFX;

	public GameObject targetObject;

	public bool stopOnEnd;

	private WwiseEventBehaviour _behavior;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WwiseEventBehaviour> scriptPlayable = ScriptPlayable<WwiseEventBehaviour>.Create(graph);
		_behavior = scriptPlayable.GetBehaviour();
		_behavior.eventName = eventName;
		_behavior.targetObject = targetObject;
		_behavior.stopOnEnd = stopOnEnd;
		_behavior.owner = owner;
		_behavior.soundCategory = soundCategory;
		return scriptPlayable;
	}

	public WwiseEventBehaviour GetBehaviour()
	{
		return _behavior;
	}
}
