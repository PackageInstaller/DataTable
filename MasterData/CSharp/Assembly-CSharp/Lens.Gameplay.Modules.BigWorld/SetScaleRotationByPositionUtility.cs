using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetScaleRotationByPositionUtility : MonoBehaviour
{
	public Vector3 m_P0;

	public Vector3 m_P1;

	private Vector3 m_distance;

	private Animator m_ani;

	private GameObject m_go;

	private Transform m_trans;

	public GameObject go
	{
		get
		{
			if (m_go == null)
			{
				m_go = gameObject;
			}
			return m_go;
		}
	}

	public Transform trans
	{
		get
		{
			if (m_trans == null)
			{
				m_trans = transform;
			}
			return m_trans;
		}
	}

	private void Awake()
	{
		m_go = gameObject;
		m_trans = transform;
		TryGetComponent<Animator>(out m_ani);
	}

	private void Start()
	{
	}

	private void Update()
	{
		m_distance = m_P1 - m_P0;
		float num = ((m_distance.z > 0f) ? Mathf.Atan2(m_distance.z, m_distance.x) : (MathF.PI - Mathf.Atan2(0f - m_distance.z, m_distance.x)));
		num = Mathf.Atan2(m_distance.z, m_distance.x);
		transform.position = m_P0;
		transform.transform.localScale = new Vector3(10f, 10f, m_distance.magnitude / 1f);
		Quaternion rotation = default;
		if (!(m_distance.z > 0f))
		{
			Mathf.Atan2(m_distance.y, 0f - m_distance.z);
		}
		else
		{
			Mathf.Atan2(m_distance.y, m_distance.z);
		}
		rotation.eulerAngles = new Vector3(0f, 90f - 180f * num / MathF.PI, 0f);
		transform.rotation = rotation;
	}

	public void PlayAni()
	{
		if (m_ani != null)
		{
			m_ani.Play("New Animation", 0, 0f);
		}
		else if (TryGetComponent<Animator>(out m_ani))
		{
			m_ani.Play("New Animation", 0, 0f);
		}
	}
}
