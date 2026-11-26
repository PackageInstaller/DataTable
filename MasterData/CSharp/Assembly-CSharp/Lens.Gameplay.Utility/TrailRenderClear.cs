using UnityEngine;

namespace Lens.Gameplay.Utility;

[ExecuteInEditMode]
public class TrailRenderClear : MonoBehaviour
{
	private TrailRenderer[] m_list;

	private void OnDisable()
	{
		if (Application.isPlaying && m_list != null)
		{
			for (int i = 0; i < m_list.Length; i++)
			{
				m_list[i].Clear();
			}
		}
	}

	private void OnEnable()
	{
		if (m_list == null)
		{
			m_list = GetComponentsInChildren<TrailRenderer>();
		}
	}
}
