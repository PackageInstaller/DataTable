namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/ChatLoopVerticalScrollRect")]
public class ChatLoopVerticalScrollRect : LoopVerticalScrollRect
{
	private const float VelocityRatio = 0.218f;

	protected float m_contentTop = -1f;

	protected float m_contentBottom = -1f;

	protected float ContentTop
	{
		get
		{
			if (m_contentTop >= 0f)
			{
				return m_contentTop;
			}
			m_contentTop = 0f;
			if (m_Content != null)
			{
				LayoutGroup component = m_Content.GetComponent<LayoutGroup>();
				if (component != null)
				{
					m_contentTop = component.padding.top;
				}
			}
			return m_contentTop;
		}
	}

	protected float ContentBottom
	{
		get
		{
			if (m_contentBottom >= 0f)
			{
				return m_contentBottom;
			}
			m_contentBottom = 0f;
			if (m_Content != null)
			{
				LayoutGroup component = m_Content.GetComponent<LayoutGroup>();
				if (component != null)
				{
					m_contentBottom = component.padding.bottom;
				}
			}
			return m_contentBottom;
		}
	}

	public void RefillCellsFromEnd(bool p1 = true)
	{
		if (p1)
		{
			RefillCellsFromEndWithScroll();
		}
		else
		{
			RefillCellsFromEndWithOutScroll();
		}
	}

	protected void RefillCellsFromEndWithOutScroll()
	{
		for (int num = content.childCount - 1; num >= 0; num--)
		{
			prefabPool.ReturnObjectToPool(content.GetChild(num).gameObject);
		}
		itemTypeEnd = totalCount;
		itemTypeStart = itemTypeEnd;
		RectTransform rectTransform;
		float num2;
		for (num2 = 0f; num2 <= viewRect.rect.height; num2 += GetSize(rectTransform))
		{
			if (itemTypeStart <= 0)
			{
				break;
			}
			if (totalCount <= 0)
			{
				break;
			}
			rectTransform = InstantiateNextItem(--itemTypeStart);
			rectTransform.SetAsFirstSibling();
			Canvas.ForceUpdateCanvases();
		}
		num2 += ContentTop;
		num2 += ContentBottom;
		if (num2 >= viewRect.rect.height)
		{
			m_Content.anchoredPosition = new Vector2(m_Content.anchoredPosition.x, num2 - viewRect.rect.height);
		}
		else
		{
			m_Content.anchoredPosition = new Vector2(m_Content.anchoredPosition.x, 0f);
		}
		m_Velocity = Vector2.zero;
	}

	protected void RefillCellsFromEndWithScroll()
	{
		for (int num = content.childCount - 1; num >= 0; num--)
		{
			prefabPool.ReturnObjectToPool(content.GetChild(num).gameObject);
		}
		itemTypeEnd = totalCount;
		itemTypeStart = itemTypeEnd;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = true;
		while (num3 <= viewRect.rect.height && itemTypeStart > 0 && totalCount > 0)
		{
			RectTransform rectTransform = InstantiateNextItem(--itemTypeStart);
			rectTransform.SetAsFirstSibling();
			Canvas.ForceUpdateCanvases();
			num2 += GetSize(rectTransform);
			if (flag)
			{
				flag = false;
			}
			else
			{
				num3 += GetSize(rectTransform);
			}
		}
		LayoutGroup component = m_Content.GetComponent<LayoutGroup>();
		if (component != null)
		{
			num3 += (float)component.padding.top;
			num3 += (float)component.padding.bottom;
		}
		if (num3 > viewRect.rect.height)
		{
			m_Content.anchoredPosition = new Vector2(m_Content.anchoredPosition.x, num3 - viewRect.rect.height);
			m_Velocity = new Vector2(0f, (num2 - num3) / 0.218f);
		}
		else if (num2 <= viewRect.rect.height)
		{
			m_Content.anchoredPosition = new Vector2(m_Content.anchoredPosition.x, 0f);
			m_Velocity = new Vector2(0f, 0f);
		}
		else
		{
			m_Content.anchoredPosition = new Vector2(m_Content.anchoredPosition.x, 0f);
			m_Velocity = new Vector2(0f, (num2 - viewRect.rect.height) / 0.218f);
		}
	}
}
