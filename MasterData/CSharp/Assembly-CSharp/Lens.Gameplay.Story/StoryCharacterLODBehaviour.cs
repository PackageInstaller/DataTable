using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterLODBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	[NonSerialized]
	public TimelineClip clip;

	public PartAsset.LodLv lodLevel = PartAsset.LodLv.None;

	public bool isPersistent;

	private CharacterActor m_CharacterActor;

	private bool m_Applied;

	private bool m_IsOverriddenByFragment;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!m_Applied)
		{
			if (StorySection.IsFragmentLodOverridingTimeline())
			{
				m_Applied = true;
				m_IsOverriddenByFragment = true;
			}
			else if (playerData is CharacterActor characterActor)
			{
				m_CharacterActor = characterActor;
				ApplyLod();
			}
		}
	}

	private void ApplyLod()
	{
		if (m_CharacterActor == null)
		{
			return;
		}
		StoryAvatar avatar = m_CharacterActor.avatar;
		if (avatar != null && !(avatar.biologyAvatar == null))
		{
			m_Applied = true;
			if (lodLevel == PartAsset.LodLv.None)
			{
				PartAsset.LodLv defaultLodLv = GetDefaultLodLv();
				m_CharacterActor.ChangeBiologyAvatarLod(defaultLodLv);
			}
			else
			{
				m_CharacterActor.ChangeBiologyAvatarLod(lodLevel, lockLod: true);
			}
		}
	}

	private PartAsset.LodLv GetDefaultLodLv()
	{
		if (m_CharacterActor != null && m_CharacterActor.avatarData.lodLevel != PartAsset.LodLv.None)
		{
			return m_CharacterActor.avatarData.lodLevel;
		}
		return PartAsset.LodLv.extra;
	}

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (!m_IsOverriddenByFragment && !(m_CharacterActor == null) && !isPersistent)
		{
			PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
			if (playableDirector != null && clip != null && clip.end < playableDirector.duration && playableDirector.time >= clip.end)
			{
				RestoreDefaultLod();
			}
		}
	}

	private void RestoreDefaultLod()
	{
		if (!(m_CharacterActor == null))
		{
			StoryAvatar avatar = m_CharacterActor.avatar;
			if (avatar != null && !(avatar.biologyAvatar == null))
			{
				PartAsset.LodLv defaultLodLv = GetDefaultLodLv();
				m_CharacterActor.ChangeBiologyAvatarLod(defaultLodLv, lockLod: true);
			}
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		if (m_IsOverriddenByFragment)
		{
			m_CharacterActor = null;
			m_Applied = false;
			m_IsOverriddenByFragment = false;
			return;
		}
		if (!isPersistent)
		{
			RestoreDefaultLod();
		}
		m_CharacterActor = null;
		m_Applied = false;
	}
}
