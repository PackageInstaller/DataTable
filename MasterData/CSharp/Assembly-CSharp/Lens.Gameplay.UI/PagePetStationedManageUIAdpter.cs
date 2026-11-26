using UnityEngine;

namespace Lens.Gameplay.UI;

public class PagePetStationedManageUIAdpter : MonoBehaviour
{
	public RectTransform adapter;

	public float height;

	public float offset;

	public float fixedOffset;

	private float m_LastAdapterHeight;

	private void Update()
	{
		if (!((double)Mathf.Abs(m_LastAdapterHeight - adapter.rect.height) < 0.1))
		{
			m_LastAdapterHeight = adapter.rect.height;
			if (m_LastAdapterHeight > height)
			{
				adapter.anchoredPosition = new Vector2(adapter.anchoredPosition.x, m_LastAdapterHeight / 2f - offset);
			}
			else
			{
				adapter.anchoredPosition = new Vector2(adapter.anchoredPosition.x, fixedOffset);
			}
		}
	}
}
