using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class MusicGameLinesController : MonoBehaviour
{
	[SerializeField]
	private List<MusicGameLineConfig> m_Lines;

	private Vector3[] m_PositionsCache;

	public void Init()
	{
		m_PositionsCache = new Vector3[100];
		for (int i = 0; i < m_Lines.Count; i++)
		{
			m_Lines.get_Item(i).lineRenderer.positionCount = 100;
		}
	}

	public void Clear()
	{
		m_PositionsCache = null;
	}

	public void SetPositions(Vector3[] positions)
	{
		if (positions.Length != 100)
		{
			return;
		}
		for (int i = 0; i < m_Lines.Count; i++)
		{
			MusicGameLineConfig musicGameLineConfig = m_Lines.get_Item(i);
			for (int j = 0; j < 100; j++)
			{
				m_PositionsCache[j] = positions[j] + Vector3.up * musicGameLineConfig.lineOffsetY;
			}
			musicGameLineConfig.lineRenderer.SetPositions(m_PositionsCache);
		}
	}
}
