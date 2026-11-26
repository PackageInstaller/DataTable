using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterLookAtMixer : PlayableBehaviour
{
	private Dictionary<DormProcessCharacterLookAtAsset, bool> m_dicIsPlay = new Dictionary<DormProcessCharacterLookAtAsset, bool>();

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		foreach (KeyValuePair<DormProcessCharacterLookAtAsset, bool> item in m_dicIsPlay)
		{
			item.Key.ClearLookAtAutoCloseEye();
		}
		m_dicIsPlay.Clear();
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		foreach (KeyValuePair<DormProcessCharacterLookAtAsset, bool> item in m_dicIsPlay)
		{
			item.Key.ClearLookAtAutoCloseEye();
		}
		m_dicIsPlay.Clear();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		foreach (KeyValuePair<DormProcessCharacterLookAtAsset, bool> item in m_dicIsPlay)
		{
			item.Key.ClearLookAtAutoCloseEye();
		}
		m_dicIsPlay.Clear();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			if (Mathf.Approximately(inputWeight, 0f))
			{
				continue;
			}
			DormProcessCharacterLookAtAsset behaviour = ((ScriptPlayable<DormProcessCharacterLookAtAsset>)playable.GetInput(i)).GetBehaviour();
			if (behaviour != null && Mathf.Approximately(inputWeight, 1f))
			{
				if (m_dicIsPlay.TryAdd(behaviour, value: true))
				{
					behaviour.SetIK();
					continue;
				}
				behaviour.SetLookAtTurnToTargetImmediately();
				behaviour.UpdateAnimationWeights();
				behaviour.CheckLookAtAutoCloseEye();
			}
		}
	}
}
