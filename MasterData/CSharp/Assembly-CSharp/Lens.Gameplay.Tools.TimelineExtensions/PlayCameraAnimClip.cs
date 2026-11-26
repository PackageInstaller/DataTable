using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class PlayCameraAnimClip : WorldCameraClipBase
{
	[SerializeField]
	public PlayCameraAnimBehaviour config = new PlayCameraAnimBehaviour();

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
		return ScriptPlayable<PlayCameraAnimBehaviour>.Create(graph, config);
	}
}
