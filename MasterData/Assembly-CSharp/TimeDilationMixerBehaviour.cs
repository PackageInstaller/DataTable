using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using UnityEngine;
using UnityEngine.Playables;

public class TimeDilationMixerBehaviour : PlayableBehaviour
{
	private float m_OldTimeScale = 1f;

	public override void OnPlayableCreate(Playable _1)
	{
		m_OldTimeScale = Time.timeScale;
	}

	public override void ProcessFrame(Playable _1, FrameData _1, object _1)
	{
		int inputCount = _1.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = _1.GetInputWeight(i);
			num2 += inputWeight;
			TimeDilationBehaviour behaviour = ((ScriptPlayable<TimeDilationBehaviour>)_1.GetInput(i)).GetBehaviour();
			num += inputWeight * behaviour.timeScale;
		}
		Singleton<TimeScaleManager>.Instance.SetOverrideTimeScale(EOverrideTimeScaleStackId.UnityTimeLine_TimeDilationMixerBehaviour, num + m_OldTimeScale * (1f - num2));
	}

	public override void OnPlayableDestroy(Playable _1)
	{
		Singleton<TimeScaleManager>.Instance.ClearOverrideTimeScale();
	}
}
