using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class LightBehaviour : PlayableBehaviour
{
	public AnimationCurve curve;

	private double startTime = -1.0;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (startTime < 0.0)
		{
			startTime = playable.GetTime();
		}
		double time = playable.GetTime();
		double duration = playable.GetDuration();
		double num = (time - startTime) / duration;
		float light = curve.Evaluate((float)num);
		Singleton<BattleManager>.Instance.ctrl.sceneCtrl.SetLight(light);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}
}
