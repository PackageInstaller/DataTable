using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TimelineEventAsset : PlayableAsset, IPropertyPreview
{
	public ExposedReference<TimelineControl> controlRefer;

	public TimelineEventBehaviour behavior;

	private ScriptPlayable<TimelineEventBehaviour> m_playable;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
	{
		m_playable = ScriptPlayable<TimelineEventBehaviour>.Create(graph, behavior);
		behavior = m_playable.GetBehaviour();
		behavior.control = controlRefer.Resolve(graph.GetResolver());
		return m_playable;
	}

	void IPropertyPreview.GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
	}
}
