using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using UnityEngine.Playables;

[Serializable]
public class SlowMotionBehaviour : PlayableBehaviour
{
	private enum E_STATE
	{
		E_INIT,
		E_PLAY,
		E_END
	}

	public float mfSpeed = 1f;

	private PlayableDirector director;

	private E_STATE meState;

	public override void OnPlayableCreate(Playable p1)
	{
		Debug.Log("[SlowMotion] Init.");
		director = p1.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		meState = E_STATE.E_PLAY;
		Debug.Log("[SlowMotion] Play.");
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_SlowMotionBehaviour, mfSpeed);
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		if (meState == E_STATE.E_PLAY)
		{
			Singleton<TimeScaleManager>.Instance.ResetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_SlowMotionBehaviour);
			Debug.Log("[SlowMotion] End.");
			meState = E_STATE.E_END;
		}
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}
}
