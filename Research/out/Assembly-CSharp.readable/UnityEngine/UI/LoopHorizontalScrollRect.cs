using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/LoopHorizontalScrollRect")]
public class LoopHorizontalScrollRect : LoopScrollRect
{
	protected override float GetSize(RectTransform p1)
	{
		return LayoutUtility.GetPreferredWidth(p1) + contentSpacing;
	}

	protected override float GetDimension(Vector2 p1)
	{
		return p1.x;
	}

	protected override Vector2 GetVector(float p1)
	{
		return new Vector2(0f - p1, 0f);
	}

	protected override void Awake()
	{
		base.Awake();
		directionSign = 1;
		if (content != null)
		{
			GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
			if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedRowCount)
			{
				Debug.LogError("[LoopHorizontalScrollRect] unsupported GridLayoutGroup constraint");
			}
		}
	}

	protected override bool UpdateItems(Bounds p1, Bounds p2)
	{
		bool result = false;
		if (p1.max.x > p2.max.x - threshold / Math.Abs(threshold))
		{
			float num = NewItemAtEnd();
			if (num > 0f)
			{
				if (threshold < num)
				{
					threshold = num * 1.1f;
				}
				result = true;
			}
		}
		else if (p1.max.x < p2.max.x - threshold && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (p1.min.x < p2.min.x + threshold / Math.Abs(threshold))
		{
			float num2 = NewItemAtStart();
			if (num2 > 0f)
			{
				if (threshold < num2)
				{
					threshold = num2 * 1.1f;
				}
				result = true;
			}
		}
		else if (p1.min.x > p2.min.x + threshold && DeleteItemAtStart() > 0f)
		{
			result = true;
		}
		return result;
	}

	public void FillScrollImmediately()
	{
		if (!Application.isPlaying || !IsActive() || content == null || totalCount <= 0)
		{
			return;
		}
		Canvas.ForceUpdateCanvases();
		for (int i = 0; i <= totalCount; i++)
		{
			int num = itemTypeStart;
			int num2 = itemTypeEnd;
			UpdateBounds();
			if (itemTypeStart == num && itemTypeEnd == num2)
			{
				break;
			}
		}
		float width = viewRect.rect.width;
		if (content.rect.width >= width)
		{
			return;
		}
		int num3 = itemTypeStart + 1;
		for (int j = 0; j < num3; j++)
		{
			if (itemTypeStart <= 0)
			{
				break;
			}
			if (NewItemAtStart() <= 0f)
			{
				break;
			}
			Canvas.ForceUpdateCanvases();
			if (content.rect.width >= width)
			{
				break;
			}
		}
		Vector2 anchoredPosition = content.anchoredPosition;
		anchoredPosition.x = 0f;
		content.anchoredPosition = anchoredPosition;
		m_PrevPosition = anchoredPosition;
		m_ContentStartPosition = anchoredPosition;
		StopMovement();
		Canvas.ForceUpdateCanvases();
	}

	public override void OnDrag(PointerEventData p1)
	{
		if (p1.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, p1.position, p1.pressEventCamera, out var localPoint))
		{
			return;
		}
		UpdateBounds();
		Vector2 vector = localPoint - m_PointerStartLocalCursor;
		Vector2 vector2 = m_ContentStartPosition + vector;
		Vector2 vector3 = CalculateOffset(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == MovementType.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= LoopScrollRect.RubberDelta(vector3.x, m_ViewBounds.size.x);
			}
			if (vector3.y != 0f)
			{
				vector2.y -= LoopScrollRect.RubberDelta(vector3.y, m_ViewBounds.size.y);
			}
		}
		SetContentAnchoredPosition(vector2);
	}
}
