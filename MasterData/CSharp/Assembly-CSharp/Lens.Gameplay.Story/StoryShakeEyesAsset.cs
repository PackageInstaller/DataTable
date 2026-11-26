using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryShakeEyesAsset : PlayableBehaviour
{
	public bool enableOnExit;

	public CharacterActor.ShakeEyeData shakeEyeData = new CharacterActor.ShakeEyeData();

	private CharacterActor m_CharacterActor;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (playerData is CharacterActor characterActor && m_CharacterActor == null)
		{
			m_CharacterActor = characterActor;
			if (m_CharacterActor != null)
			{
				SetShakeEyes(m_CharacterActor);
			}
		}
	}

	private void SetShakeEyes(CharacterActor actor)
	{
		if (!(actor == null))
		{
			if (shakeEyeData.enabled)
			{
				actor.InitShakeEyes(shakeEyeData);
			}
			else
			{
				m_CharacterActor.EnableShakeEyes(isEnable: false);
			}
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_CharacterActor != null)
		{
			m_CharacterActor.EnableShakeEyes(enableOnExit);
			m_CharacterActor = null;
		}
	}
}
