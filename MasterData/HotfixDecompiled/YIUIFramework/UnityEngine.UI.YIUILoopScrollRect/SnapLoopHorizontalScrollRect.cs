namespace UnityEngine.UI.YIUILoopScrollRect
{
	[AddComponentMenu("UI/Snap Loop Horizontal Scroll Rect", 60)]
	[DisallowMultipleComponent]
	public class SnapLoopHorizontalScrollRect : LoopHorizontalScrollRect, ISnapScrollRect
	{
		[SerializeField]
		private SnapScrollSettings m_SnapSettings = new SnapScrollSettings();

		private SnapScrollController m_Controller;

		private readonly Vector3[] m_SnapCorners = new Vector3[4];

		public SnapScrollController SnapController
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(783))
				{
					return WrappersManagerImpl.GetPatch(783).__Gen_Wrap_217(this);
				}
				return m_Controller ?? (m_Controller = new SnapScrollController(this));
			}
		}

		public SnapScrollSettings SnapSettings
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(784))
				{
					return WrappersManagerImpl.GetPatch(784).__Gen_Wrap_218(this);
				}
				return m_SnapSettings;
			}
		}

		int ISnapScrollRect.SnapItemStart
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(785))
				{
					return WrappersManagerImpl.GetPatch(785).__Gen_Wrap_88(this);
				}
				return itemTypeStart;
			}
		}

		int ISnapScrollRect.SnapItemEnd
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(786))
				{
					return WrappersManagerImpl.GetPatch(786).__Gen_Wrap_88(this);
				}
				return itemTypeEnd;
			}
		}

		int ISnapScrollRect.SnapTotalCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(787))
				{
					return WrappersManagerImpl.GetPatch(787).__Gen_Wrap_88(this);
				}
				return totalCount;
			}
		}

		int ISnapScrollRect.SnapChildCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(788))
				{
					return WrappersManagerImpl.GetPatch(788).__Gen_Wrap_88(this);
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
				if (WrappersManagerImpl.IsPatched(789))
				{
					return WrappersManagerImpl.GetPatch(789).__Gen_Wrap_21(this);
				}
				return IsDragging();
			}
		}

		bool ISnapScrollRect.SnapIsHorizontal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(790))
				{
					return WrappersManagerImpl.GetPatch(790).__Gen_Wrap_21(this);
				}
				return true;
			}
		}

		float ISnapScrollRect.CurrentVelocityAlongAxis
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(791))
				{
					return WrappersManagerImpl.GetPatch(791).__Gen_Wrap_15(this);
				}
				return Mathf.Abs(GetDimension(velocity));
			}
		}

		float ISnapScrollRect.ContentMainPos
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(792))
				{
					return WrappersManagerImpl.GetPatch(792).__Gen_Wrap_15(this);
				}
				if (!(m_Content == null))
				{
					return GetDimension(m_Content.anchoredPosition);
				}
				return 0f;
			}
		}

		private bool KeepAllResident
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(799))
				{
					return WrappersManagerImpl.GetPatch(799).__Gen_Wrap_21(this);
				}
				if (m_SnapSettings != null && m_SnapSettings.KeepAllResident)
				{
					return !m_SnapSettings.Loop;
				}
				return false;
			}
		}

		float ISnapScrollRect.GetViewMainSize()
		{
			if (WrappersManagerImpl.IsPatched(793))
			{
				return WrappersManagerImpl.GetPatch(793).__Gen_Wrap_15(this);
			}
			return GetAbsDimension(viewRect.rect.size);
		}

		float ISnapScrollRect.GetItemMainSize(int childIndex)
		{
			if (WrappersManagerImpl.IsPatched(794))
			{
				return WrappersManagerImpl.GetPatch(794).__Gen_Wrap_116(this, childIndex);
			}
			if (m_Content == null || childIndex < 0 || childIndex >= m_Content.childCount)
			{
				return 0f;
			}
			return GetSize(m_Content.GetChild(childIndex) as RectTransform, includeSpacing: false);
		}

		float ISnapScrollRect.ComputeCenterOffset(int childIndex)
		{
			if (WrappersManagerImpl.IsPatched(795))
			{
				return WrappersManagerImpl.GetPatch(795).__Gen_Wrap_116(this, childIndex);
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
			if (WrappersManagerImpl.IsPatched(797))
			{
				WrappersManagerImpl.GetPatch(797).__Gen_Wrap_16(this, scalar);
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
			if (WrappersManagerImpl.IsPatched(798))
			{
				WrappersManagerImpl.GetPatch(798).__Gen_Wrap_11(this);
			}
			else
			{
				StopMovement();
			}
		}

		private Bounds ItemBoundsInView(RectTransform rt)
		{
			if (WrappersManagerImpl.IsPatched(796))
			{
				return WrappersManagerImpl.GetPatch(796).__Gen_Wrap_219(this, rt);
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

		protected override bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			if (WrappersManagerImpl.IsPatched(800))
			{
				return WrappersManagerImpl.GetPatch(800).__Gen_Wrap_193(this, ref viewBounds, ref contentBounds);
			}
			if (!KeepAllResident || totalCount <= 0)
			{
				return base.UpdateItems(ref viewBounds, ref contentBounds);
			}
			if (itemTypeEnd - itemTypeStart >= totalCount)
			{
				return false;
			}
			if (itemTypeStart != 0 || itemTypeEnd != 0)
			{
				ReturnToTempPool(fromStart: false, m_Content.childCount);
				itemTypeStart = 0;
				itemTypeEnd = 0;
			}
			bool flag = false;
			while (itemTypeEnd < totalCount && !(NewItemAtEnd(includeSpacing: false) < 0f))
			{
				flag = true;
			}
			if (flag)
			{
				ClearTempPool();
			}
			return flag;
		}

		protected override void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(801))
			{
				WrappersManagerImpl.GetPatch(801).__Gen_Wrap_11(this);
			}
			else if (SnapController.IsDriving)
			{
				StopMovement();
				SnapController.TickDrive();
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
			if (WrappersManagerImpl.IsPatched(820))
			{
				WrappersManagerImpl.GetPatch(820).__Gen_Wrap_12(this, eventData);
				return;
			}
			base.OnBeginDrag(eventData);
			SnapController.OnBeginDrag();
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(822))
			{
				WrappersManagerImpl.GetPatch(822).__Gen_Wrap_12(this, eventData);
				return;
			}
			base.OnEndDrag(eventData);
			SnapController.OnEndDrag();
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(824))
			{
				WrappersManagerImpl.GetPatch(824).__Gen_Wrap_11(this);
				return;
			}
			SnapController.OnDisable();
			base.OnDisable();
		}

		public new bool <>iFixBaseProxy_UpdateItems(ref Bounds P0, ref Bounds P1)
		{
			return base.UpdateItems(ref P0, ref P1);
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
