namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/LoopVerticalScrollRect")]
public class LoopVerticalScrollRect : LoopScrollRect
{
	protected override float GetSize(RectTransform _1)
	{
		if (calcuteSizeDynamic)
		{
			return LayoutUtility.GetPreferredHeight(_1) + contentSpacing;
		}
		return _1.sizeDelta.y + contentSpacing;
	}

	protected override float GetDimension(Vector2 _1)
	{
		return _1.y;
	}

	protected override Vector2 GetVector(float _1)
	{
		return new Vector2(0f, _1);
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

	protected override bool UpdateItems(Bounds _1, Bounds _1)
	{
		bool result = false;
		if (_1.min.y < _1.min.y + 1f)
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
		else if (_1.min.y > _1.min.y + threshold && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (_1.max.y > _1.max.y - 1f)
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
		else if (_1.max.y < _1.max.y - threshold && DeleteItemAtStart() > 0f)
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
