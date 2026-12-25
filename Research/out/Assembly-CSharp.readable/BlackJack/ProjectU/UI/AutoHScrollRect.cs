using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AutoHScrollRect : LoopHorizontalScrollRectV1
{
	[Flags]
	public enum EDragDir
	{
		None = 0,
		Left = 1,
		Right = 2,
		Up = Left | Right,
		Down = 4,
		HNone = Left | Down,
		VNone = Right | Down
	}

	[Header("只有当Drag距离超出此比例才认定Drag有方向")]
	[SerializeField]
	private float m_dragDirThreshold = 0.001f;

	private Vector2 m_startDragPos;

	private Vector2 m_endDragPos;

	private EDragDir m_dragDir;

	private int m_oldCount = -1;

	private int m_oldItemStart = -1;

	private int m_oldItemEnd = -1;

	public EDragDir DragDir => m_dragDir;

	public event Action<int> EventOnItemStartChanged;

	public event Action EventOnBeginDrag;

	public event Action EventOnEndDrag;

	public override void OnBeginDrag(PointerEventData p1)
	{
		base.OnBeginDrag(p1);
		m_startDragPos = p1.position;
		m_dragDir = EDragDir.None;
		if (EventOnBeginDrag != null)
		{
			EventOnBeginDrag();
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		m_endDragPos = p1.position;
		UpdateHDragDir();
		if (EventOnEndDrag != null)
		{
			EventOnEndDrag();
		}
	}

	private void UpdateHDragDir()
	{
		float num = m_endDragPos.x - m_startDragPos.x;
		float x = GetItemBound().size.x;
		x = ((x == 0f) ? float.MaxValue : x);
		if (x * m_dragDirThreshold < Mathf.Abs(num))
		{
			if (num > 0f)
			{
				m_dragDir |= EDragDir.Right;
			}
			else
			{
				m_dragDir |= EDragDir.Left;
			}
		}
	}

	[UsedImplicitly]
	private void Update()
	{
		int num = itemTypeEnd - itemTypeStart;
		if (m_oldItemStart != itemTypeStart || m_oldItemEnd != itemTypeEnd || m_oldCount != num)
		{
			m_oldCount = num;
			if (EventOnItemStartChanged != null)
			{
				EventOnItemStartChanged(GetCenterIndex());
				m_oldItemStart = itemTypeStart;
				m_oldItemEnd = itemTypeEnd;
			}
		}
	}
}
