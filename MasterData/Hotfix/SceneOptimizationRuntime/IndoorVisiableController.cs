using System.Collections.Generic;
using UnityEngine;

public class IndoorVisiableController : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private List<MeshRenderer> m_IndoorRenderers;

	private bool m_LastVisiable = true;

	[SerializeField]
	private bool m_Inited;

	[SerializeField]
	private BoxCollider m_Collider;

	private Vector3 m_CameraPosition;

	[SerializeField]
	private IndoorVisiableManager m_Manager;

	[SerializeField]
	private int m_Index;

	private Vector3[] m_BoundsVertex;

	public Vector3[] BoundsVertex
	{
		get
		{
			if (m_BoundsVertex == null)
			{
				Vector3 vector = m_Collider.size * 0.5f;
				Transform transform = m_Collider.transform;
				m_BoundsVertex = new Vector3[8]
				{
					transform.TransformPoint(m_Collider.center + new Vector3(0f - vector.x, 0f - vector.y, 0f - vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(vector.x, 0f - vector.y, 0f - vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(0f - vector.x, vector.y, 0f - vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(0f - vector.x, 0f - vector.y, vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(vector.x, vector.y, 0f - vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(0f - vector.x, vector.y, vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(vector.x, 0f - vector.y, vector.z)),
					transform.TransformPoint(m_Collider.center + new Vector3(vector.x, vector.y, vector.z))
				};
			}
			return m_BoundsVertex;
		}
	}

	public void SetRenderersVisiable(bool visiable)
	{
		if (visiable == m_LastVisiable || m_IndoorRenderers.Count == 0)
		{
			return;
		}
		foreach (MeshRenderer indoorRenderer in m_IndoorRenderers)
		{
			indoorRenderer.SetForceRenderingOff(!visiable);
		}
		m_LastVisiable = visiable;
	}

	private void Awake()
	{
		SetRenderersVisiable(visiable: false);
	}

	private void FixedUpdate()
	{
		if (m_Inited && Camera.main != null)
		{
			m_CameraPosition = Camera.main.transform.position;
			m_Manager.SetCurrentVisiable(m_Index, PointInOBB(m_CameraPosition, m_Collider));
		}
	}

	private bool PointInOBB(Vector3 point, BoxCollider box)
	{
		point = box.transform.InverseTransformPoint(point) - box.center;
		float num = box.size.x * 0.5f;
		float num2 = box.size.y * 0.5f;
		float num3 = box.size.z * 0.5f;
		if (point.x < num && point.x > 0f - num && point.y < num2 && point.y > 0f - num2 && point.z < num3 && point.z > 0f - num3)
		{
			return true;
		}
		return false;
	}
}
