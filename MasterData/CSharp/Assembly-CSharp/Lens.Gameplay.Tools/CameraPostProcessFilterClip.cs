using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("滤镜效果")]
public class CameraPostProcessFilterClip : CameraPostProcessClipBase
{
	[SerializeField]
	public CameraPostProcessFilterBehaviour config = new CameraPostProcessFilterBehaviour();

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
		return ScriptPlayable<CameraPostProcessFilterBehaviour>.Create(graph, config);
	}
}
