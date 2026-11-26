using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class SimpleOccluder : MonoBehaviour
{
	public enum Type
	{
		FromCollider,
		FromMeshFilter,
		SimpleBox,
		SimpleCylinder,
		FromCustomMesh
	}

	public Type m_Type = Type.SimpleBox;

	[HideInInspector]
	public Vector3[] m_ConvexHullVertices;

	[HideInInspector]
	public int[] m_ConvexHullTriangles;

	[HideInInspector]
	public int[] m_ConvexHullEdge;

	public Vector3 m_Center = Vector3.zero;

	public Vector3 m_Size = Vector3.one;

	public Vector3 m_Offset = Vector3.zero;

	[Range(4f, 10f)]
	public int m_Segment = 6;

	public float m_Height = 1f;

	public float m_Radius = 0.5f;

	public Mesh m_CustomMesh;

	[Range(4f, 32f)]
	public int m_LimitConvexVertex = 16;

	[Range(0f, 0.2f)]
	public float m_InnerDepth = 0.01f;

	private Occluder m_Occluder;

	private void Awake()
	{
		if (m_Type == Type.FromCollider)
		{
			BoxCollider component = GetComponent<BoxCollider>();
			if (component != null)
			{
				SetBoxOccluder(component.center, component.size);
				return;
			}
			CapsuleCollider component2 = GetComponent<CapsuleCollider>();
			if (component2 != null)
			{
				SetCylinder(component2.center, component2.radius, component2.height - component2.radius * 2f, m_Segment);
				return;
			}
		}
		if (m_Type == Type.SimpleBox)
		{
			SetBoxOccluder(m_Center, m_Size);
		}
		else if (m_Type == Type.SimpleCylinder)
		{
			SetCylinder(m_Center, m_Radius, m_Height, m_Segment);
		}
		else if (m_ConvexHullVertices != null && m_ConvexHullVertices.Length != 0)
		{
			m_Occluder = new Occluder();
			m_Occluder.SetVolume(m_ConvexHullVertices, m_ConvexHullTriangles, m_ConvexHullEdge, transform.localToWorldMatrix);
			m_Occluder.SetTransform(transform);
		}
	}

	private void SetBoxOccluder(Vector3 center, Vector3 size)
	{
		m_Occluder = new Occluder();
		m_Occluder.SetBoxVolume(new Bounds(center, size), transform.localToWorldMatrix);
		m_Occluder.SetTransform(transform);
	}

	private void SetCylinder(Vector3 center, float radius, float height, int segment)
	{
		Vector2[] array = new Vector2[segment];
		for (int i = 0; i < segment; i++)
		{
			float f = (float)i * MathF.PI * 2f / (float)m_Segment;
			array[i] = new Vector3(Mathf.Cos(f), Mathf.Sin(f)) * radius;
		}
		m_Occluder = new Occluder();
		m_Occluder.SetTowerVolume(array, center - Vector3.up * height * 0.5f, height, transform.localToWorldMatrix);
		m_Occluder.SetTransform(transform);
	}

	private void OnEnable()
	{
		if (m_Occluder != null)
		{
			m_Occluder.Enable();
		}
	}

	private void OnDisable()
	{
		if (m_Occluder != null)
		{
			m_Occluder.Disable();
		}
	}
}
