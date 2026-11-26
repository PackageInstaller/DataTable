using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class ChangeWorldCameraClip : WorldCameraClipBase
{
	[SerializeField]
	public ChangeWorldCameraBehaviour config = new ChangeWorldCameraBehaviour();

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
		return ScriptPlayable<ChangeWorldCameraBehaviour>.Create(graph, config);
	}
}
