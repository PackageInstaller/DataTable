using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class PlanarReflectionBehaviour : PlayableBehaviour
{
	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		SetPlanarReflection(enabled: true);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		SetPlanarReflection(enabled: false);
	}

	public override void OnGraphStop(Playable playable)
	{
		SetPlanarReflection(enabled: false);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		SetPlanarReflection(enabled: false);
	}

	private static void SetPlanarReflection(bool enabled)
	{
	}
}
