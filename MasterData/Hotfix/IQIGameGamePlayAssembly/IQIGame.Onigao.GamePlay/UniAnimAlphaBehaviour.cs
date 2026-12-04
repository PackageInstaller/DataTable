using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimAlphaBehaviour : PlayableBehaviour
{
	public AnimationCurve curve;

	public bool resetOnPause;

	private UniAnimBehaviorController _controller;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		UniAnimBehaviorController uniAnimBehaviorController = playerData as UniAnimBehaviorController;
		if (!(uniAnimBehaviorController == null))
		{
			_controller = uniAnimBehaviorController;
			float progress = GetProgress(playable);
			uniAnimBehaviorController.SetTimelineAlpha(GetAlpha(progress));
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (resetOnPause)
		{
			_controller?.SetTimelineAlpha(GetAlpha(0f));
		}
	}

	private float GetProgress(Playable playable)
	{
		double duration = playable.GetDuration();
		if (duration <= 0.0)
		{
			return 1f;
		}
		return Mathf.Clamp01((float)(playable.GetTime() / duration));
	}

	private float GetAlpha(float progress)
	{
		if (curve == null)
		{
			return progress;
		}
		return curve.Evaluate(progress);
	}
}
