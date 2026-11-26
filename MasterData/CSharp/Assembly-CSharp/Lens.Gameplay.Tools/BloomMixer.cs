using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class BloomMixer : PlayableBehaviour
{
	private BloomBehaviour m_value = new BloomBehaviour();

	public VolumeTimelineContainer container;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		m_value.Reset();
		if (container == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			BloomBehaviour behaviour = ((ScriptPlayable<BloomBehaviour>)playable.GetInput(i)).GetBehaviour();
			if (behaviour != null && !Mathf.Approximately(inputWeight, 0f))
			{
				flag = true;
				m_value.Add(behaviour, inputWeight);
			}
		}
		if (flag)
		{
			m_value.Apply(container);
		}
	}
}
