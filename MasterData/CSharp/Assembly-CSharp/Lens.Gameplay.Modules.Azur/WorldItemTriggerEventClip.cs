using System.ComponentModel;
using Azur.Gameplay.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

[DisplayName("大世界物件/触发事件")]
public class WorldItemTriggerEventClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private EWorldUnitGroupEventType m_EventType;

	[SerializeField]
	[Tooltip("例如虚拟状态名称")]
	private string m_EventData = string.Empty;

	[SerializeField]
	[Tooltip("当Timeline因业务逻辑跳过此Clip时，是否仍触发事件。默认勾选。")]
	private bool m_TriggerOnSkip = true;

	public EWorldUnitGroupEventType eventType => m_EventType;

	public string eventData => m_EventData;

	public bool triggerOnSkip => m_TriggerOnSkip;

	public ClipCaps clipCaps => ClipCaps.None;

	public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<WorldItemTriggerEventBehaviour> scriptPlayable = ScriptPlayable<WorldItemTriggerEventBehaviour>.Create(graph);
		WorldItemTriggerEventBehaviour behaviour = scriptPlayable.GetBehaviour();
		behaviour.clipAsset = this;
		behaviour.owner = owner;
		return scriptPlayable;
	}
}
