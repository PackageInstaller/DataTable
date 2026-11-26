using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
[DisplayName("移动到玩家身边")]
public class EntityMoveToPlayerClip : EntityMoveClipBase
{
	[SerializeField]
	public EntityMoveToPlayerBehaviour config = new EntityMoveToPlayerBehaviour();

	protected override ClipCaps GetClipCaps()
	{
		return ClipCaps.None;
	}

	protected override TimelineSpanBehaviour GetBehaviour()
	{
		return config;
	}

	protected override Playable InternalCreatePlayable(PlayableGraph graph)
	{
		return ScriptPlayable<EntityMoveToPlayerBehaviour>.Create(graph, config);
	}
}
