using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimescaleAsset : PlayableBehaviour
{
	[SerializeField]
	public AnimationCurve timescaleCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		float time = (float)(playable.GetTime() / playable.GetDuration());
		Time.timeScale = timescaleCurve.Evaluate(time);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		float time = (float)(playable.GetTime() / playable.GetDuration());
		Time.timeScale = timescaleCurve.Evaluate(time);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		Time.timeScale = 1f;
	}

	public override void OnGraphStop(Playable playable)
	{
	}
}
