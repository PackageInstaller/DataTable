using System.Collections;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[AddComponentMenu("ScrollRect/DockedLoopScrollRect", 16)]
[SelectionBase]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public abstract class DockedLoopScrollRect : LoopScrollRect
{
	public enum ScrollRectState
	{
		Init,
		Draging,
		Elastic,
		Inertia,
		Docking,
		Docked
	}

	protected Mask m_mask;

	protected ScrollRectState m_currState;

	protected const float VelocitySplitBetweenInertiaAndDocking = 30f;

	protected Mask Mask
	{
		get
		{
			if (m_mask == null)
			{
				m_mask = GetComponentInChildren<Mask>(includeInactive: true);
			}
			return m_mask;
		}
	}

	public override void RefillCells(int _1 = 0, bool _1 = true)
	{
		SetState(ScrollRectState.Init);
		base.RefillCells(_1);
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left && IsActive())
		{
			SetState(ScrollRectState.Draging);
			base.OnBeginDrag(_1);
		}
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			Vector2 vector = CalculateElasticOffset();
			if (IsVector2Equal(vector, Vector2.zero))
			{
				SetState(ScrollRectState.Inertia);
			}
			else
			{
				SetState(ScrollRectState.Elastic);
			}
			base.OnEndDrag(_1);
		}
	}

	protected Vector2 CalculateElasticOffset()
	{
		return base.CalculateOffset(Vector2.zero);
	}

	protected virtual Vector2 CalculateDockOffset()
	{
		return Vector2.zero;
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
		Vector2 vector = Vector2.zero;
		switch (m_currState)
		{
		case ScrollRectState.Elastic:
			vector = CalculateElasticOffset();
			TickElastic(vector, unscaledDeltaTime);
			break;
		case ScrollRectState.Inertia:
			vector = CalculateElasticOffset();
			if (!IsVector2Equal(vector, Vector2.zero))
			{
				SetState(ScrollRectState.Elastic);
				return;
			}
			TickInertia(unscaledDeltaTime);
			break;
		case ScrollRectState.Docking:
			vector = CalculateElasticOffset();
			if (!IsVector2Equal(vector, Vector2.zero))
			{
				SetState(ScrollRectState.Elastic);
				return;
			}
			vector = CalculateDockOffset();
			TickDocking(vector, unscaledDeltaTime);
			break;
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

	protected override void UpdateBounds()
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
		if (m_Content == null)
		{
			return;
		}
		if (Application.isPlaying && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			if (UpdateItems(m_ViewBounds, m_ContentBounds))
			{
				Canvas.ForceUpdateCanvases();
				m_ContentBounds = GetBounds();
			}
			else if (m_currState == ScrollRectState.Init)
			{
				OnMovementEnd();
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

	protected void TickElastic(Vector2 _1, float _1)
	{
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		if (IsVector2Equal(_1, Vector2.zero))
		{
			OnMovementEnd();
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			float currentVelocity = m_Velocity.get_Item(i);
			anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + _1.get_Item(i), ref currentVelocity, m_Elasticity, float.PositiveInfinity, _1));
			m_Velocity.set_Item(i, currentVelocity);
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

	protected virtual void TickInertia(float _1)
	{
	}

	protected virtual void TickDocking(Vector2 _1, float _1)
	{
	}

	protected void SetState(ScrollRectState _1)
	{
		if (m_currState != _1)
		{
			m_currState = _1;
			switch (m_currState)
			{
			case ScrollRectState.Init:
				SetMaskEnable(_1: true);
				break;
			case ScrollRectState.Draging:
				SetMaskEnable(_1: true);
				break;
			case ScrollRectState.Docked:
				SetMaskEnable(_1: false);
				break;
			}
		}
	}

	protected void SetMaskEnable(bool _1)
	{
		StartCoroutine(SetMaskEnableImp(_1));
	}

	protected IEnumerator SetMaskEnableImp(bool _1)
	{
		Mask mask = Mask;
		if (_1)
		{
			if (mask != null)
			{
				mask.enabled = _1;
			}
			yield break;
		}
		yield return null;
		if (mask != null)
		{
			mask.enabled = _1;
		}
	}

	protected bool IsVector2Equal(Vector2 _1, Vector2 _1)
	{
		float num = _1.x - _1.x;
		float num2 = _1.y - _1.y;
		if (num <= 0.01f && num >= -0.01f)
		{
			if (num2 <= 0.01f)
			{
				return num2 >= -0.01f;
			}
			return false;
		}
		return false;
	}

	protected virtual void OnMovementEnd()
	{
	}

	protected virtual float GetItemSize()
	{
		RectTransform rectTransform = m_Content.GetChild(0) as RectTransform;
		if (rectTransform != null)
		{
			return GetSize(rectTransform);
		}
		return 0f;
	}
}
