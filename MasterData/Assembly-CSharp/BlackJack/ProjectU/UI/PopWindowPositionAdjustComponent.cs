using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PopWindowPositionAdjustComponent : MonoBehaviour
{
	private RectTransform m_rootRect;

	private RectTransform m_parentRect;

	public void Init(Vector2 _1, GameObject _1 = null)
	{
		m_rootRect = gameObject.GetComponent<RectTransform>();
		if (_1 == null)
		{
			m_parentRect = gameObject.transform.parent.GetComponent<RectTransform>();
		}
		else
		{
			m_parentRect = _1.GetComponent<RectTransform>();
		}
		m_rootRect.pivot = _1;
	}

	public void AdjustPosition(GameObject _1)
	{
		gameObject.SetActiveSafely(_1: true);
		Vector3 position = _1.transform.position;
		m_rootRect.position = position;
		_ = gameObject.transform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rootRect);
		if (m_rootRect.anchoredPosition.y + m_rootRect.rect.height * (1f - m_rootRect.pivot.y) > m_parentRect.rect.height * 1f / 2f)
		{
			m_rootRect.anchoredPosition = new Vector2(m_rootRect.anchoredPosition.x, m_parentRect.rect.height * 1f / 2f - m_rootRect.rect.height * (1f - m_rootRect.pivot.y));
		}
		else if (m_rootRect.anchoredPosition.y - m_rootRect.rect.height * m_rootRect.pivot.y < (0f - m_parentRect.rect.height) * 1f / 2f)
		{
			m_rootRect.anchoredPosition = new Vector2(m_rootRect.anchoredPosition.x, (0f - m_parentRect.rect.height) * 1f / 2f + m_rootRect.rect.height * m_rootRect.pivot.y);
		}
		if (m_rootRect.anchoredPosition.x + m_rootRect.rect.width * (1f - m_rootRect.pivot.x) > m_parentRect.rect.width * 1f / 2f)
		{
			m_rootRect.anchoredPosition = new Vector2(m_parentRect.rect.width * 1f / 2f - m_rootRect.rect.width * (1f - m_rootRect.pivot.x), m_rootRect.anchoredPosition.y);
		}
		else if (m_rootRect.anchoredPosition.x - m_rootRect.rect.width * m_rootRect.pivot.x < (0f - m_parentRect.rect.width) * 1f / 2f)
		{
			m_rootRect.anchoredPosition = new Vector2((0f - m_parentRect.rect.width) * 1f / 2f + m_rootRect.rect.width * m_rootRect.pivot.x, m_rootRect.anchoredPosition.y);
		}
	}

	public void AdjustPositionByCamera(GameObject _1)
	{
		Camera componentInParent = gameObject.transform.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			gameObject.SetActiveSafely(_1: true);
			Vector3 position = _1.transform.position;
			m_rootRect.position = position;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rootRect);
			Vector3 position2 = componentInParent.WorldToScreenPoint(m_rootRect.position);
			int pixelHeight = componentInParent.pixelHeight;
			int pixelWidth = componentInParent.pixelWidth;
			position2.x -= pixelWidth / 2;
			position2.y -= pixelHeight / 2;
			if (position2.y + m_rootRect.rect.height * (1f - m_rootRect.pivot.y) > (float)pixelHeight * 1f / 2f)
			{
				position2 = new Vector2(position2.x, (float)pixelHeight * 1f / 2f - m_rootRect.rect.height * (1f - m_rootRect.pivot.y));
			}
			else if (position2.y - m_rootRect.rect.height * m_rootRect.pivot.y < (float)(-pixelHeight) * 1f / 2f)
			{
				position2 = new Vector2(position2.x, (float)(-pixelHeight) * 1f / 2f + m_rootRect.rect.height * m_rootRect.pivot.y);
			}
			if (position2.x + m_rootRect.rect.width * (1f - m_rootRect.pivot.x) > (float)pixelWidth * 1f / 2f)
			{
				position2 = new Vector2((float)pixelWidth * 1f / 2f - m_rootRect.rect.width * (1f - m_rootRect.pivot.x), position2.y);
			}
			else if (position2.x - m_rootRect.rect.width * m_rootRect.pivot.x < (float)(-pixelWidth) * 1f / 2f)
			{
				position2 = new Vector2((float)(-pixelWidth) * 1f / 2f + m_rootRect.rect.width * m_rootRect.pivot.x, position2.y);
			}
			position2.x += pixelWidth / 2;
			position2.y += pixelHeight / 2;
			Vector3 position3 = componentInParent.ScreenToWorldPoint(position2);
			position3.z = position.z;
			m_rootRect.position = position3;
		}
	}
}
