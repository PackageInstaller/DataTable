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

	public override void OnPlayableCreate(Playable p1)
	{
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.LogError("OnBehaviourPlay " + m_desc);
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		if (m_tweener != null)
		{
			m_tweener.Kill(complete: true);
		}
	}
}
