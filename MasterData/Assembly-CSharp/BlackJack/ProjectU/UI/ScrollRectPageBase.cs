using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectPageBase : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	protected bool m_isSlip2Back;

	private bool m_isDragging;

	private readonly List<float> m_pageNormalizedPositionList = new List<float>();

	private int m_currentPageIndex = -1;

	private float m_smoothMoveSpeed = 4f;

	public ScrollRect m_scrollRect;

	public int m_itemCountOnePage = 1;

	protected virtual float NormalizedPosition { get; set; }

	public int PageCount { get; protected set; }

	public int CurrentPageIndex => m_currentPageIndex;

	public event Action<int, int> EventOnPageChanged;

	public void Initialize(int _1)
	{
		m_scrollRect = transform.GetComponent<ScrollRect>();
		PageCount = Mathf.CeilToInt((float)_1 * 1f / (float)m_itemCountOnePage);
		if (PageCount != 0)
		{
			m_pageNormalizedPositionList.Clear();
			for (int i = 0; i < PageCount; i++)
			{
				float item = ((PageCount == 1) ? 0f : ((float)i / ((float)PageCount - 1f)));
				m_pageNormalizedPositionList.Add(item);
			}
		}
		OnEndDrag(null);
	}

	protected void Update()
	{
		if (IsNeedUpdateNormalizedPosition())
		{
			UpdateScrollRectNormalizedPosition(Time.deltaTime * m_smoothMoveSpeed);
		}
	}

	private bool IsNeedUpdateNormalizedPosition()
	{
		if (m_isDragging)
		{
			return false;
		}
		if (m_pageNormalizedPositionList.Count == 0)
		{
			return false;
		}
		if (Mathf.Abs(NormalizedPosition - m_pageNormalizedPositionList.get_Item(m_currentPageIndex)) < Mathf.Epsilon)
		{
			return false;
		}
		return true;
	}

	private void UpdateScrollRectNormalizedPosition(float _1)
	{
		float normalizedPosition = Mathf.Lerp(NormalizedPosition, m_pageNormalizedPositionList.get_Item(m_currentPageIndex), _1);
		NormalizedPosition = normalizedPosition;
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		m_isDragging = true;
	}

	public void OnDrag(PointerEventData _1)
	{
		m_isSlip2Back = _1.delta.x < 0f;
	}

	public void OnEndDrag(PointerEventData _1)
	{
		m_isDragging = false;
		int num = Mathf.Clamp(m_currentPageIndex, 0, m_pageNormalizedPositionList.Count - 1);
		if (m_isSlip2Back)
		{
			for (int i = 0; i < m_pageNormalizedPositionList.Count; i++)
			{
				if (m_pageNormalizedPositionList.get_Item(i) > NormalizedPosition)
				{
					num = i;
					break;
				}
			}
		}
		else
		{
			for (int num2 = m_pageNormalizedPositionList.Count - 1; num2 >= 0; num2--)
			{
				if (m_pageNormalizedPositionList.get_Item(num2) < NormalizedPosition)
				{
					num = num2;
					break;
				}
			}
		}
		if (num != m_currentPageIndex)
		{
			m_currentPageIndex = num;
			if (EventOnPageChanged != null)
			{
				EventOnPageChanged(m_pageNormalizedPositionList.Count, m_currentPageIndex);
			}
		}
	}
}
