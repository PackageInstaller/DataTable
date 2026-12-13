using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class TweenScale3D : MonoBehaviour
{
	public Vector3 m_from = Vector3.one;

	public Vector3 m_to = Vector3.one;

	public AnimationCurve m_animationCurve;

	public float m_duration = 1f;

	private bool _0024dab;

	private float _0024Dab;

	private void Update()
	{
		if (_0024dab)
		{
			_0024Dab += Time.deltaTime;
			float num = _0024Dab % m_duration;
			if ((int)(_0024Dab / m_duration) % 2 == 0)
			{
				transform.localScale = Vector3.Lerp(m_from, m_to, num / m_duration);
			}
			else
			{
				transform.localScale = Vector3.Lerp(m_to, m_from, num / m_duration);
			}
		}
	}

	public void _0024pub()
	{
		m_from = new Vector3(0.85f, 0.85f, 0.85f);
		m_to = new Vector3(1f, 1f, 1f);
		Keyframe keyframe = new Keyframe(0f, 1f, 0f, -1f / 3f);
		Keyframe keyframe2 = new Keyframe(0.3f, 0.9f, -1f / 3f, 0.5f);
		Keyframe keyframe3 = new Keyframe(0.5f, 1f, 0.5f, 0f);
		m_animationCurve = new AnimationCurve(keyframe, keyframe2, keyframe3);
		_0024Dab = 0f;
		m_duration = 1f;
		_0024dab = true;
	}
}
