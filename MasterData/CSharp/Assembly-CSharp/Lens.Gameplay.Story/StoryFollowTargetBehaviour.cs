using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryFollowTargetBehaviour : PlayableBehaviour
{
	public FollowTargetType targetType;

	public int targetActorId;

	public string customBonePath;

	public bool positionFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	[NonSerialized]
	private StoryActorFollowTarget m_FollowTarget;

	[NonSerialized]
	private Transform m_ResolvedTargetTran;

	[NonSerialized]
	private StoryActor m_ResolvedTargetActor;

	[NonSerialized]
	private bool m_Applied;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_Applied = false;
		ResolveAndApply();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		m_FollowTarget = playerData as StoryActorFollowTarget;
		if (!m_Applied)
		{
			ResolveAndApply();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		m_Applied = false;
	}

	private void ResolveAndApply()
	{
		if (!m_Applied && !(m_FollowTarget == null))
		{
			ResolveTarget();
			if (!(m_ResolvedTargetTran == null))
			{
				m_FollowTarget.TargetTran = m_ResolvedTargetTran;
				m_FollowTarget.TargetActor = m_ResolvedTargetActor;
				m_FollowTarget.positionFollow = positionFollow;
				m_FollowTarget.positionOffset = positionOffset;
				m_FollowTarget.rotationFollow = rotationFollow;
				m_FollowTarget.rotationOffset = rotationOffset;
				m_Applied = true;
			}
		}
	}

	private void ResolveTarget()
	{
		StoryLayout storyLayout = AzurWorld.StoryMgr?.Section?.layout;
		if (storyLayout == null)
		{
			return;
		}
		switch (targetType)
		{
		case FollowTargetType.Character:
		{
			List<CharacterActor> characterActors2 = storyLayout.characterActors;
			for (int j = 0; j < characterActors2.Count; j++)
			{
				if (characterActors2.get_Item(j).id == targetActorId && characterActors2.get_Item(j).IsLoadCompleted && characterActors2.get_Item(j).m_entityGo != null)
				{
					m_ResolvedTargetTran = characterActors2.get_Item(j).m_entityGo.transform.FindInChildrenTransform("Head", includeHidden: false);
					m_ResolvedTargetActor = characterActors2.get_Item(j);
					break;
				}
			}
			break;
		}
		case FollowTargetType.Camera:
		{
			List<CameraActor> cameraActors = storyLayout.cameraActors;
			for (int k = 0; k < cameraActors.Count; k++)
			{
				if (cameraActors.get_Item(k).id == targetActorId)
				{
					m_ResolvedTargetTran = cameraActors.get_Item(k).transform;
					m_ResolvedTargetActor = cameraActors.get_Item(k);
					break;
				}
			}
			break;
		}
		case FollowTargetType.Custom:
		{
			List<CharacterActor> characterActors = storyLayout.characterActors;
			for (int i = 0; i < characterActors.Count; i++)
			{
				if (characterActors.get_Item(i).id == targetActorId && characterActors.get_Item(i).IsLoadCompleted && characterActors.get_Item(i).m_entityGo != null)
				{
					m_ResolvedTargetTran = characterActors.get_Item(i).m_entityGo.transform.Find(customBonePath);
					m_ResolvedTargetActor = characterActors.get_Item(i);
					break;
				}
			}
			break;
		}
		}
	}
}
