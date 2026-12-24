namespace YIUIFramework
{
	public class ContentSizeFilterByRect : UIBehaviour, ILayoutElement
	{
		public enum FitMode
		{
			Width,
			Height,
			Both
		}

		[SerializeField]
		protected FitMode m_Fit = FitMode.Both;

		[NonSerialized]
		private RectTransform m_Rect;

		public FitMode fit
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2698))
				{
					return WrappersManagerImpl.GetPatch(2698).__Gen_Wrap_543(this);
				}
				return m_Fit;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2699))
				{
					WrappersManagerImpl.GetPatch(2699).__Gen_Wrap_544(this, value);
				}
				else
				{
					m_Fit = value;
				}
			}
		}

		private RectTransform rectTransform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2700))
				{
					return WrappersManagerImpl.GetPatch(2700).__Gen_Wrap_14(this);
				}
				if (m_Rect == null)
				{
					m_Rect = GetComponent<RectTransform>();
				}
				return m_Rect;
			}
		}

		float ILayoutElement.minWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2701))
				{
					return WrappersManagerImpl.GetPatch(2701).__Gen_Wrap_15(this);
				}
				return ((ILayoutElement)this).preferredWidth;
			}
		}

		float ILayoutElement.preferredWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2702))
				{
					return WrappersManagerImpl.GetPatch(2702).__Gen_Wrap_15(this);
				}
				if (m_Fit == FitMode.Both || m_Fit == FitMode.Width)
				{
					return rectTransform.rect.width;
				}
				return -1f;
			}
		}

		float ILayoutElement.flexibleWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2703))
				{
					return WrappersManagerImpl.GetPatch(2703).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		float ILayoutElement.minHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2704))
				{
					return WrappersManagerImpl.GetPatch(2704).__Gen_Wrap_15(this);
				}
				return ((ILayoutElement)this).preferredHeight;
			}
		}

		float ILayoutElement.preferredHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2705))
				{
					return WrappersManagerImpl.GetPatch(2705).__Gen_Wrap_15(this);
				}
				if (m_Fit == FitMode.Both || m_Fit == FitMode.Height)
				{
					return rectTransform.rect.height;
				}
				return -1f;
			}
		}

		float ILayoutElement.flexibleHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2706))
				{
					return WrappersManagerImpl.GetPatch(2706).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		int ILayoutElement.layoutPriority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2707))
				{
					return WrappersManagerImpl.GetPatch(2707).__Gen_Wrap_88(this);
				}
				return 1;
			}
		}

		void ILayoutElement.CalculateLayoutInputHorizontal()
		{
			if (WrappersManagerImpl.IsPatched(2708))
			{
				WrappersManagerImpl.GetPatch(2708).__Gen_Wrap_11(this);
			}
		}

		void ILayoutElement.CalculateLayoutInputVertical()
		{
			if (WrappersManagerImpl.IsPatched(2709))
			{
				WrappersManagerImpl.GetPatch(2709).__Gen_Wrap_11(this);
			}
		}

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2710))
			{
				WrappersManagerImpl.GetPatch(2710).__Gen_Wrap_11(this);
				return;
			}
			base.OnEnable();
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2711))
			{
				WrappersManagerImpl.GetPatch(2711).__Gen_Wrap_11(this);
				return;
			}
			base.OnDisable();
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}

		public void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}
	}
}
