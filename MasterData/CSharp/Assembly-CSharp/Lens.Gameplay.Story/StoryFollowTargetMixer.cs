using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryFollowTargetMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	private StoryActorFollowTarget m_FollowTarget;

	private Transform m_OriginalTargetTran;

	private StoryActor m_OriginalTargetActor;

	private bool m_OriginalPositionFollow;

	private Vector3 m_OriginalPositionOffset;

	private bool m_OriginalRotationFollow;

	private Vector3 m_OriginalRotationOffset;

	private bool m_HasSavedState;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		m_FollowTarget = playerData as StoryActorFollowTarget;
		if (m_FollowTarget == null)
		{
			return;
		}
		if (!m_HasSavedState)
		{
			SaveOriginalState();
		}
		int inputCount = playable.GetInputCount();
		bool flag = false;
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				flag = true;
				break;
			}
		}
		if (!flag && m_HasSavedState)
		{
			RestoreOriginalState();
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (m_HasSavedState)
		{
			RestoreOriginalState();
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		if (m_HasSavedState)
		{
			RestoreOriginalState();
		}
	}

	private void SaveOriginalState()
	{
		if (!(m_FollowTarget == null))
		{
			m_OriginalTargetTran = m_FollowTarget.TargetTran;
			m_OriginalTargetActor = m_FollowTarget.TargetActor;
			m_OriginalPositionFollow = m_FollowTarget.positionFollow;
			m_OriginalPositionOffset = m_FollowTarget.positionOffset;
			m_OriginalRotationFollow = m_FollowTarget.rotationFollow;
			m_OriginalRotationOffset = m_FollowTarget.rotationOffset;
			m_HasSavedState = false;
		}
	}

	private void RestoreOriginalState()
	{
		if (!(m_FollowTarget == null))
		{
			m_FollowTarget.TargetTran = m_OriginalTargetTran;
			m_FollowTarget.TargetActor = m_OriginalTargetActor;
			m_FollowTarget.positionFollow = m_OriginalPositionFollow;
			m_FollowTarget.positionOffset = m_OriginalPositionOffset;
			m_FollowTarget.rotationFollow = m_OriginalRotationFollow;
			m_FollowTarget.rotationOffset = m_OriginalRotationOffset;
			m_HasSavedState = false;
		}
	}
}
