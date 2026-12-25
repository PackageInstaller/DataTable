using BlackJack.ProjectU.Battle;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Test;

public class BulletTimePlayable : BasicPlayableBehaviour
{
	public float BulletTimeTimeScale;

	private float m_originalTimeScale = 1f;

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		if (!(p1.GetTime() <= 0.0))
		{
			Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_BulletTimePlayable, Mathf.Lerp(m_originalTimeScale, BulletTimeTimeScale, (float)(p1.GetTime() / p1.GetDuration())));
		}
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		m_originalTimeScale = Time.timeScale;
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}
}
