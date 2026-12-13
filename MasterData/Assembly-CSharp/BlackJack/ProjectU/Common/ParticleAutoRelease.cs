using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class ParticleAutoRelease : MonoBehaviour
{
	[SerializeField]
	private bool m_isSurvive;

	[Header("特效的总持续时间")]
	[SerializeField]
	private float m_duration;

	private void _0024uob()
	{
		m_duration = transform.GetParticleDuration();
		if ((double)m_duration < 1E-05)
		{
			Debug.LogError(name + ": m_duration == 0");
		}
	}

	private void OnEnable()
	{
		_0024uob();
		m_isSurvive = true;
		InvokeRepeating("AutoRealease", m_duration, m_duration);
	}

	private void AutoRealease()
	{
		if (m_isSurvive)
		{
			m_isSurvive = false;
			Singleton<ParticleManager>.Instance._0024zob(transform);
			CancelInvoke("AutoRealease");
		}
	}
}
