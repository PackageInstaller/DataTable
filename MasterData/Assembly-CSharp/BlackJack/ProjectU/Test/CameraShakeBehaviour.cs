using DG.Tweening;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Test;

public class CameraShakeBehaviour : PlayableBehaviour
{
	public float m_duration;

	public float m_strength;

	public float m_vibrato;

	public string m_desc;

	public Tweener m_tweener;

	public override void OnPlayableCreate(Playable _1)
	{
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.LogError("OnBehaviourPlay " + m_desc);
	}

	public override void OnBehaviourPause(Playable _1, FrameData _1)
	{
		if (m_tweener != null)
		{
			m_tweener.Kill(complete: true);
		}
	}
}
