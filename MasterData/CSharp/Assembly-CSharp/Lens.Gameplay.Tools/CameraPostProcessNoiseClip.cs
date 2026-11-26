using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[DisplayName("纹理效果")]
public class CameraPostProcessNoiseClip : CameraPostProcessClipBase
{
	[SerializeField]
	public CameraPostProcessNoiseBehaviour config = new CameraPostProcessNoiseBehaviour();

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
		return ScriptPlayable<CameraPostProcessNoiseBehaviour>.Create(graph, config);
	}
}
