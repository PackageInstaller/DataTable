namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/LoopVerticalScrollRect")]
public class LoopVerticalScrollRect : LoopScrollRect
{
	protected override float GetSize(RectTransform p1)
	{
		if (calcuteSizeDynamic)
		{
			return LayoutUtility.GetPreferredHeight(p1) + contentSpacing;
		}
		return p1.sizeDelta.y + contentSpacing;
	}

	protected override float GetDimension(Vector2 p1)
	{
		return p1.y;
	}

	protected override Vector2 GetVector(float p1)
	{
		return new Vector2(0f, p1);
	}

	protected override void Awake()
	{
		base.Awake();
		directionSign = -1;
		if (content != null)
		{
			GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
			if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedColumnCount)
			{
				Debug.LogError("[LoopVerticalScrollRect] unsupported GridLayoutGroup constraint");
			}
		}
	}

	protected override bool UpdateItems(Bounds p1, Bounds p2)
	{
		bool result = false;
		if (p1.min.y < p2.min.y + 1f)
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
		else if (p1.min.y > p2.min.y + threshold && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (p1.max.y > p2.max.y - 1f)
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
		else if (p1.max.y < p2.max.y - threshold && DeleteItemAtStart() > 0f)
		{
			result = true;
		}
		return result;
	}

	public void FillScrollImmediately()
	{
		int num = totalCount + 1;
		Canvas.ForceUpdateCanvases();
		for (int i = 0; i < num; i++)
		{
			int num2 = itemTypeStart;
			int num3 = itemTypeEnd;
			UpdateBounds();
			if (itemTypeStart == num2 && itemTypeEnd == num3)
			{
				break;
			}
		}
		float height = viewRect.rect.height;
		if (content.rect.height >= height)
		{
			return;
		}
		int num4 = itemTypeStart + 1;
		for (int j = 0; j < num4; j++)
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
			if (content.rect.height >= height)
			{
				break;
			}
		}
		Vector2 anchoredPosition = content.anchoredPosition;
		anchoredPosition.y = 0f;
		content.anchoredPosition = anchoredPosition;
		m_PrevPosition = anchoredPosition;
		m_ContentStartPosition = anchoredPosition;
		StopMovement();
		Canvas.ForceUpdateCanvases();
	}
}
