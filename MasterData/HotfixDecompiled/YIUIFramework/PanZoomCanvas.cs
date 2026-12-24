public class PanZoomCanvas : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	[Header("目标Content（被平移/缩放的节点）")]
	[SerializeField]
	private RectTransform m_Content;

	[Header("缩放设置")]
	[Tooltip("是否允许缩放。关闭后滚轮和双指捏合都不生效，Content保持默认1.0缩放，仅保留拖拽平移")]
	[SerializeField]
	private bool m_EnableZoom = true;

	[SerializeField]
	private float m_MinScale = 0.3f;

	[SerializeField]
	private float m_MaxScale = 3f;

	[Tooltip("每次滚轮滚动一格的缩放步长（只取滚轮方向，屏蔽新旧输入系统量纲差异）")]
	[SerializeField]
	private float m_ScrollStep = 0.1f;

	[Header("惯性设置")]
	[SerializeField]
	private bool m_EnableInertia = true;

	[SerializeField]
	private float m_DecelerationRate = 0.135f;

	[Header("Content尺寸设置")]
	[Tooltip("内容包围盒水平留白（UI像素）")]
	[SerializeField]
	private float m_ContentPaddingX = 30f;

	[Tooltip("内容包围盒垂直留白（UI像素），通常比水平小，避免上下留白过多")]
	[SerializeField]
	private float m_ContentPaddingY = 10f;

	[Tooltip("盈余系数(>=1)：内容铺满/缩到底时相对视口额外放大的比例，外围这一圈始终移不进视口，用于防止拖到边缘透底。1.05=大5%")]
	[SerializeField]
	private float m_OverscanFactor = 1.05f;

	[Header("停靠设置")]
	[Tooltip("水平方向内容未溢出视口时，是否靠左对齐（树形图从左往右阅读）。默认关闭=居中")]
	[SerializeField]
	private bool m_LeftAlignWhenFitX;

	private Vector2 m_Velocity;

	private Vector2 m_LastDragPosition;

	private bool m_IsDragging;

	private bool m_IsPinching;

	private float m_PinchStartDistance;

	private float m_PinchStartScale;

	private RectTransform m_ViewRect;

	private Canvas m_Canvas;

	private bool m_IsPointerOver;

	private float m_OverscanPxX;

	private float m_OverscanPxY;

	private float m_BoundsMinX;

	private float? m_FitYFocus;

	public RectTransform Content
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				return WrappersManagerImpl.GetPatch(30).__Gen_Wrap_14(this);
			}
			return m_Content;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(31))
			{
				WrappersManagerImpl.GetPatch(31).__Gen_Wrap_12(this, value);
			}
			else
			{
				m_Content = value;
			}
		}
	}

	public float MinScale
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(32))
			{
				return WrappersManagerImpl.GetPatch(32).__Gen_Wrap_15(this);
			}
			return m_MinScale;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(33))
			{
				WrappersManagerImpl.GetPatch(33).__Gen_Wrap_16(this, value);
			}
			else
			{
				m_MinScale = value;
			}
		}
	}

	public float MaxScale
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(34))
			{
				return WrappersManagerImpl.GetPatch(34).__Gen_Wrap_15(this);
			}
			return m_MaxScale;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(35))
			{
				WrappersManagerImpl.GetPatch(35).__Gen_Wrap_16(this, value);
			}
			else
			{
				m_MaxScale = value;
			}
		}
	}

	public float CurrentScale
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				return WrappersManagerImpl.GetPatch(36).__Gen_Wrap_15(this);
			}
			if (!(m_Content != null))
			{
				return 1f;
			}
			return m_Content.localScale.x;
		}
	}

	public event Action<float> OnScaleChanged;

	private void ApplyScale(float newScale)
	{
		if (WrappersManagerImpl.IsPatched(37))
		{
			WrappersManagerImpl.GetPatch(37).__Gen_Wrap_16(this, newScale);
		}
		else if (!(m_Content == null))
		{
			newScale = Mathf.Clamp(newScale, GetEffectiveMinScale(), m_MaxScale);
			if (!Mathf.Approximately(m_Content.localScale.x, newScale))
			{
				m_Content.localScale = Vector3.one * newScale;
				OnScaleChanged?.Invoke(newScale);
			}
		}
	}

	public void SetScale(float newScale)
	{
		if (WrappersManagerImpl.IsPatched(39))
		{
			WrappersManagerImpl.GetPatch(39).__Gen_Wrap_16(this, newScale);
			return;
		}
		ApplyScale(newScale);
		ClampContentPosition();
	}

	public void StepScale(int dir)
	{
		if (WrappersManagerImpl.IsPatched(42))
		{
			WrappersManagerImpl.GetPatch(42).__Gen_Wrap_18(this, dir);
		}
		else
		{
			SetScale(CurrentScale + Mathf.Sign(dir) * m_ScrollStep);
		}
	}

	private void Awake()
	{
		if (WrappersManagerImpl.IsPatched(43))
		{
			WrappersManagerImpl.GetPatch(43).__Gen_Wrap_11(this);
			return;
		}
		m_ViewRect = GetComponent<RectTransform>();
		m_Canvas = GetComponentInParent<Canvas>();
	}

	private void Update()
	{
		if (WrappersManagerImpl.IsPatched(44))
		{
			WrappersManagerImpl.GetPatch(44).__Gen_Wrap_11(this);
			return;
		}
		HandlePinchZoom();
		HandleScrollZoom();
		if (!m_IsDragging && m_EnableInertia && m_Velocity.sqrMagnitude > 0.01f)
		{
			if (m_Content != null && CanDrag())
			{
				m_Content.localPosition += (Vector3)m_Velocity * Time.unscaledDeltaTime;
				ClampContentPosition();
			}
			m_Velocity *= Mathf.Pow(m_DecelerationRate, Time.unscaledDeltaTime);
			if (m_Velocity.sqrMagnitude < 0.01f)
			{
				m_Velocity = Vector2.zero;
			}
		}
	}

	public void SetEnableZoom(bool enable)
	{
		if (WrappersManagerImpl.IsPatched(50))
		{
			WrappersManagerImpl.GetPatch(50).__Gen_Wrap_22(this, enable);
			return;
		}
		m_EnableZoom = enable;
		if (m_Content != null)
		{
			ApplyScale(1f);
		}
	}

	private bool CanDrag()
	{
		if (WrappersManagerImpl.IsPatched(49))
		{
			return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_21(this);
		}
		if (m_Content == null || m_ViewRect == null)
		{
			return false;
		}
		Vector2 scaledContentSize = GetScaledContentSize();
		Vector2 size = m_ViewRect.rect.size;
		float x = m_Content.localScale.x;
		float num = scaledContentSize.x - m_OverscanPxX * x * 2f;
		float num2 = scaledContentSize.y - m_OverscanPxY * x * 2f;
		if (!(num > size.x))
		{
			return num2 > size.y;
		}
		return true;
	}

	private Vector2 GetScaledContentSize()
	{
		if (WrappersManagerImpl.IsPatched(41))
		{
			return WrappersManagerImpl.GetPatch(41).__Gen_Wrap_17(this);
		}
		float x = m_Content.localScale.x;
		return m_Content.rect.size * x;
	}

	public float GetEffectiveMinScale()
	{
		if (WrappersManagerImpl.IsPatched(38))
		{
			return WrappersManagerImpl.GetPatch(38).__Gen_Wrap_15(this);
		}
		if (m_Content == null || m_ViewRect == null)
		{
			return m_MinScale;
		}
		Vector2 size = m_Content.rect.size;
		Vector2 size2 = m_ViewRect.rect.size;
		float num = size.x - m_OverscanPxX * 2f;
		float num2 = size.y - m_OverscanPxY * 2f;
		if (num <= 0.0001f || num2 <= 0.0001f)
		{
			return m_MinScale;
		}
		return Mathf.Min(Mathf.Max(size2.x / num, size2.y / num2), 1f);
	}

	private void ClampContentPosition()
	{
		if (WrappersManagerImpl.IsPatched(40))
		{
			WrappersManagerImpl.GetPatch(40).__Gen_Wrap_11(this);
		}
		else
		{
			if (m_Content == null || m_ViewRect == null)
			{
				return;
			}
			Vector2 scaledContentSize = GetScaledContentSize();
			Vector2 size = m_ViewRect.rect.size;
			Vector3 localPosition = m_Content.localPosition;
			float x = m_Content.localScale.x;
			float num = m_OverscanPxX * x;
			float num2 = m_OverscanPxY * x;
			float num3 = (scaledContentSize.x - size.x) * 0.5f - num;
			if (scaledContentSize.x - num * 2f <= size.x + 0.5f)
			{
				if (m_LeftAlignWhenFitX)
				{
					localPosition.x = 0f - size.x * 0.5f - m_BoundsMinX * x;
				}
				else
				{
					localPosition.x = 0f;
				}
			}
			else
			{
				localPosition.x = Mathf.Clamp(localPosition.x, 0f - num3, num3);
			}
			float num4 = (scaledContentSize.y - size.y) * 0.5f - num2;
			if (num4 <= 0f)
			{
				localPosition.y = (m_FitYFocus.HasValue ? ((0f - m_FitYFocus.Value) * x) : 0f);
			}
			else
			{
				localPosition.y = Mathf.Clamp(localPosition.y, 0f - num4, num4);
			}
			m_Content.localPosition = localPosition;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(51))
		{
			WrappersManagerImpl.GetPatch(51).__Gen_Wrap_12(this, eventData);
		}
		else if (!(m_Content == null) && eventData.button == PointerEventData.InputButton.Left)
		{
			if (!CanDrag())
			{
				m_IsDragging = false;
				return;
			}
			m_IsDragging = true;
			m_Velocity = Vector2.zero;
			m_LastDragPosition = eventData.position;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(52))
		{
			WrappersManagerImpl.GetPatch(52).__Gen_Wrap_12(this, eventData);
		}
		else if (!(m_Content == null) && m_IsDragging)
		{
			if (!CanDrag())
			{
				m_IsDragging = false;
				ClampContentPosition();
				return;
			}
			Vector2 vector = eventData.position - m_LastDragPosition;
			m_Content.localPosition += (Vector3)vector;
			ClampContentPosition();
			m_Velocity = vector / Time.unscaledDeltaTime;
			m_LastDragPosition = eventData.position;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(53))
		{
			WrappersManagerImpl.GetPatch(53).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			m_IsDragging = false;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(54))
		{
			WrappersManagerImpl.GetPatch(54).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			m_IsPointerOver = true;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(55))
		{
			WrappersManagerImpl.GetPatch(55).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			m_IsPointerOver = false;
		}
	}

	private void HandleScrollZoom()
	{
		if (WrappersManagerImpl.IsPatched(46))
		{
			WrappersManagerImpl.GetPatch(46).__Gen_Wrap_11(this);
		}
		else
		{
			if (!m_EnableZoom || m_Content == null || !m_IsPointerOver)
			{
				return;
			}
			float num = ReadScrollDelta();
			if (!Mathf.Approximately(num, 0f))
			{
				Camera cam = ((m_Canvas != null && m_Canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? m_Canvas.worldCamera : null);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Content, ReadPointerPosition(), cam, out var localPoint);
				float x = m_Content.localScale.x;
				float num2 = Mathf.Clamp(x + Mathf.Sign(num) * m_ScrollStep, GetEffectiveMinScale(), m_MaxScale);
				if (!Mathf.Approximately(x, num2))
				{
					float num3 = num2 / x;
					Vector3 localPosition = m_Content.localPosition;
					Vector3 vector = (Vector3)localPoint * x;
					Vector3 localPosition2 = localPosition - vector * (num3 - 1f);
					m_Content.localPosition = localPosition2;
					ApplyScale(num2);
					ClampContentPosition();
				}
			}
		}
	}

	private static float ReadScrollDelta()
	{
		if (WrappersManagerImpl.IsPatched(47))
		{
			return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_19();
		}
		return Input.mouseScrollDelta.y;
	}

	private static Vector2 ReadPointerPosition()
	{
		if (WrappersManagerImpl.IsPatched(48))
		{
			return WrappersManagerImpl.GetPatch(48).__Gen_Wrap_20();
		}
		return Input.mousePosition;
	}

	private void HandlePinchZoom()
	{
		if (WrappersManagerImpl.IsPatched(45))
		{
			WrappersManagerImpl.GetPatch(45).__Gen_Wrap_11(this);
		}
		else
		{
			if (!m_EnableZoom)
			{
				return;
			}
			if (Input.touchCount != 2)
			{
				m_IsPinching = false;
			}
			else
			{
				if (m_Content == null)
				{
					return;
				}
				Touch touch = Input.GetTouch(0);
				Touch touch2 = Input.GetTouch(1);
				float num = Vector2.Distance(touch.position, touch2.position);
				if (!m_IsPinching)
				{
					m_IsPinching = true;
					m_PinchStartDistance = num;
					m_PinchStartScale = m_Content.localScale.x;
					m_IsDragging = false;
				}
				else if (!(m_PinchStartDistance < 0.01f))
				{
					float num2 = num / m_PinchStartDistance;
					float num3 = Mathf.Clamp(m_PinchStartScale * num2, GetEffectiveMinScale(), m_MaxScale);
					Vector2 screenPoint = (touch.position + touch2.position) * 0.5f;
					RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Content, screenPoint, null, out var localPoint);
					float x = m_Content.localScale.x;
					if (!Mathf.Approximately(x, num3))
					{
						float num4 = num3 / x;
						Vector3 localPosition = m_Content.localPosition;
						Vector3 vector = (Vector3)localPoint * x;
						Vector3 localPosition2 = localPosition - vector * (num4 - 1f);
						m_Content.localPosition = localPosition2;
						ApplyScale(num3);
					}
					ClampContentPosition();
				}
			}
		}
	}

	public void RecalculateContentSize()
	{
		if (WrappersManagerImpl.IsPatched(56))
		{
			WrappersManagerImpl.GetPatch(56).__Gen_Wrap_11(this);
		}
		else
		{
			if (m_Content == null || m_ViewRect == null)
			{
				return;
			}
			Canvas.ForceUpdateCanvases();
			Vector2 size = m_ViewRect.rect.size;
			if (m_Content.childCount == 0)
			{
				m_OverscanPxX = 0f;
				m_OverscanPxY = 0f;
				m_BoundsMinX = 0f;
				m_Content.sizeDelta = size;
				m_Content.localPosition = Vector3.zero;
				return;
			}
			Bounds bounds = default;
			bool flag = false;
			for (int i = 0; i < m_Content.childCount; i++)
			{
				Bounds bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds(m_Content, m_Content.GetChild(i));
				if (!flag)
				{
					bounds = bounds2;
					flag = true;
				}
				else
				{
					bounds.Encapsulate(bounds2);
				}
			}
			m_BoundsMinX = bounds.min.x;
			float num = Mathf.Max(1f, m_OverscanFactor);
			float num2 = ((bounds.size.x >= size.x) ? (bounds.size.x + m_ContentPaddingX * 2f) : size.x);
			float num3 = ((bounds.size.y >= size.y) ? (bounds.size.y + m_ContentPaddingY * 2f) : size.y);
			m_OverscanPxX = num2 * (num - 1f) * 0.5f;
			m_OverscanPxY = num3 * (num - 1f) * 0.5f;
			m_Content.sizeDelta = new Vector2(num2 + m_OverscanPxX * 2f, num3 + m_OverscanPxY * 2f);
			float effectiveMinScale = GetEffectiveMinScale();
			if (m_Content.localScale.x < effectiveMinScale)
			{
				ApplyScale(effectiveMinScale);
			}
			ClampContentPosition();
		}
	}

	public void ClearAllNodes()
	{
		if (WrappersManagerImpl.IsPatched(57))
		{
			WrappersManagerImpl.GetPatch(57).__Gen_Wrap_11(this);
		}
		else if (!(m_Content == null))
		{
			for (int num = m_Content.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(m_Content.GetChild(num).gameObject);
			}
			RecalculateContentSize();
		}
	}

	public void ResetView()
	{
		if (WrappersManagerImpl.IsPatched(58))
		{
			WrappersManagerImpl.GetPatch(58).__Gen_Wrap_11(this);
		}
		else if (!(m_Content == null))
		{
			m_Content.localPosition = Vector3.zero;
			ApplyScale(1f);
			m_Velocity = Vector2.zero;
		}
	}

	public void FocusOnPosition(Vector2 targetLocalPos)
	{
		if (WrappersManagerImpl.IsPatched(59))
		{
			WrappersManagerImpl.GetPatch(59).__Gen_Wrap_23(this, targetLocalPos);
		}
		else if (!(m_Content == null))
		{
			float x = m_Content.localScale.x;
			m_Content.localPosition = -(Vector3)targetLocalPos * x;
			m_Velocity = Vector2.zero;
			ClampContentPosition();
		}
	}

	public void ScrollToLeftEdge()
	{
		if (WrappersManagerImpl.IsPatched(60))
		{
			WrappersManagerImpl.GetPatch(60).__Gen_Wrap_11(this);
		}
		else if (!(m_Content == null) && !(m_ViewRect == null))
		{
			Canvas.ForceUpdateCanvases();
			Vector3 localPosition = m_Content.localPosition;
			localPosition.x = float.MaxValue;
			m_Content.localPosition = localPosition;
			ClampContentPosition();
			m_Velocity = Vector2.zero;
		}
	}

	public void ScrollToLeftEdgeFocusY(float contentLocalY)
	{
		if (WrappersManagerImpl.IsPatched(61))
		{
			WrappersManagerImpl.GetPatch(61).__Gen_Wrap_16(this, contentLocalY);
		}
		else if (!(m_Content == null) && !(m_ViewRect == null))
		{
			m_FitYFocus = contentLocalY;
			ScrollToLeftEdge();
			float x = m_Content.localScale.x;
			Vector2 scaledContentSize = GetScaledContentSize();
			Vector2 size = m_ViewRect.rect.size;
			float num = m_OverscanPxY * x;
			float num2 = (scaledContentSize.y - size.y) * 0.5f - num;
			if (num2 > 0f)
			{
				Vector3 localPosition = m_Content.localPosition;
				localPosition.y = Mathf.Clamp((0f - contentLocalY) * x, 0f - num2, num2);
				m_Content.localPosition = localPosition;
				m_Velocity = Vector2.zero;
			}
		}
	}
}
