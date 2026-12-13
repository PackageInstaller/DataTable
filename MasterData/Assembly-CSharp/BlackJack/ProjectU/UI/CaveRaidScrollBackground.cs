using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidScrollBackground : MonoBehaviour
{
	[SerializeField]
	private GameObject m_prefab;

	[SerializeField]
	private int m_count = 3;

	[SerializeField]
	private float m_scale = 1f;

	[SerializeField]
	private float m_cellSize = 20f;

	[SerializeField]
	private float m_protectSize = 10f;

	[SerializeField]
	private int m_protectCount = 1;

	private float m_curPos;

	private int m_curCenterCellIndex;

	private List<GameObject> m_cellList = new List<GameObject>();

	private int m_showingCellMinIndex;

	private int m_showingCellMaxIndex;

	public void Init()
	{
		m_prefab.SetActive(value: true);
		for (int i = 0; i < m_count; i++)
		{
			GameObject item = GameObjectInstanteUtil.Instantiate(m_prefab, transform);
			m_cellList.Add(item);
		}
		m_prefab.SetActive(value: false);
		m_showingCellMinIndex = -(m_cellList.Count - 1) / 2;
		m_showingCellMaxIndex = m_showingCellMinIndex + m_cellList.Count - 1;
		m_curCenterCellIndex = 0;
		SetPos(0f);
	}

	public void Move(float _1)
	{
		SetPos(m_curPos + _1);
	}

	public void SetPos(float _1)
	{
		m_curPos = _1;
		_1 *= m_scale;
		float localPos = GetLocalPos(_1, m_curCenterCellIndex);
		if (localPos > m_protectSize)
		{
			m_curCenterCellIndex += Mathf.CeilToInt((localPos - m_protectSize) / m_cellSize);
		}
		else if (localPos <= 0f - m_protectSize)
		{
			m_curCenterCellIndex += Mathf.CeilToInt((localPos + m_protectSize) / m_cellSize);
		}
		CalcPosInfo(_1, out var _2, out var _3);
		if (_2 - m_protectCount < m_showingCellMinIndex)
		{
			m_showingCellMaxIndex = _2 - m_protectCount + (m_cellList.Count - 1);
			m_showingCellMinIndex = _2 - m_protectCount;
		}
		else if (_2 + m_protectCount > m_showingCellMaxIndex)
		{
			m_showingCellMinIndex = _2 + m_protectCount - (m_cellList.Count - 1);
			m_showingCellMaxIndex = _2 + m_protectCount;
		}
		for (int i = m_showingCellMinIndex; i <= m_showingCellMaxIndex; i++)
		{
			int index = Repeat(i, m_cellList.Count);
			GameObject gameObject = m_cellList.get_Item(index);
			float num = (float)(i - m_curCenterCellIndex) * m_cellSize + _3;
			gameObject.transform.position = new Vector3(0f - num, gameObject.transform.position.y, gameObject.transform.position.z);
		}
	}

	private void CalcPosInfo(float _1, out int _1, out float _1)
	{
		_1 = Mathf.CeilToInt((_1 - m_cellSize / 2f) / m_cellSize);
		_1 = GetLocalPos(_1, _1);
	}

	private float GetLocalPos(float _1, int _1)
	{
		return _1 - (float)_1 * m_cellSize;
	}

	public int Repeat(int _1, int _1)
	{
		int num = _1 % _1;
		if (num < 0)
		{
			num += _1;
		}
		return num;
	}
}
