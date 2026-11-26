using UnityEngine;

namespace Lens.Gameplay.UI;

public sealed class DieDieLeAnimationSequenceController
{
	private readonly Animation m_Animation;

	private readonly string m_FirstClipName;

	private readonly string m_LoopClipName;

	private int m_FirstClipCompleteTimerId = -1;

	public DieDieLeAnimationSequenceController(Animation animation, string firstClipName, string loopClipName)
	{
		m_Animation = animation;
		m_FirstClipName = firstClipName;
		m_LoopClipName = loopClipName;
	}

	public void PlaySequence()
	{
		if (m_Animation == null)
		{
			Debug.LogError("[PageDieDieLeFinish] Animation component is null.");
			return;
		}
		AnimationState animationState = m_Animation.get_Item(m_FirstClipName);
		if (animationState == null)
		{
			Debug.LogError("[PageDieDieLeFinish] Animation clip not found: " + m_FirstClipName);
			return;
		}
		AnimationState animationState2 = m_Animation.get_Item(m_LoopClipName);
		if (animationState2 == null)
		{
			Debug.LogError("[PageDieDieLeFinish] Animation clip not found: " + m_LoopClipName);
			return;
		}
		m_Animation.Stop();
		animationState.wrapMode = WrapMode.Once;
		animationState2.wrapMode = WrapMode.Loop;
		m_Animation.Play(m_FirstClipName);
		m_Animation.PlayQueued(m_LoopClipName, QueueMode.CompleteOthers, PlayMode.StopSameLayer);
	}

	public void Cleanup()
	{
		m_Animation?.Stop();
	}
}
