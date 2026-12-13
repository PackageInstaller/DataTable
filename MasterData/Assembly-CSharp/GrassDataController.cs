using System;
using System.Collections.Generic;
using UnityEngine;

public class GrassDataController : MonoBehaviour
{
	public List<GrassData> m_grassDatas = new List<GrassData>();

	public Transform m_characterRoot;

	public GameObject m_grassRoot;

	public float m_range = 2f;

	private Color[] m_vertColors;

	private float m_dirMoveDeltaTime;

	private void Start()
	{
		m_grassRoot = gameObject;
		m_vertColors = m_grassRoot.GetComponent<MeshFilter>().mesh.colors;
		m_characterRoot = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
		m_characterRoot.position = Vector3.zero;
		m_characterRoot.localScale = Vector3.one * 0.5f;
	}

	private void Update()
	{
		SetPoint(m_characterRoot.transform.position);
	}

	private void LateUpdate()
	{
		foreach (GrassData grassData in m_grassDatas)
		{
			for (int i = 0; i < 12; i++)
			{
				m_vertColors[grassData.Index * 12 + i].g = grassData.Dir;
				m_vertColors[grassData.Index * 12 + i].b = grassData.Weight;
			}
		}
		m_grassRoot.GetComponent<MeshFilter>().mesh.colors = m_vertColors;
	}

	public void SetPoint(Vector3 _1)
	{
		foreach (GrassData grassData in m_grassDatas)
		{
			float num = (_1.x - grassData.Position.x) * (_1.x - grassData.Position.x) + (_1.z - grassData.Position.z) * (_1.z - grassData.Position.z);
			if (num < m_range)
			{
				grassData.Weight = 1f - num / m_range;
				if (m_dirMoveDeltaTime < 0.2f)
				{
					m_dirMoveDeltaTime += Time.deltaTime;
					continue;
				}
				m_dirMoveDeltaTime -= 0.2f;
				Vector3 vector = grassData.Position - _1;
				Vector2 vector2 = new Vector2(vector.x, vector.z);
				float num2 = Mathf.Atan2(vector2.normalized.y, vector2.normalized.x) * 180f / (float)Math.PI;
				num2 -= 90f;
				if (num2 < 0f)
				{
					num2 += 360f;
				}
				grassData.Dir = 1f - num2 / 360f;
			}
			else
			{
				grassData.Weight = 0f;
			}
		}
	}

	public void SetGrassData(List<GrassData> _1)
	{
		m_grassDatas = _1;
	}
}
