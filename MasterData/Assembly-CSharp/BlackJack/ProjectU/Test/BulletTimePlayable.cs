using BlackJack.ProjectU.Battle;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Test;

public class BulletTimePlayable : BasicPlayableBehaviour
{
	public float BulletTimeTimeScale;

	private float m_originalTimeScale = 1f;

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		if (!(_1.GetTime() <= 0.0))
		{
			Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_BulletTimePlayable, Mathf.Lerp(m_originalTimeScale, BulletTimeTimeScale, (float)(_1.GetTime() / _1.GetDuration())));
		}
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		m_originalTimeScale = Time.timeScale;
	}

	public override void OnPlayableDestroy(Playable _1)
	{
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}
}
