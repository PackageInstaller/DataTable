using System.Collections.Generic;
using UnityEngine;

public class IndoorVisiableManager : MonoBehaviour
{
	[SerializeField]
	private List<IndoorVisiableController> m_Controllers;

	[SerializeField]
	public bool[] m_VisiableBake;

	[SerializeField]
	private bool m_CanRegister = true;

	private bool[] m_CurrentInfo;

	private bool[] m_SwitchInfo;

	private bool m_IsFixedFrame;

	private Camera m_MainCamera;

	public bool GetBakedData(int selfIndex, int targetIndex)
	{
		return m_VisiableBake[selfIndex * m_Controllers.Count + targetIndex];
	}

	private void Awake()
	{
		m_CurrentInfo = new bool[m_Controllers.Count];
		m_SwitchInfo = new bool[m_Controllers.Count];
	}

	public void SetCurrentVisiable(int index, bool visiable)
	{
		m_IsFixedFrame = true;
		m_CurrentInfo[index] = visiable;
	}

	private void SetVisiableAll()
	{
		bool flag = false;
		for (int i = 0; i < m_Controllers.Count; i++)
		{
			if (!m_CurrentInfo[i])
			{
				continue;
			}
			flag = true;
			for (int j = 0; j < m_Controllers.Count; j++)
			{
				if (GetBakedData(i, j))
				{
					m_SwitchInfo[j] = true;
				}
			}
		}
		if (!flag)
		{
			for (int k = 0; k < m_Controllers.Count; k++)
			{
				if (GetBakedData(m_Controllers.Count, k))
				{
					m_SwitchInfo[k] = true;
				}
			}
		}
		for (int l = 0; l < m_Controllers.Count; l++)
		{
			if (m_SwitchInfo[l])
			{
				if (!IsVisiable(m_Controllers.get_Item(l).BoundsVertex))
				{
					m_SwitchInfo[l] = false;
				}
				m_Controllers.get_Item(l).SetRenderersVisiable(m_SwitchInfo[l]);
				m_SwitchInfo[l] = false;
			}
			else
			{
				m_Controllers.get_Item(l).SetRenderersVisiable(m_SwitchInfo[l]);
			}
		}
	}

	private void Update()
	{
		if (m_IsFixedFrame && !m_CanRegister)
		{
			if (m_MainCamera == null)
			{
				m_MainCamera = Camera.main;
			}
			m_IsFixedFrame = false;
			SetVisiableAll();
		}
	}

	private bool IsVisiable(Vector3[] boundsVertex)
	{
		for (int i = 0; i < boundsVertex.Length; i++)
		{
			if (IsVertexVisible(boundsVertex[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsVertexVisible(Vector3 vertex)
	{
		Vector3 vector = m_MainCamera.WorldToViewportPoint(vertex);
		if (vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f)
		{
			return vector.z > 0f;
		}
		return false;
	}
}
