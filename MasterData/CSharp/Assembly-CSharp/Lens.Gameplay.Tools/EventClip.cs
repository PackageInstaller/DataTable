using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class EventClip : PlayableAsset, ITimelineClipAsset
{
	public enum EEventType
	{
		Emoji,
		Playable
	}

	[SerializeField]
	public EEventType eventType;

	[SerializeField]
	public string emojiName;

	[SerializeField]
	public string eventName;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<EventPlayable> scriptPlayable = ScriptPlayable<EventPlayable>.Create(graph);
		scriptPlayable.GetBehaviour().clipAsset = this;
		scriptPlayable.GetBehaviour().owner = owner;
		return scriptPlayable;
	}
}
