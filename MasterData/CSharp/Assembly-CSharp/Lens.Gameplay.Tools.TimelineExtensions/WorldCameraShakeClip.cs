using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class WorldCameraShakeClip : WorldCameraClipBase
{
	[SerializeField]
	public WorldCameraShakeBehaviour config = new WorldCameraShakeBehaviour();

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
		return ScriptPlayable<WorldCameraShakeBehaviour>.Create(graph, config);
	}
}
