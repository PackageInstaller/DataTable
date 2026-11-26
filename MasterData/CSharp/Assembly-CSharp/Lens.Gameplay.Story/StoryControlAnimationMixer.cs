using System;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryControlAnimationMixer : PlayableBehaviour
{
	private StoryControlAnimation m_Animation;

	private StoryControlAnimationBehaviour m_InputBehaviour;

	private bool m_InputClipPlayed;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		int inputCount = playable.GetInputCount();
		if (inputCount == 0)
		{
			return;
		}
		Animator animator = playerData as Animator;
		if (animator == null)
		{
			return;
		}
		if (m_Animation == null)
		{
			m_Animation = animator.gameObject.GetOrAddComponent<StoryControlAnimation>();
			if (AzurWorld.StoryMgr != null)
			{
				m_Animation.SetSpeed(AzurWorld.StoryMgr.GetCurrentStoryPlaySpeed());
			}
		}
		StoryControlAnimationBehaviour storyControlAnimationBehaviour = null;
		ScriptPlayable<StoryControlAnimationBehaviour> playable2 = default;
		for (int i = 0; i < inputCount; i++)
		{
			ScriptPlayable<StoryControlAnimationBehaviour> scriptPlayable = (ScriptPlayable<StoryControlAnimationBehaviour>)playable.GetInput(i);
			StoryControlAnimationBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (behaviour != null && Mathf.Approximately(playable.GetInputWeight(i), 1f))
			{
				playable2 = scriptPlayable;
				storyControlAnimationBehaviour = behaviour;
				break;
			}
		}
		if (storyControlAnimationBehaviour == null)
		{
			if (m_Animation != null && m_InputBehaviour != null)
			{
				m_Animation.Stop(m_InputBehaviour.datas);
			}
			m_InputClipPlayed = false;
			m_InputBehaviour = null;
			return;
		}
		m_InputBehaviour = storyControlAnimationBehaviour;
		float startTimeAdd = (float)playable2.GetTime();
		if (0 != 0)
		{
			m_Animation.Play(m_InputBehaviour.datas, 0f, startTimeAdd, 0f);
		}
		else if (!m_InputClipPlayed)
		{
			m_InputClipPlayed = true;
			StoryControlAnimation animation = m_Animation;
			StoryControlAnimationBehaviour.AnimationData[] datas = m_InputBehaviour.datas;
			float speed = (float)playable.GetSpeed();
			animation.Play(datas, 0f, startTimeAdd, speed);
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		if (!Application.isPlaying)
		{
			if (m_Animation != null)
			{
				m_Animation.Stop();
			}
			m_Animation = null;
			m_InputBehaviour = null;
			m_InputClipPlayed = false;
		}
	}
}
