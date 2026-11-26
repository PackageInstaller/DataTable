using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryKiBoEmojiBehaviour : PlayableBehaviour
{
	private CharacterActor m_CharacterActor;

	private bool m_Inited;

	public EmoteIndexType emojiEyeIndex = EmoteIndexType.Normal;

	public EmoteIndexType emojiMouthIndex = EmoteIndexType.Normal;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_Inited = false;
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		m_Inited = false;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_CharacterActor == null)
		{
			m_CharacterActor = playerData as CharacterActor;
		}
		if (!(m_CharacterActor == null) && !m_Inited)
		{
			m_CharacterActor.SetKiboEmoji(emojiEyeIndex, emojiMouthIndex);
			m_Inited = true;
		}
	}
}
