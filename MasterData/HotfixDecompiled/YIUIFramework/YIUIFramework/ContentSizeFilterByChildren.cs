namespace YIUIFramework
{
	public class ContentSizeFilterByChildren : UIBehaviour, ILayoutElement, ILayoutSelfController, ILayoutController, ILayoutGroup
	{
		public enum FitMode
		{
			Width,
			Height,
			Both
		}

		public enum SizeMode
		{
			Add,
			Max
		}

		[SerializeField]
		protected SizeMode m_Size;

		[SerializeField]
		protected FitMode m_Fit = FitMode.Height;

		[SerializeField]
		protected float m_MaxSize = 2.1474836E+09f;

		[SerializeField]
		protected int m_layoutPriority = 1;

		[SerializeField]
		protected float m_minWidth = -1f;

		[SerializeField]
		protected float m_minHeight = -1f;

		[SerializeField]
		protected float m_Space;

		[NonSerialized]
		private RectTransform m_Rect;

		private HorizontalOrVerticalLayoutGroup m_LayoutGroup;

		public FitMode fit
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2672))
				{
					return WrappersManagerImpl.GetPatch(2672).__Gen_Wrap_541(this);
				}
				return m_Fit;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2673))
				{
					WrappersManagerImpl.GetPatch(2673).__Gen_Wrap_542(this, value);
				}
				else
				{
					m_Fit = value;
				}
			}
		}

		public float maxSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2674))
				{
					return WrappersManagerImpl.GetPatch(2674).__Gen_Wrap_15(this);
				}
				return m_MaxSize;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2675))
				{
					WrappersManagerImpl.GetPatch(2675).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_MaxSize = value;
				}
			}
		}

		public int layoutPriority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2676))
				{
					return WrappersManagerImpl.GetPatch(2676).__Gen_Wrap_88(this);
				}
				return m_layoutPriority;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2677))
				{
					WrappersManagerImpl.GetPatch(2677).__Gen_Wrap_18(this, value);
				}
				else
				{
					m_layoutPriority = value;
				}
			}
		}

		public float minWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2678))
				{
					return WrappersManagerImpl.GetPatch(2678).__Gen_Wrap_15(this);
				}
				return m_minWidth;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2679))
				{
					WrappersManagerImpl.GetPatch(2679).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_minWidth = value;
				}
			}
		}

		public float minHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2680))
				{
					return WrappersManagerImpl.GetPatch(2680).__Gen_Wrap_15(this);
				}
				return m_minHeight;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2681))
				{
					WrappersManagerImpl.GetPatch(2681).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_minHeight = value;
				}
			}
		}

		private RectTransform rectTransform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2682))
				{
					return WrappersManagerImpl.GetPatch(2682).__Gen_Wrap_14(this);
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
				if (WrappersManagerImpl.IsPatched(2686))
				{
					return WrappersManagerImpl.GetPatch(2686).__Gen_Wrap_15(this);
				}
				return m_minWidth;
			}
		}

		float ILayoutElement.preferredWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2687))
				{
					return WrappersManagerImpl.GetPatch(2687).__Gen_Wrap_15(this);
				}
				float num = -1f;
				float num2 = -2f;
				if (m_Fit == FitMode.Width || m_Fit == FitMode.Both)
				{
					num2 = 0f;
					num = 0f;
					float num3 = m_Space;
					if (m_LayoutGroup != null)
					{
						num = num + (float)m_LayoutGroup.padding.left + (float)m_LayoutGroup.padding.right;
						if (m_LayoutGroup is HorizontalLayoutGroup)
						{
							num3 = m_LayoutGroup.spacing;
						}
					}
					int num4 = 1;
					for (int i = 0; i < this.rectTransform.childCount; i++)
					{
						RectTransform rectTransform = this.rectTransform.GetChild(i) as RectTransform;
						if (!rectTransform.gameObject.activeSelf)
						{
							continue;
						}
						ILayoutIgnorer component = rectTransform.GetComponent<ILayoutIgnorer>();
						if (component != null && component.ignoreLayout)
						{
							continue;
						}
						if (m_Size == SizeMode.Add)
						{
							num += Mathf.Max(0f, LayoutUtility.GetPreferredWidth(rectTransform));
							if (num4 == 0)
							{
								num += num3;
							}
							if (num4 == 1)
							{
								num4 = 0;
							}
						}
						else if (m_Size == SizeMode.Max)
						{
							num2 = Mathf.Max(num2, LayoutUtility.GetPreferredWidth(rectTransform) + num);
						}
					}
					if (m_Size == SizeMode.Max)
					{
						num = num2;
					}
					num = Mathf.Min(maxSize, num);
					if (minWidth > 0f)
					{
						num = Mathf.Max(minWidth, num);
					}
				}
				return num;
			}
		}

		float ILayoutElement.flexibleWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2688))
				{
					return WrappersManagerImpl.GetPatch(2688).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		float ILayoutElement.minHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2689))
				{
					return WrappersManagerImpl.GetPatch(2689).__Gen_Wrap_15(this);
				}
				return m_minHeight;
			}
		}

		float ILayoutElement.preferredHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2690))
				{
					return WrappersManagerImpl.GetPatch(2690).__Gen_Wrap_15(this);
				}
				float num = -1f;
				float num2 = 0f;
				if (m_Fit == FitMode.Height || m_Fit == FitMode.Both)
				{
					num = 0f;
					float num3 = m_Space;
					if (m_LayoutGroup != null)
					{
						num = num + (float)m_LayoutGroup.padding.top + (float)m_LayoutGroup.padding.bottom;
						if (m_LayoutGroup is VerticalLayoutGroup)
						{
							num3 = m_LayoutGroup.spacing;
						}
					}
					int num4 = 1;
					for (int i = 0; i < this.rectTransform.childCount; i++)
					{
						RectTransform rectTransform = this.rectTransform.GetChild(i) as RectTransform;
						if (!rectTransform.gameObject.activeSelf)
						{
							continue;
						}
						ILayoutIgnorer component = rectTransform.GetComponent<ILayoutIgnorer>();
						if (component != null && component.ignoreLayout)
						{
							continue;
						}
						if (m_Size == SizeMode.Add)
						{
							num += Mathf.Max(0f, LayoutUtility.GetPreferredHeight(rectTransform));
							if (num4 == 0)
							{
								num += num3;
							}
							if (num4 == 1)
							{
								num4 = 0;
							}
						}
						else if (m_Size == SizeMode.Max)
						{
							num2 = Mathf.Max(num2, LayoutUtility.GetPreferredHeight(rectTransform) + num);
						}
					}
					if (m_Size == SizeMode.Max)
					{
						num = num2;
					}
					num = Mathf.Min(maxSize, num);
					if (minHeight > 0f)
					{
						num = Mathf.Max(minHeight, num);
					}
				}
				return num;
			}
		}

		float ILayoutElement.flexibleHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2691))
				{
					return WrappersManagerImpl.GetPatch(2691).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		int ILayoutElement.layoutPriority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2692))
				{
					return WrappersManagerImpl.GetPatch(2692).__Gen_Wrap_88(this);
				}
				return m_layoutPriority;
			}
		}

		public void AutoSize()
		{
			if (WrappersManagerImpl.IsPatched(2683))
			{
				WrappersManagerImpl.GetPatch(2683).__Gen_Wrap_11(this);
				return;
			}
			if (m_Fit == FitMode.Width || m_Fit == FitMode.Both)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ((ILayoutElement)this).preferredWidth);
			}
			if (m_Fit == FitMode.Height || m_Fit == FitMode.Both)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, ((ILayoutElement)this).preferredHeight);
			}
		}

		void ILayoutController.SetLayoutHorizontal()
		{
			if (WrappersManagerImpl.IsPatched(2684))
			{
				WrappersManagerImpl.GetPatch(2684).__Gen_Wrap_11(this);
			}
			else
			{
				AutoSize();
			}
		}

		void ILayoutController.SetLayoutVertical()
		{
			if (WrappersManagerImpl.IsPatched(2685))
			{
				WrappersManagerImpl.GetPatch(2685).__Gen_Wrap_11(this);
			}
			else
			{
				AutoSize();
			}
		}

		void ILayoutElement.CalculateLayoutInputHorizontal()
		{
			if (WrappersManagerImpl.IsPatched(2693))
			{
				WrappersManagerImpl.GetPatch(2693).__Gen_Wrap_11(this);
			}
			else
			{
				AutoSize();
			}
		}

		void ILayoutElement.CalculateLayoutInputVertical()
		{
			if (WrappersManagerImpl.IsPatched(2694))
			{
				WrappersManagerImpl.GetPatch(2694).__Gen_Wrap_11(this);
			}
			else
			{
				AutoSize();
			}
		}

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2695))
			{
				WrappersManagerImpl.GetPatch(2695).__Gen_Wrap_11(this);
				return;
			}
			base.OnEnable();
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2696))
			{
				WrappersManagerImpl.GetPatch(2696).__Gen_Wrap_11(this);
				return;
			}
			base.OnDisable();
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}

		protected override void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2697))
			{
				WrappersManagerImpl.GetPatch(2697).__Gen_Wrap_11(this);
			}
			else
			{
				m_LayoutGroup = GetComponent<HorizontalOrVerticalLayoutGroup>();
			}
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}

		public void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}

		public void <>iFixBaseProxy_Awake()
		{
			base.Awake();
		}
	}
}
