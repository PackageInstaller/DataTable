using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryCharacterLookAtMixer : PlayableBehaviour
{
	private Dictionary<StoryCharacterLookAtAsset, bool> m_dicIsPlay = new Dictionary<StoryCharacterLookAtAsset, bool>();

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		foreach (KeyValuePair<StoryCharacterLookAtAsset, bool> item in m_dicIsPlay)
		{
			item.Key.ClearLookAtAutoCloseEye();
		}
		m_dicIsPlay.Clear();
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		foreach (KeyValuePair<StoryCharacterLookAtAsset, bool> item in m_dicIsPlay)
		{
			item.Key.ClearLookAtAutoCloseEye();
		}
		m_dicIsPlay.Clear();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		foreach (KeyValuePair<StoryCharacterLookAtAsset, bool> item in m_dicIsPlay)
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
			StoryCharacterLookAtAsset behaviour = ((ScriptPlayable<StoryCharacterLookAtAsset>)playable.GetInput(i)).GetBehaviour();
			if (Mathf.Approximately(inputWeight, 1f))
			{
				if (!m_dicIsPlay.ContainsKey(behaviour))
				{
					m_dicIsPlay.Add(behaviour, value: true);
					behaviour.SetIK();
				}
				else
				{
					behaviour.UpdateAnimationWeights();
					behaviour.CheckLookAtAutoCloseEye();
				}
			}
		}
	}
}
