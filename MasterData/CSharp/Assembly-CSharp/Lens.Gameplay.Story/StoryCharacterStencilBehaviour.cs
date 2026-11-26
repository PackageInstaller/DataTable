using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterStencilBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public int targetActorId;

	[NonSerialized]
	private StoryCharacterStencil m_StoryCharacterStencil;

	[NonSerialized]
	private GameObject m_ResolvedCharacterRoot;

	[NonSerialized]
	private bool m_Applied;

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_Applied = false;
		m_ResolvedCharacterRoot = null;
		ResolveAndApply();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		StoryCharacterStencil storyCharacterStencil = playerData as StoryCharacterStencil;
		if (!(storyCharacterStencil == null))
		{
			if (m_StoryCharacterStencil == null)
			{
				m_StoryCharacterStencil = storyCharacterStencil;
				m_StoryCharacterStencil.SetCharacter(null);
			}
			if (!m_Applied)
			{
				ResolveAndApply();
			}
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		m_Applied = false;
		if (m_StoryCharacterStencil != null)
		{
			double duration = playable.GetDuration();
			if (Mathf.Approximately((float)playable.GetTime(), (float)duration))
			{
				m_StoryCharacterStencil.SetCharacter(null);
			}
		}
	}

	private void ResolveAndApply()
	{
		if (!m_Applied && !(m_StoryCharacterStencil == null))
		{
			ResolveTarget();
			if (!(m_ResolvedCharacterRoot == null))
			{
				m_StoryCharacterStencil.SetCharacter(m_ResolvedCharacterRoot);
				m_Applied = true;
			}
		}
	}

	private void ResolveTarget()
	{
		m_ResolvedCharacterRoot = null;
		StoryLayout storyLayout = AzurWorld.StoryMgr?.Section?.layout;
		if (storyLayout == null)
		{
			return;
		}
		List<CharacterActor> characterActors = storyLayout.characterActors;
		for (int i = 0; i < characterActors.Count; i++)
		{
			if (characterActors.get_Item(i).id == targetActorId && characterActors.get_Item(i).IsLoadCompleted && characterActors.get_Item(i).m_entityGo != null)
			{
				m_ResolvedCharacterRoot = characterActors.get_Item(i).m_entityGo;
				break;
			}
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		if (m_StoryCharacterStencil != null)
		{
			m_StoryCharacterStencil.SetCharacter(null);
		}
	}
}
