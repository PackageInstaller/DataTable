using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class WorldCameraDOFClip : WorldCameraClipBase
{
	[SerializeField]
	public WorldCameraDOFBehaviour config = new WorldCameraDOFBehaviour();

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
		return ScriptPlayable<WorldCameraDOFBehaviour>.Create(graph, config);
	}
}
