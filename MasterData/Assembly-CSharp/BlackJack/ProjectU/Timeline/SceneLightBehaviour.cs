using System;
using BlackJack.ProjectU.Scene;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class SceneLightBehaviour : PlayableBehaviour
{
	public enum FadeType
	{
		FadeIn,
		FadeOut
	}

	public FadeType m_fadeType;

	public float m_duration;

	public float m_intensity;

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		if (Singleton<BattleSceneManager>.HasInstance)
		{
			Singleton<BattleSceneManager>.Instance.SceneOverlay.mfIntensity = m_intensity;
			if (m_fadeType == FadeType.FadeIn)
			{
				Singleton<BattleSceneManager>.Instance.SceneOverlay.mfInTime = m_duration;
				Singleton<BattleSceneManager>.Instance.SceneOverlay.FadeIn();
			}
			else if (m_fadeType == FadeType.FadeOut)
			{
				Singleton<BattleSceneManager>.Instance.SceneOverlay.mfOutTime = m_duration;
				Singleton<BattleSceneManager>.Instance.SceneOverlay.FadeOut();
			}
		}
		base.OnBehaviourPlay(_1, _1);
	}
}
