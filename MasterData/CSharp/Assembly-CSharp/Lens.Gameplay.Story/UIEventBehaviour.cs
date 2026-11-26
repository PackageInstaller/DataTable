using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Graph.Blueprint;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class UIEventBehaviour : PlayableBehaviour
{
	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (Application.isPlaying)
		{
			EventAdapter<EPlayable2UIEvent>.instance.Dispatch(EPlayable2UIEvent.PlayCommonEffect);
		}
	}
}
