using System;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class SwitchWorldCamera : WorldCameraClipBase
{
	protected override ClipCaps GetClipCaps()
	{
		return ClipCaps.None;
	}

	protected override TimelineSpanBehaviour GetBehaviour()
	{
		throw new NotImplementedException();
	}

	protected override Playable InternalCreatePlayable(PlayableGraph graph)
	{
		throw new NotImplementedException();
	}
}
