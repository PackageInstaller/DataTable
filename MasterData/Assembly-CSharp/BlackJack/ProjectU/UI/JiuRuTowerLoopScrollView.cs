using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[AddComponentMenu("ScrollRect/JiuRuTowerLoopScrollView")]
public class JiuRuTowerLoopScrollView : LoopVerticalScrollRect
{
	public float PreLoadLength { get; set; }

	public float ContentBottomLength => m_Content.GetComponent<VerticalLayoutGroup>().padding.bottom;

	public bool IsDragging => m_Dragging;

	protected override bool UpdateItems(Bounds _1, Bounds _1)
	{
		bool result = false;
		if (_1.min.y < _1.min.y + 1f + PreLoadLength + ContentBottomLength)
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
		else if (_1.min.y > _1.min.y + threshold + ContentBottomLength && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (_1.max.y > _1.max.y - 1f - PreLoadLength)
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

	protected override void LateUpdate()
	{
		if (!m_Content)
		{
			return;
		}
		EnsureLayoutHasRebuilt();
		UpdateScrollbarVisibility();
		UpdateBounds();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 vector = CalculateOffset(Vector2.zero);
		if (!m_Dragging && (vector != Vector2.zero || m_Velocity != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == MovementType.Elastic && !IsFloatEqual(vector.get_Item(i), 0f))
				{
					float currentVelocity = m_Velocity.get_Item(i);
					anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + vector.get_Item(i), ref currentVelocity, m_Elasticity, float.PositiveInfinity, unscaledDeltaTime));
					m_Velocity.set_Item(i, currentVelocity);
				}
				else if (m_Inertia)
				{
					m_Velocity.get_Item(i) *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
					if (Mathf.Abs(m_Velocity.get_Item(i)) < 1f)
					{
						m_Velocity.set_Item(i, 0f);
					}
					anchoredPosition.get_Item(i) += m_Velocity.get_Item(i) * unscaledDeltaTime;
				}
				else
				{
					m_Velocity.set_Item(i, 0f);
				}
			}
			if (m_Velocity != Vector2.zero)
			{
				if (m_MovementType == MovementType.Clamped)
				{
					vector = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
					anchoredPosition += vector;
				}
				SetContentAnchoredPosition(anchoredPosition);
			}
		}
		if (m_Dragging && m_Inertia)
		{
			Vector3 b = (m_Content.anchoredPosition - m_PrevPosition) / unscaledDeltaTime;
			m_Velocity = Vector3.Lerp(m_Velocity, b, unscaledDeltaTime * 10f);
		}
		if (!m_Dragging && m_Inertia)
		{
			Vector2 vector2 = m_PrevPosition - m_Content.anchoredPosition;
			if (Mathf.Abs(vector2.x) < 0.001f && Mathf.Abs(vector2.y) < 0.001f)
			{
				m_Velocity.get_Item(0) *= Mathf.Pow(m_DecelerationRate / 100f, unscaledDeltaTime);
				m_Velocity.get_Item(1) *= Mathf.Pow(m_DecelerationRate / 100f, unscaledDeltaTime);
			}
		}
		if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds || m_Content.anchoredPosition != m_PrevPosition)
		{
			UpdateScrollbars(vector);
			m_OnValueChanged.Invoke(normalizedPosition);
			UpdatePrevData();
		}
	}
}
