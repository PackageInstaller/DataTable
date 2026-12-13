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

	public static void GetScreenMinMax(RectTransform _1, Camera _1, out Vector2 _1, out Vector2 _1)
	{
		_1.GetWorldCorners(m_corners);
		_1 = new Vector2(float.MaxValue, float.MaxValue);
		_1 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < m_corners.Length; i++)
		{
			Vector2 lhs = RectTransformUtility.WorldToScreenPoint(_1, m_corners[i]);
			_1 = Vector2.Min(lhs, _1);
			_1 = Vector2.Max(lhs, _1);
		}
	}

	public static void GetScreenMinMax(List<Vector3> _1, Camera _1, out Vector2 _1, out Vector2 _1)
	{
		_1 = new Vector2(float.MaxValue, float.MaxValue);
		_1 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < _1.Count; i++)
		{
			Vector2 lhs = _1.WorldToScreenPointByScreenSize(_1.get_Item(i));
			_1 = Vector2.Min(lhs, _1);
			_1 = Vector2.Max(lhs, _1);
		}
	}

	public static void GetScreenMinMax(Bounds _1, Camera _1, out Vector2 _1, out Vector2 _1)
	{
		m_vertexList.Clear();
		AddBoundVertex(_1, true, true, true);
		AddBoundVertex(_1, true, true, false);
		AddBoundVertex(_1, true, false, true);
		AddBoundVertex(_1, true, false, false);
		AddBoundVertex(_1, false, true, true);
		AddBoundVertex(_1, false, true, false);
		AddBoundVertex(_1, false, false, true);
		AddBoundVertex(_1, false, false, false);
		GetScreenMinMax(m_vertexList, _1, out _1, out _1);
	}

	public static Vector2 GetScreenRate(Vector2 _1)
	{
		return new Vector2(_1.x / (float)Screen.width, _1.y / (float)Screen.height);
	}

	private static void AddBoundVertex(Bounds _1, bool _1, bool _1, bool _1)
	{
		float x = (_1 ? _1.min.x : _1.max.x);
		float y = (_1 ? _1.min.y : _1.max.y);
		float z = (_1 ? _1.min.z : _1.max.z);
		m_vertexList.Add(new Vector3(x, y, z));
	}

	public static Transform GetHandlerChild(Transform _1)
	{
		m_tempTransList.Add(_1);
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
