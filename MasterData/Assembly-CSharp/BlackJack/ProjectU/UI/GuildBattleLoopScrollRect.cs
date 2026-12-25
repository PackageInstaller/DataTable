using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleLoopScrollRect : LoopVerticalScrollRect
{
	private float m_contentBottomLength = -1f;

	private float m_contentTopLength = -1f;

	[HideInInspector]
	public float spacing = 13.82f;

	private float ContentBottomLength
	{
		get
		{
			if (m_contentBottomLength < 1E-05f)
			{
				VerticalLayoutGroup component = m_Content.GetComponent<VerticalLayoutGroup>();
				if (component != null)
				{
					m_contentBottomLength = component.padding.bottom;
				}
				else
				{
					m_contentBottomLength = 1E-05f;
				}
			}
			return m_contentBottomLength;
		}
	}

	private float ContentTopLength
	{
		get
		{
			if (m_contentTopLength < 1E-05f)
			{
				VerticalLayoutGroup component = m_Content.GetComponent<VerticalLayoutGroup>();
				if (component != null)
				{
					m_contentTopLength = component.padding.top;
				}
				else
				{
					m_contentTopLength = 1E-05f;
				}
			}
			return m_contentTopLength;
		}
	}

	protected override void LateUpdate()
	{
		if (!m_Content)
		{
			return;
		}
		bool p = false;
		EnsureLayoutHasRebuilt();
		UpdateScrollbarVisibility();
		UpdateBounds(out p);
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 vector = CalculateOffset(Vector2.zero);
		if (!m_Dragging && (vector != Vector2.zero || m_Velocity != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == MovementType.Elastic && !IsFloatEqual(vector.get_Item(i), 0f))
				{
					if (!p)
					{
						float currentVelocity = m_Velocity.get_Item(i);
						anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + vector.get_Item(i), ref currentVelocity, m_Elasticity, float.PositiveInfinity, unscaledDeltaTime));
						m_Velocity.set_Item(i, currentVelocity);
					}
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
		if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds || m_Content.anchoredPosition != m_PrevPosition)
		{
			UpdateScrollbars(vector);
			m_OnValueChanged.Invoke(normalizedPosition);
			UpdatePrevData();
		}
	}

	protected void UpdateBounds(out bool p1)
	{
		p1 = false;
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
		if (m_Content == null)
		{
			return;
		}
		if (Application.isPlaying && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			p1 = UpdateItems(m_ViewBounds, m_ContentBounds);
			if (p1)
			{
				Canvas.ForceUpdateCanvases();
				m_ContentBounds = GetBounds();
			}
		}
		Vector3 size = m_ContentBounds.size;
		Vector3 center = m_ContentBounds.center;
		Vector3 vector = m_ViewBounds.size - size;
		if (vector.x > 0f)
		{
			center.x -= vector.x * (m_Content.pivot.x - 0.5f);
			size.x = m_ViewBounds.size.x;
		}
		if (vector.y > 0f)
		{
			center.y -= vector.y * (m_Content.pivot.y - 0.5f);
			size.y = m_ViewBounds.size.y;
		}
		m_ContentBounds.size = size;
		m_ContentBounds.center = center;
	}

	protected override float GetSize(RectTransform p1)
	{
		float num = 0.0001f;
		num = ((!calcuteSizeDynamic) ? p1.sizeDelta.y : LayoutUtility.GetPreferredHeight(p1));
		if (num < 116.12f)
		{
			num = 116.12f;
		}
		return num + spacing;
	}

	protected override bool UpdateItems(Bounds p1, Bounds p2)
	{
		bool result = false;
		if (p1.min.y < p2.min.y + 1f + ContentBottomLength)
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
		else if (p1.min.y > p2.min.y + threshold + ContentBottomLength && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (p1.max.y > p2.max.y - 1f - ContentTopLength)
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
		else if (p1.max.y < p2.max.y - threshold - ContentTopLength && DeleteItemAtStart() > 0f)
		{
			result = true;
		}
		return result;
	}
}
