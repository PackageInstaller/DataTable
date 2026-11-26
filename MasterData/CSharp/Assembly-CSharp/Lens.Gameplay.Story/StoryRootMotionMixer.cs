using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryRootMotionMixer : PlayableBehaviour
{
	private StoryRootMotionTrack.PostPlaybackState m_PostPlaybackState;

	private bool m_AnimatorInitialState;

	private Animator m_Animator;

	public StoryRootMotionTrack.PostPlaybackState postPlaybackState
	{
		get
		{
			return m_PostPlaybackState;
		}
		set
		{
			m_PostPlaybackState = value;
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (!(m_Animator == null))
		{
			switch (m_PostPlaybackState)
			{
			case StoryRootMotionTrack.PostPlaybackState.True:
				m_Animator.applyRootMotion = true;
				break;
			case StoryRootMotionTrack.PostPlaybackState.False:
				m_Animator.applyRootMotion = false;
				break;
			case StoryRootMotionTrack.PostPlaybackState.Revert:
				m_Animator.applyRootMotion = m_AnimatorInitialState;
				break;
			case StoryRootMotionTrack.PostPlaybackState.LeaveAsIs:
				break;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (m_Animator == null)
		{
			m_Animator = playerData as Animator;
			m_AnimatorInitialState = m_Animator != null && m_Animator.applyRootMotion;
		}
		if (m_Animator == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		bool applyRootMotion = false;
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				applyRootMotion = true;
				break;
			}
		}
		m_Animator.applyRootMotion = applyRootMotion;
	}
}
