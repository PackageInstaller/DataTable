using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using UnityEngine;
using UnityEngine.Playables;

public class TimeDilationMixerBehaviour : PlayableBehaviour
{
	private float m_OldTimeScale = 1f;

	public override void OnPlayableCreate(Playable p1)
	{
		m_OldTimeScale = Time.timeScale;
	}

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		int inputCount = p1.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = p1.GetInputWeight(i);
			num2 += inputWeight;
			TimeDilationBehaviour behaviour = ((ScriptPlayable<TimeDilationBehaviour>)p1.GetInput(i)).GetBehaviour();
			num += inputWeight * behaviour.timeScale;
		}
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeDilationMixerBehaviour, num + m_OldTimeScale * (1f - num2));
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}
}
