namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/DockedLoopVerticalScrollRect")]
public class DockedLoopVerticalScrollRect : DockedLoopScrollRect
{
	protected override void Awake()
	{
		base.Awake();
		directionSign = -1;
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedColumnCount)
		{
			Debug.LogError("[LoopVerticalScrollRect] unsupported GridLayoutGroup constraint");
		}
	}

	protected override float GetSize(RectTransform _1)
	{
		return LayoutUtility.GetPreferredHeight(_1) + contentSpacing;
	}

	protected override float GetDimension(Vector2 _1)
	{
		return _1.y;
	}

	protected override Vector2 GetVector(float _1)
	{
		return new Vector2(0f, _1);
	}

	protected override Vector2 CalculateDockOffset()
	{
		Vector2 zero = Vector2.zero;
		float itemSize = GetItemSize();
		zero.y = (m_ViewBounds.max - m_ContentBounds.max).y % itemSize;
		if (zero.y + itemSize * 0.5f <= 0f)
		{
			zero.y += itemSize;
		}
		if (zero.y >= 0f)
		{
			m_Velocity.y = Mathf.Abs(m_Velocity.y);
		}
		else
		{
			m_Velocity.y = -1f * Mathf.Abs(m_Velocity.y);
		}
		return zero;
	}

	protected override void TickInertia(float _1)
	{
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		m_Velocity.y *= Mathf.Pow(m_DecelerationRate, _1);
		if (Mathf.Abs(m_Velocity.y) < 30f)
		{
			m_Velocity.y = 30f;
			SetState(ScrollRectState.Docking);
		}
		anchoredPosition.y += m_Velocity.y * _1;
		if (m_Velocity != Vector2.zero)
		{
			if (m_MovementType == MovementType.Clamped)
			{
				Vector2 vector = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
				anchoredPosition += vector;
			}
			SetContentAnchoredPosition(anchoredPosition);
		}
	}

	protected override void TickDocking(Vector2 _1, float _1)
	{
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		if (_1.y != 0f)
		{
			anchoredPosition.y += m_Velocity.y * _1;
		}
		if (m_Velocity.y > 0f)
		{
			if (anchoredPosition.y > m_Content.anchoredPosition.y + _1.y)
			{
				anchoredPosition.y = m_Content.anchoredPosition.y + _1.y;
				m_Velocity = Vector2.zero;
				SetContentAnchoredPosition(anchoredPosition);
				OnMovementEnd();
			}
		}
		else if (m_Velocity.y < 0f && anchoredPosition.y < m_Content.anchoredPosition.y + _1.y)
		{
			anchoredPosition.y = m_Content.anchoredPosition.y + _1.y;
			m_Velocity = Vector2.zero;
			SetContentAnchoredPosition(anchoredPosition);
			OnMovementEnd();
		}
		if (m_Velocity != Vector2.zero)
		{
			if (m_MovementType == MovementType.Clamped)
			{
				_1 = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
				anchoredPosition += _1;
			}
			SetContentAnchoredPosition(anchoredPosition);
		}
	}

	protected override void OnMovementEnd()
	{
		SetState(ScrollRectState.Docked);
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		float itemSize = GetItemSize();
		int num = Mathf.RoundToInt((m_ContentBounds.max.y - m_ViewBounds.max.y) / itemSize);
		int num2 = num * contentConstraintCount;
		for (int i = 0; i < num2; i++)
		{
			Transform child = m_Content.GetChild(0);
			prefabPool.ReturnObjectToPool(child.gameObject);
		}
		if (num != 0)
		{
			anchoredPosition.y -= itemSize * (float)num;
		}
		itemTypeStart += num2;
		num = Mathf.RoundToInt((m_ViewBounds.min.y - m_ContentBounds.min.y) / itemSize);
		if (num > 0)
		{
			num2 = num * contentConstraintCount;
			int num3 = m_Content.childCount % contentConstraintCount;
			if (num3 != 0)
			{
				num2 -= contentConstraintCount - num3;
			}
			for (int j = 0; j < num2; j++)
			{
				Transform child2 = m_Content.GetChild(m_Content.childCount - 1);
				prefabPool.ReturnObjectToPool(child2.gameObject);
			}
			itemTypeEnd -= num2;
		}
		m_Content.anchoredPosition = anchoredPosition;
		SetMaskEnable(_1: false);
	}

	protected override bool UpdateItems(Bounds _1, Bounds _1)
	{
		if (m_currState == ScrollRectState.Docked)
		{
			return false;
		}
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
}
