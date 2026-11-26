using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("蒙版")]
public class CameraPostProcessMaskClip : CameraPostProcessClipBase
{
	[SerializeField]
	public CameraPostProcessMaskBehaviour config = new CameraPostProcessMaskBehaviour();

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
		return ScriptPlayable<CameraPostProcessMaskBehaviour>.Create(graph, config);
	}
}
