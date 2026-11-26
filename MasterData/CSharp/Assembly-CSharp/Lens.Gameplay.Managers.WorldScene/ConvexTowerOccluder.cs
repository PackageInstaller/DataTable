using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ConvexTowerOccluder : MonoBehaviour
{
	[Serializable]
	public class Window
	{
		public int index;

		public Rect rect;
	}

	public List<Vector2> m_Points = new List<Vector2>();

	public float m_Height = 1f;

	public List<Vector3> m_ExtraPoints = new List<Vector3>();

	public List<Window> m_Window = new List<Window>();

	public bool m_Static = true;

	public bool m_UndergroundBottom;

	[HideInInspector]
	public int[] m_HullTriangle;

	[HideInInspector]
	public int[] m_Edge;

	private Occluder m_ConvexOccluder;

	private void Awake()
	{
		if (m_Points.Count < 3)
		{
			enabled = false;
			return;
		}
		Vector3[] array = new Vector3[m_Points.Count * 2 + m_ExtraPoints.Count];
		for (int i = 0; i < m_Points.Count; i++)
		{
			array[i] = new Vector3(m_Points.get_Item(i).x, 0f, m_Points.get_Item(i).y);
			array[i + m_Points.Count] = array[i] + Vector3.up * m_Height;
		}
		for (int j = 0; j < m_ExtraPoints.Count; j++)
		{
			array[m_Points.Count * 2 + j] = m_ExtraPoints.get_Item(j);
		}
		m_ConvexOccluder = new Occluder();
		if (m_Window.Count > 0)
		{
			int[] array2 = new int[m_Window.Count];
			Rect[] array3 = new Rect[m_Window.Count];
			for (int k = 0; k < array2.Length; k++)
			{
				array2[k] = m_Window.get_Item(k).index;
				array3[k] = m_Window.get_Item(k).rect;
			}
			m_ConvexOccluder.SetTowerVolumeWithWindow(m_Points.ToArray(), Vector3.zero, m_Height, transform.localToWorldMatrix, array2, array3, m_UndergroundBottom);
		}
		else
		{
			m_ConvexOccluder.SetVolume(array, m_HullTriangle, m_Edge, transform.localToWorldMatrix, m_UndergroundBottom);
		}
		if (!m_Static)
		{
			m_ConvexOccluder.SetTransform(transform);
		}
	}

	private void OnEnable()
	{
		if (m_ConvexOccluder != null)
		{
			m_ConvexOccluder.Enable();
		}
	}

	private void OnDisable()
	{
		if (m_ConvexOccluder != null)
		{
			m_ConvexOccluder.Disable();
		}
	}
}
