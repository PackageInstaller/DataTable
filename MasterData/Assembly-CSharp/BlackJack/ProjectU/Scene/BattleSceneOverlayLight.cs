using System;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneOverlayLight : MonoBehaviour
{
	public Action actionOnTick;

	private Vector3 m_initDir;

	private Quaternion m_targetDir;

	private Quaternion m_startDir;

	private float m_curTime;

	private float m_lerpTime;

	private bool m_isLerping;

	public Vector3 forward => transform.forward;

	public bool isLerping => m_isLerping;

	private void Awake()
	{
		m_initDir = transform.localEulerAngles;
	}

	private void Update()
	{
		Tick(Time.deltaTime);
	}

	public void ResetDir()
	{
		transform.localEulerAngles = m_initDir;
		if (actionOnTick != null)
		{
			actionOnTick();
		}
	}

	public void StartChangeDir(Vector3 _1, float _1)
	{
		m_startDir = transform.rotation;
		m_targetDir = Quaternion.Euler(_1);
		m_isLerping = true;
		m_curTime = 0f;
		m_lerpTime = _1;
		Tick(0f);
	}

	public void StartResetDir(float _1)
	{
		m_startDir = transform.rotation;
		m_targetDir = Quaternion.Euler(m_initDir);
		m_isLerping = true;
		m_curTime = 0f;
		m_lerpTime = _1;
		Tick(0f);
	}

	private void Tick(float _1)
	{
		if (m_isLerping)
		{
			m_curTime += _1;
			float t = 1f;
			if (m_lerpTime <= float.Epsilon)
			{
				t = m_curTime / m_lerpTime;
			}
			transform.rotation = Quaternion.Slerp(m_startDir, m_targetDir, t);
			if (m_curTime >= m_lerpTime)
			{
				transform.rotation = m_targetDir;
				m_isLerping = false;
			}
			if (actionOnTick != null)
			{
				actionOnTick();
			}
		}
	}
}
