using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using UnityEngine.Playables;

namespace UnityEngine;

[Serializable]
public class TimeScaleBehaviour : PlayableBehaviour
{
	public AnimationCurve mCurve;

	private float maxTime;

	private float curTime;

	public override void PrepareFrame(Playable p1, FrameData p2)
	{
		curTime += p2.deltaTime;
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeScaleBehaviour, mCurve.Evaluate(curTime / maxTime));
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		base.OnPlayableDestroy(p1);
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}

	public override void OnGraphStop(Playable p1)
	{
		Singleton<TimeScaleManager>.Instance.ResetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeScaleBehaviour);
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		maxTime = (float)p1.GetDuration();
		curTime = 0f;
	}
}
