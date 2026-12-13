using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class AutoDespawn : MonoBehaviour
{
	[SerializeField]
	private float m_time;

	private float m_curTime;

	private bool m_isAlive;

	private void OnEnable()
	{
		m_curTime = 0f;
		m_isAlive = true;
	}

	private void Update()
	{
		if (m_isAlive)
		{
			m_curTime += Time.unscaledDeltaTime;
			if (m_curTime > m_time)
			{
				m_isAlive = false;
				EZ_PoolManager.Despawn(transform);
			}
		}
	}
}
