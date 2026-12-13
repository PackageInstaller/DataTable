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

	public override void PrepareFrame(Playable _1, FrameData _1)
	{
		curTime += _1.deltaTime;
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeScaleBehaviour, mCurve.Evaluate(curTime / maxTime));
	}

	public override void OnPlayableDestroy(Playable _1)
	{
		base.OnPlayableDestroy(_1);
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}

	public override void OnGraphStop(Playable _1)
	{
		Singleton<TimeScaleManager>.Instance.ResetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeScaleBehaviour);
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		maxTime = (float)_1.GetDuration();
		curTime = 0f;
	}
}
