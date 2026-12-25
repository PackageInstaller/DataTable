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

	public void SetLinePosition(Vector3 p1, Vector3 p2, float p3 = 3f)
	{
		m_posData = new PosData
		{
			m_start = p1,
			m_end = p2,
			m_height = p3
		};
		Vector3 normalized = (p2 - p1).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.Cross(normalized, Vector3.up), normalized).normalized;
		Vector3 vector = 0.5f * (p2 + p1);
		m_Vectors[0] = p1;
		m_Vectors[1] = p1;
		m_Vectors[2] = 0.5f * (p1 + vector) + normalized2 * p3 * 0.8f;
		m_Vectors[3] = vector + normalized2 * p3;
		m_Vectors[4] = 0.5f * (vector + p2) + normalized2 * p3 * 0.8f;
		m_Vectors[5] = p2;
		m_Vectors[6] = p2;
	}

	public void SetLineRenderer(int p1 = 20)
	{
		InitLineRender();
		if (m_lineRenderer != null)
		{
			Vector3[] array = new Vector3[p1];
			for (int i = 0; i < p1; i++)
			{
				array[i] = CatmullRom._0024uQb(m_Vectors, (float)i / (float)p1);
			}
			m_lineRenderer.positionCount = p1;
			m_lineRenderer.SetPositions(array);
		}
	}

	public void SetLinePositionDirect(Vector3[] p1)
	{
		InitLineRender();
		if (!(m_lineRenderer == null))
		{
			m_lineRenderer.positionCount = p1.Length;
			m_lineRenderer.SetPositions(p1);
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
