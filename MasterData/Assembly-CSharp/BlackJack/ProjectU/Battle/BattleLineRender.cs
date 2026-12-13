using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleLineRender : MonoBehaviour
{
	public struct PosData
	{
		public Vector3 m_start;

		public Vector3 m_end;

		public float m_height;
	}

	private LineRenderer m_lineRenderer;

	private Vector3[] m_Vectors = new Vector3[7];

	public PosData m_posData;

	public int m_fromId;

	public int m_toId;

	private void Start()
	{
		InitLineRender();
	}

	public void SetLinePosition(Vector3 _1, Vector3 _1, float _1 = 3f)
	{
		m_posData = new PosData
		{
			m_start = _1,
			m_end = _1,
			m_height = _1
		};
		Vector3 normalized = (_1 - _1).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.Cross(normalized, Vector3.up), normalized).normalized;
		Vector3 vector = 0.5f * (_1 + _1);
		m_Vectors[0] = _1;
		m_Vectors[1] = _1;
		m_Vectors[2] = 0.5f * (_1 + vector) + normalized2 * _1 * 0.8f;
		m_Vectors[3] = vector + normalized2 * _1;
		m_Vectors[4] = 0.5f * (vector + _1) + normalized2 * _1 * 0.8f;
		m_Vectors[5] = _1;
		m_Vectors[6] = _1;
	}

	public void SetLineRenderer(int _1 = 20)
	{
		InitLineRender();
		if (m_lineRenderer != null)
		{
			Vector3[] array = new Vector3[_1];
			for (int i = 0; i < _1; i++)
			{
				array[i] = CatmullRom._0024Mqb(m_Vectors, (float)i / (float)_1);
			}
			m_lineRenderer.positionCount = _1;
			m_lineRenderer.SetPositions(array);
		}
	}

	public void SetLinePositionDirect(Vector3[] _1)
	{
		InitLineRender();
		if (!(m_lineRenderer == null))
		{
			m_lineRenderer.positionCount = _1.Length;
			m_lineRenderer.SetPositions(_1);
		}
	}

	private void InitLineRender()
	{
		if (!(m_lineRenderer != null))
		{
			m_lineRenderer = GetComponent<LineRenderer>();
			if (m_lineRenderer == null)
			{
				m_lineRenderer = GetComponentInChildren<LineRenderer>();
			}
		}
	}
}
