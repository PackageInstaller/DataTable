using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class SceneObjectVisibilityBehaviour : PlayableBehaviour
{
	private float t;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		t = (float)(playable.GetTime() / playable.GetDuration());
	}
}
