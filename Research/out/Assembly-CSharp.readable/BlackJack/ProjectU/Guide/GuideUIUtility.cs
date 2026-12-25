using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.Guide;

public static class GuideUIUtility
{
	private static Vector3[] m_corners = new Vector3[4];

	private static List<Vector3> m_vertexList = new List<Vector3>();

	private static List<Transform> m_tempTransList = new List<Transform>();

	private static List<Transform> m_tempTransList2 = new List<Transform>();

	public static void GetScreenMinMax(RectTransform p1, Camera p2, out Vector2 p3, out Vector2 p4)
	{
		p1.GetWorldCorners(m_corners);
		p3 = new Vector2(float.MaxValue, float.MaxValue);
		p4 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < m_corners.Length; i++)
		{
			Vector2 lhs = RectTransformUtility.WorldToScreenPoint(p2, m_corners[i]);
			p3 = Vector2.Min(lhs, p3);
			p4 = Vector2.Max(lhs, p4);
		}
	}

	public static void GetScreenMinMax(List<Vector3> p1, Camera p2, out Vector2 p3, out Vector2 p4)
	{
		p3 = new Vector2(float.MaxValue, float.MaxValue);
		p4 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < p1.Count; i++)
		{
			Vector2 lhs = p2.WorldToScreenPointByScreenSize(p1.get_Item(i));
			p3 = Vector2.Min(lhs, p3);
			p4 = Vector2.Max(lhs, p4);
		}
	}

	public static void GetScreenMinMax(Bounds p1, Camera p2, out Vector2 p3, out Vector2 p4)
	{
		m_vertexList.Clear();
		AddBoundVertex(p1, p2: true, p3: true, p4: true);
		AddBoundVertex(p1, p2: true, p3: true, p4: false);
		AddBoundVertex(p1, p2: true, p3: false, p4: true);
		AddBoundVertex(p1, p2: true, p3: false, p4: false);
		AddBoundVertex(p1, p2: false, p3: true, p4: true);
		AddBoundVertex(p1, p2: false, p3: true, p4: false);
		AddBoundVertex(p1, p2: false, p3: false, p4: true);
		AddBoundVertex(p1, p2: false, p3: false, p4: false);
		GetScreenMinMax(m_vertexList, p2, out p3, out p4);
	}

	public static Vector2 GetScreenRate(Vector2 p1)
	{
		return new Vector2(p1.x / (float)Screen.width, p1.y / (float)Screen.height);
	}

	private static void AddBoundVertex(Bounds p1, bool p2, bool p3, bool p4)
	{
		float x = (p2 ? p1.min.x : p1.max.x);
		float y = (p3 ? p1.min.y : p1.max.y);
		float z = (p4 ? p1.min.z : p1.max.z);
		m_vertexList.Add(new Vector3(x, y, z));
	}

	public static Transform GetHandlerChild(Transform p1)
	{
		m_tempTransList.Add(p1);
		while (m_tempTransList.Count > 0)
		{
			for (int i = 0; i < m_tempTransList.Count; i++)
			{
				Transform transform = m_tempTransList.get_Item(i);
				if (transform.GetComponent<IEventSystemHandler>() != null)
				{
					m_tempTransList.Clear();
					m_tempTransList2.Clear();
					return transform;
				}
				for (int j = 0; j < transform.childCount; j++)
				{
					m_tempTransList2.Add(transform.GetChild(j));
				}
			}
			m_tempTransList.Clear();
			m_tempTransList.AddRange(m_tempTransList2);
			m_tempTransList2.Clear();
		}
		m_tempTransList.Clear();
		m_tempTransList2.Clear();
		return null;
	}
}
