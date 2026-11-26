using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PositionFillBar : MonoBehaviour
{
	public RectTransform bar;

	public float max;

	private float m_max;

	private Vector2 m_size;

	public float height = 18f;

	private void Start()
	{
		m_max = bar.sizeDelta.x;
		if (m_max == 0f)
		{
			m_max = max;
		}
		if (bar.sizeDelta.y == 0f)
		{
			bar.sizeDelta = new Vector2(m_max, height);
		}
		m_size = bar.sizeDelta;
	}

	public void Refresh(float fillAmount)
	{
		float num = m_max * fillAmount;
		m_size.x = num;
		bar.sizeDelta = m_size;
		Vector2 anchoredPosition = bar.anchoredPosition;
		anchoredPosition.x = (num - m_max) / 2f;
		bar.anchoredPosition = anchoredPosition;
	}

	private void Update()
	{
	}
}
