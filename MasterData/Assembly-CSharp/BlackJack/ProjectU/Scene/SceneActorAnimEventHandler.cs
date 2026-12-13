using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneActorAnimEventHandler : MonoBehaviour
{
	private SceneActorBase m_sceneActor;

	private List<AudioPlayUtility.AudioState> m_switchList = new List<AudioPlayUtility.AudioState>();

	public void Init(SceneActorBase _1)
	{
		m_sceneActor = _1;
	}

	public void PlaySound(AnimationEvent _1)
	{
		if (!(m_sceneActor == null) && !m_sceneActor.AnimCtrl.IsInTransition(0))
		{
			m_switchList.Clear();
			m_switchList.Add(AudioPlayUtility.GetAudioState4ActorSign(m_sceneActor.BattleActorInfo.ActorSign));
			AudioPlayUtility.Play3DSound(_1.stringParameter, m_sceneActor.soundRoot, m_switchList);
		}
	}

	public void PlayDeathSound(string _1)
	{
		AudioPlayUtility.PlaySoundIndependently(_1);
	}
}
