using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScrollSnapCenter : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
{
	public float m_itemSize = 100f;

	public ScrollSnapDirection m_scrollSnapDir;

	public ScrollSnapPageType m_scrollSnapPageType;

	public float m_dragPercentage = 0.1f;

	private bool m_isSnaping;

	private Vector2 m_snapPosition;

	private int m_itemCount;

	private ScrollRect m_scrollRect;

	private int m_currentCenterIndex = -1;

	private Vector2 m_beginDragPosition;

	private Vector2 m_endFragPosition;

	public event Action<int> EventOnCenterItemChanged;

	public event Action EventOnEndDrag;

	private void Awake()
	{
		m_scrollRect = GetComponent<ScrollRect>();
	}

	private void LateUpdate()
	{
		if (m_scrollRect == null)
		{
			return;
		}
		if (m_isSnaping)
		{
			m_scrollRect.content.anchoredPosition = Vector3.Lerp(m_scrollRect.content.anchoredPosition, m_snapPosition, 10f * Time.deltaTime);
			if (Vector2.Distance(m_scrollRect.content.anchoredPosition, m_snapPosition) < 1f)
			{
				m_scrollRect.content.anchoredPosition = m_snapPosition;
				m_scrollRect.velocity = Vector2.zero;
				m_isSnaping = false;
			}
		}
		if (m_itemCount <= 0)
		{
			return;
		}
		int centerItemIndex = GetCenterItemIndex();
		if (centerItemIndex != m_currentCenterIndex)
		{
			m_currentCenterIndex = centerItemIndex;
			if (EventOnCenterItemChanged != null)
			{
				EventOnCenterItemChanged(centerItemIndex);
			}
		}
	}

	public void SetItemCount(int _1)
	{
		m_itemCount = _1;
		if (m_scrollRect != null)
		{
			if (m_scrollSnapDir == ScrollSnapDirection.Horizontal)
			{
				m_scrollRect.content.sizeDelta = new Vector2((float)(_1 - 1) * m_itemSize + m_scrollRect.viewport.rect.width, m_scrollRect.content.sizeDelta.y);
			}
			else
			{
				m_scrollRect.content.sizeDelta = new Vector2(m_scrollRect.content.sizeDelta.x, (float)(_1 - 1) * m_itemSize + m_scrollRect.viewport.rect.height);
			}
		}
	}

	public int GetItemCount()
	{
		return m_itemCount;
	}

	public Vector2 ComputeItemPosition(int _1)
	{
		if (m_scrollSnapDir == ScrollSnapDirection.Horizontal)
		{
			return new Vector2((float)_1 * m_itemSize + m_scrollRect.viewport.rect.width * 0.5f, 0f);
		}
		return new Vector2(0f, 0f - ((float)_1 * m_itemSize + m_scrollRect.viewport.rect.height * 0.5f));
	}

	public int GetCenterItemIndexUnclamped()
	{
		if (m_itemCount <= 0)
		{
			return 0;
		}
		if (m_scrollRect == null)
		{
			return 0;
		}
		int num = 0;
		if (m_scrollSnapDir == ScrollSnapDirection.Horizontal)
		{
			return Mathf.RoundToInt((0f - m_scrollRect.content.anchoredPosition.x) / m_itemSize);
		}
		return Mathf.RoundToInt(m_scrollRect.content.anchoredPosition.y / m_itemSize);
	}

	public int GetCenterItemIndex()
	{
		int num = GetCenterItemIndexUnclamped();
		if (num < 0)
		{
			num = 0;
		}
		if (num >= m_itemCount)
		{
			num = m_itemCount - 1;
		}
		return num;
	}

	public void Snap(int _1, bool _1 = true)
	{
		if (!(m_scrollRect == null))
		{
			Snap(ComputeSnapCenterPosition(_1));
			if (!_1)
			{
				m_scrollRect.content.anchoredPosition = m_snapPosition;
				m_isSnaping = false;
				LateUpdate();
			}
		}
	}

	private int GetItemIndexByDragDistance()
	{
		int num = m_currentCenterIndex;
		Vector2 vector = m_endFragPosition - m_beginDragPosition;
		if (m_scrollSnapDir == ScrollSnapDirection.Horizontal)
		{
			if (m_itemSize != 0f && Math.Abs(vector.x) / m_itemSize > m_dragPercentage)
			{
				if (vector.x > 0f)
				{
					num = m_currentCenterIndex - 1;
				}
				else if (vector.x < 0f)
				{
					num = m_currentCenterIndex + 1;
				}
			}
		}
		else if (m_scrollSnapDir == ScrollSnapDirection.Vertical && m_itemSize != 0f && Math.Abs(vector.y) / m_itemSize > m_dragPercentage)
		{
			if (vector.y > 0f)
			{
				num = m_currentCenterIndex + 1;
			}
			else if (vector.y < 0f)
			{
				num = m_currentCenterIndex - 1;
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		if (num >= m_itemCount)
		{
			num = m_itemCount - 1;
		}
		return num;
	}

	private Vector2 ComputeSnapCenterPosition(int _1)
	{
		if (m_scrollSnapDir == ScrollSnapDirection.Horizontal)
		{
			return new Vector2((float)_1 * (0f - m_itemSize), m_scrollRect.content.anchoredPosition.y);
		}
		return new Vector2(m_scrollRect.content.anchoredPosition.x, (float)_1 * m_itemSize);
	}

	private void Snap(Vector2 _1)
	{
		m_snapPosition = _1;
		m_scrollRect.velocity = Vector2.zero;
		m_isSnaping = true;
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		m_isSnaping = false;
		m_beginDragPosition = m_scrollRect.content.anchoredPosition;
	}

	public void OnEndDrag(PointerEventData _1)
	{
		m_endFragPosition = m_scrollRect.content.anchoredPosition;
		if (m_scrollSnapPageType == ScrollSnapPageType.HalfOfItem)
		{
			Snap(GetCenterItemIndex());
		}
		else
		{
			Snap(GetItemIndexByDragDistance());
		}
		if (EventOnEndDrag != null)
		{
			EventOnEndDrag();
		}
	}
}
