using System;
using DG.Tweening;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[RequireComponent(typeof(LScrollRect))]
public class LScrollRectAutoScroll : MonoBehaviour
{
	[Header("自动滚动的速度（归一化）")]
	public float normalizedSpeed = 0.5f;

	[Header("手动滑动后停止自动滚动")]
	public bool disableWhenDrag;

	[Header("翻页间隔时间")]
	public float spaceTime = 1f;

	[Header("每页item数量")]
	public int itemPerPage = 7;

	private LScrollRect m_ScrollRect;

	private bool m_Rewinding;

	private float curTime = float.MaxValue;

	private int index;

	private void Awake()
	{
		m_ScrollRect = GetComponent<LScrollRect>();
		LScrollRect scrollRect = m_ScrollRect;
		scrollRect.rectOnBeginDrag = (Action)Delegate.Combine(scrollRect.rectOnBeginDrag, new Action(RectOnBeginDrag));
	}

	private void OnEnable()
	{
		if (m_ScrollRect.totalCount <= itemPerPage)
		{
			enabled = false;
			return;
		}
		curTime = float.MaxValue;
		index = itemPerPage;
	}

	private void OnDestroy()
	{
		LScrollRect scrollRect = m_ScrollRect;
		scrollRect.rectOnBeginDrag = (Action)Delegate.Remove(scrollRect.rectOnBeginDrag, new Action(RectOnBeginDrag));
	}

	private void RectOnBeginDrag()
	{
		if (disableWhenDrag && enabled)
		{
			enabled = false;
		}
	}

	public float GetFullMoveTime()
	{
		return GetMoveTime(itemPerPage);
	}

	public float GetMoveTime(int pageIndex)
	{
		int num = Mathf.CeilToInt(((float)m_ScrollRect.totalCount - (float)pageIndex) / (float)itemPerPage);
		if (num > 0)
		{
			return (float)(num - 1) * spaceTime + (float)num * normalizedSpeed;
		}
		return 0f;
	}

	private void DoAnim()
	{
		float num = ((m_ScrollRect.direction == LScrollRect.Direction.Horizontal) ? m_ScrollRect.horizontalNormalizedPosition : m_ScrollRect.verticalNormalizedPosition);
		if (index + itemPerPage > m_ScrollRect.totalCount)
		{
			num = 1f;
			index = m_ScrollRect.totalCount;
		}
		else
		{
			index += itemPerPage;
			num = (float)(index - itemPerPage) / (float)(m_ScrollRect.totalCount - itemPerPage);
		}
		DOTween.To(PosGetter, PosSetter, num, normalizedSpeed);
		if (index >= m_ScrollRect.totalCount || num > 1f || Mathf.Approximately(num, 1f))
		{
			enabled = false;
		}
	}

	private void LateUpdate()
	{
		curTime += Time.deltaTime;
		if (curTime >= spaceTime)
		{
			curTime = 0f;
			DoAnim();
		}
	}

	private float PosGetter()
	{
		if (m_ScrollRect.direction == LScrollRect.Direction.Horizontal)
		{
			return m_ScrollRect.horizontalNormalizedPosition;
		}
		return m_ScrollRect.verticalNormalizedPosition;
	}

	private void PosSetter(float v)
	{
		if (m_ScrollRect.direction == LScrollRect.Direction.Horizontal)
		{
			m_ScrollRect.horizontalNormalizedPosition = v;
		}
		else
		{
			m_ScrollRect.verticalNormalizedPosition = v;
		}
	}
}
