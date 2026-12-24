namespace UnityEngine.UI.YIUILoopScrollRect
{
	[AddComponentMenu("UI/Snap Loop Vertical Scroll Rect", 61)]
	[DisallowMultipleComponent]
	public class SnapLoopVerticalScrollRect : LoopVerticalScrollRect, ISnapScrollRect
	{
		[SerializeField]
		private SnapScrollSettings m_SnapSettings = new SnapScrollSettings();

		private SnapScrollController m_Controller;

		private readonly Vector3[] m_SnapCorners = new Vector3[4];

		public SnapScrollController SnapController
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(828))
				{
					return WrappersManagerImpl.GetPatch(828).__Gen_Wrap_217(this);
				}
				return m_Controller ?? (m_Controller = new SnapScrollController(this));
			}
		}

		public SnapScrollSettings SnapSettings
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(829))
				{
					return WrappersManagerImpl.GetPatch(829).__Gen_Wrap_218(this);
				}
				return m_SnapSettings;
			}
		}

		int ISnapScrollRect.SnapItemStart
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(830))
				{
					return WrappersManagerImpl.GetPatch(830).__Gen_Wrap_88(this);
				}
				return itemTypeStart;
			}
		}

		int ISnapScrollRect.SnapItemEnd
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(831))
				{
					return WrappersManagerImpl.GetPatch(831).__Gen_Wrap_88(this);
				}
				return itemTypeEnd;
			}
		}

		int ISnapScrollRect.SnapTotalCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(832))
				{
					return WrappersManagerImpl.GetPatch(832).__Gen_Wrap_88(this);
				}
				return totalCount;
			}
		}

		int ISnapScrollRect.SnapChildCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(833))
				{
					return WrappersManagerImpl.GetPatch(833).__Gen_Wrap_88(this);
				}
				if (!(m_Content == null))
				{
					return m_Content.childCount;
				}
				return 0;
			}
		}

		bool ISnapScrollRect.SnapDragging
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(834))
				{
					return WrappersManagerImpl.GetPatch(834).__Gen_Wrap_21(this);
				}
				return IsDragging();
			}
		}

		bool ISnapScrollRect.SnapIsHorizontal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(835))
				{
					return WrappersManagerImpl.GetPatch(835).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		float ISnapScrollRect.CurrentVelocityAlongAxis
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(836))
				{
					return WrappersManagerImpl.GetPatch(836).__Gen_Wrap_15(this);
				}
				return Mathf.Abs(GetDimension(velocity));
			}
		}

		float ISnapScrollRect.ContentMainPos
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(837))
				{
					return WrappersManagerImpl.GetPatch(837).__Gen_Wrap_15(this);
				}
				if (!(m_Content == null))
				{
					return GetDimension(m_Content.anchoredPosition);
				}
				return 0f;
			}
		}

		float ISnapScrollRect.GetViewMainSize()
		{
			if (WrappersManagerImpl.IsPatched(838))
			{
				return WrappersManagerImpl.GetPatch(838).__Gen_Wrap_15(this);
			}
			return GetAbsDimension(viewRect.rect.size);
		}

		float ISnapScrollRect.GetItemMainSize(int childIndex)
		{
			if (WrappersManagerImpl.IsPatched(839))
			{
				return WrappersManagerImpl.GetPatch(839).__Gen_Wrap_116(this, childIndex);
			}
			if (m_Content == null || childIndex < 0 || childIndex >= m_Content.childCount)
			{
				return 0f;
			}
			return GetSize(m_Content.GetChild(childIndex) as RectTransform, includeSpacing: false);
		}

		float ISnapScrollRect.ComputeCenterOffset(int childIndex)
		{
			if (WrappersManagerImpl.IsPatched(840))
			{
				return WrappersManagerImpl.GetPatch(840).__Gen_Wrap_116(this, childIndex);
			}
			if (m_Content == null || childIndex < 0 || childIndex >= m_Content.childCount)
			{
				return 0f;
			}
			RectTransform rectTransform = m_Content.GetChild(childIndex) as RectTransform;
			if (rectTransform == null)
			{
				return 0f;
			}
			Bounds bounds = ItemBoundsInView(rectTransform);
			Bounds bounds2 = new Bounds(viewRect.rect.center, viewRect.rect.size);
			return GetDimension(bounds2.center - bounds.center);
		}

		void ISnapScrollRect.MoveContentScalar(float scalar)
		{
			if (WrappersManagerImpl.IsPatched(842))
			{
				WrappersManagerImpl.GetPatch(842).__Gen_Wrap_16(this, scalar);
			}
			else if (!Mathf.Approximately(scalar, 0f))
			{
				Vector2 vector = GetVector(scalar);
				m_Content.anchoredPosition += vector;
				m_ContentStartPosition += vector;
				OnScrollToAction?.Invoke(vector);
				UpdateBounds(updateItems: true);
			}
		}

		void ISnapScrollRect.StopInertia()
		{
			if (WrappersManagerImpl.IsPatched(843))
			{
				WrappersManagerImpl.GetPatch(843).__Gen_Wrap_11(this);
			}
			else
			{
				StopMovement();
			}
		}

		private Bounds ItemBoundsInView(RectTransform rt)
		{
			if (WrappersManagerImpl.IsPatched(841))
			{
				return WrappersManagerImpl.GetPatch(841).__Gen_Wrap_219(this, rt);
			}
			rt.GetWorldCorners(m_SnapCorners);
			Matrix4x4 worldToLocalMatrix = viewRect.worldToLocalMatrix;
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < 4; i++)
			{
				Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_SnapCorners[i]);
				vector = Vector3.Min(lhs, vector);
				vector2 = Vector3.Max(lhs, vector2);
			}
			Bounds result = new Bounds(vector, Vector3.zero);
			result.Encapsulate(vector2);
			return result;
		}

		protected override void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(844))
			{
				WrappersManagerImpl.GetPatch(844).__Gen_Wrap_11(this);
			}
			else if (SnapController.IsSnapping)
			{
				StopMovement();
				SnapController.TickWhileSnapping();
			}
			else
			{
				base.LateUpdate();
				SnapController.PostLateUpdate();
			}
		}

		public override void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(845))
			{
				WrappersManagerImpl.GetPatch(845).__Gen_Wrap_12(this, eventData);
				return;
			}
			base.OnBeginDrag(eventData);
			SnapController.OnBeginDrag();
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(846))
			{
				WrappersManagerImpl.GetPatch(846).__Gen_Wrap_12(this, eventData);
				return;
			}
			base.OnEndDrag(eventData);
			SnapController.OnEndDrag();
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(847))
			{
				WrappersManagerImpl.GetPatch(847).__Gen_Wrap_11(this);
				return;
			}
			SnapController.OnDisable();
			base.OnDisable();
		}

		public void <>iFixBaseProxy_LateUpdate()
		{
			base.LateUpdate();
		}

		public void <>iFixBaseProxy_OnBeginDrag(PointerEventData P0)
		{
			base.OnBeginDrag(P0);
		}

		public void <>iFixBaseProxy_OnEndDrag(PointerEventData P0)
		{
			base.OnEndDrag(P0);
		}

		public new void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}
	}
}
