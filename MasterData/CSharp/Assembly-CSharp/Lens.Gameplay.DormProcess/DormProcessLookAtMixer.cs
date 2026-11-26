using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessLookAtMixer : PlayableBehaviour
{
	public DormProcessCharacterAnimationControl Control;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (Application.isPlaying)
		{
			OnRuntimeProcessFrame(playable, info, playerData);
		}
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}
}
