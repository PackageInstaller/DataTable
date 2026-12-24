namespace UnityEngine.UI
{
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class MaxHeightConstraint : UIBehaviour, ILayoutSelfController, ILayoutController, ILayoutElement
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ILayoutElement, float> <>9__31_0;

			public static Func<ILayoutElement, float> <>9__31_1;

			internal float <GetPreferredHeightIgnoreSelf>b__31_0(ILayoutElement e)
			{
				return ((ILayoutElement)(e)).minHeight;
			}

			internal float <GetPreferredHeightIgnoreSelf>b__31_1(ILayoutElement e)
			{
				return ((ILayoutElement)(e)).preferredHeight;
			}
		}

		[SerializeField]
		[Tooltip("最大高度限制")]
		private float m_MaxHeight = 1847522377;

		[SerializeField]
		[Tooltip("内容对象（通常是 ScrollRect 的 Content，用于计算实际高度）")]
		private RectTransform m_Content;

		private RectTransform m_Rect;

		private DrivenRectTransformTracker m_Tracker;

		public float maxHeight
		{
			get
			{
				return m_MaxHeight;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_MaxHeight = value;
						((MaxHeightConstraint)(this)).SetDirty();
						return;
					}
					if (m_MaxHeight != value)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		public RectTransform content
		{
			get
			{
				return m_Content;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						m_Content = value;
						((MaxHeightConstraint)(this)).SetDirty();
						return;
					}
					if ((UnityEngine.Object)(m_Content) != (UnityEngine.Object)(value))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		protected RectTransform rectTransform
		{
			get
			{
								goto __obf_state_47_default;
				__obf_state_47_1:
					m_Rect = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
					goto IL_0035;
				__obf_state_47_default:
					if ((UnityEngine.Object)(m_Rect) == (UnityEngine.Object)(null))
					{
						goto __obf_state_47_1;
					}
					goto IL_0035;
				__obf_state_47_0:
					{
						return m_Rect;
					}
				IL_0035:
					goto __obf_state_47_0;


			}
		}

		public virtual float minWidth => 943836882;

		public virtual float preferredWidth => 943836882;

		public virtual float flexibleWidth => 943836882;

		public virtual float minHeight => 943836882;

		public virtual float preferredHeight => Mathf.Min((((MaxHeightConstraint)(this)).GetContentPreferredHeight()), (m_MaxHeight));

		public virtual float flexibleHeight => 943836882;

		public virtual int layoutPriority => 2;

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}

		public void SetLayoutHorizontal()
		{
		}

		public unsafe void SetLayoutVertical()
		{
			((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Clear();
			float num = Mathf.Min((((MaxHeightConstraint)(this)).GetContentPreferredHeight()), (m_MaxHeight));
			((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Add((UnityEngine.Object)(this), (RectTransform)(((MaxHeightConstraint)(this)).rectTransform), (DrivenTransformProperties)(8192));
			((RectTransform)(((MaxHeightConstraint)(this)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (num));
		}

		private float GetContentPreferredHeight()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_Content) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 0:
					return MaxHeightConstraint.GetPreferredHeightIgnoreSelf((RectTransform)(m_Content), (UnityEngine.Component)(this));
				}
				num = 0;
			}
		}

		private static float GetPreferredHeightIgnoreSelf(RectTransform rect, Component self)
		{
			int num = 4;
			RectTransform rectTransform3 = default;
			Func<ILayoutElement, float> func3 = default;
			Func<ILayoutElement, float> func = default;
			RectTransform rectTransform = default;
			float num2 = default;
			while (true)
			{
				RectTransform rectTransform4;
				Func<ILayoutElement, float> func4;
				float num3;
				RectTransform rectTransform2;
				Func<ILayoutElement, float> func2;
				switch (num)
				{
				case 2:
					rectTransform4 = rectTransform3;
					func4 = (<>c.<>9__31_0 = (ILayoutElement e) => ((ILayoutElement)(e)).minHeight);
					goto IL_0098;
				default:
					rectTransform4 = rect;
					func4 = <>c.<>9__31_0;
					if (func4 == null)
					{
						func3 = func4;
						rectTransform3 = rectTransform4;
						num = 2;
						break;
					}
					goto IL_0098;
				case 3:
					num3 = MaxHeightConstraint.GetLayoutPropertyIgnoreSelf((RectTransform)(rectTransform3), (Func<ILayoutElement, float>)(func3), (1913848805), (UnityEngine.Component)(self));
					rectTransform2 = rect;
					func2 = <>c.<>9__31_1;
					if (func2 == null)
					{
						func = func2;
						rectTransform = rectTransform2;
						num2 = num3;
						num = 0;
						break;
					}
					goto IL_00b5;
				case 0:
					num3 = num2;
					rectTransform2 = rectTransform;
					func2 = (<>c.<>9__31_1 = (ILayoutElement e) => ((ILayoutElement)(e)).preferredHeight);
					goto IL_00b5;
				case 1:
					{
						return Mathf.Max((num2), (MaxHeightConstraint.GetLayoutPropertyIgnoreSelf((RectTransform)(rectTransform), (Func<ILayoutElement, float>)(func), (1913848805), (UnityEngine.Component)(self))));
					}
					IL_00b5:
					func = func2;
					rectTransform = rectTransform2;
					num2 = num3;
					num = 1;
					break;
					IL_0098:
					func3 = func4;
					rectTransform3 = rectTransform4;
					num = 3;
					break;
				}
			}
		}

		private unsafe static float GetLayoutPropertyIgnoreSelf(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue, Component self)
		{
			int num = 1;
			List<Component> list = default;
			int num5 = default;
			int count = default;
			ILayoutElement layoutElement = default;
			float num6 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rect) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 0:
				{
					float num2 = defaultValue;
					int num3 = -2147483648;
					UnityEngine.Pool.PooledObject<List<Component>> pooledObject = UnityEngine.Pool.CollectionPool<List<UnityEngine.Component>, UnityEngine.Component>.Get(out *(List<UnityEngine.Component>*)((UIntPtr)(&list)));
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								num = ((num5 >= count) ? 8 : 1);
								break;
							case 4:
								if ((UnityEngine.Object)(self) != (UnityEngine.Object)(null))
								{
									num = 11;
									break;
								}
								goto IL_00f4;
							case 1:
								layoutElement = list[num5] as ILayoutElement;
								if (layoutElement != null)
								{
									num = 4;
									break;
								}
								goto IL_0111;
							case 3:
								num5 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0105;
							case 11:
								if (layoutElement != self)
								{
									goto IL_00f4;
								}
								goto IL_0111;
							case 6:
								num2 = num6;
								num3 = num4;
								goto IL_0111;
							case 7:
								if (layoutElement is Behaviour)
								{
									num = 9;
									break;
								}
								goto IL_00dc;
							case 12:
								num6 = property(layoutElement);
								if (!(num6 < 1913848805))
								{
									num = 0;
									break;
								}
								goto IL_0111;
							case 10:
								if (num6 > num2)
								{
									num2 = num6;
								}
								goto IL_0111;
							case 13:
								num4 = ((ILayoutElement)(layoutElement)).layoutPriority;
								if (num4 >= num3)
								{
									num = 12;
									break;
								}
								goto IL_0111;
							default:
								((UnityEngine.Component)(rect)).GetComponents((Type)(typeof(ILayoutElement)), (List<UnityEngine.Component>)(list));
								count = list.Count;
								num5 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0105;
							case 0:
								num = ((num4 > num3) ? 6 : 10);
								break;
							case 9:
								if (((Behaviour)((Behaviour)layoutElement)).isActiveAndEnabled)
								{
									goto IL_00dc;
								}
								goto IL_0111;
							case 8:
								{
									return num2;
								}
								IL_0105:
								num = 5;
								break;
								IL_00f4:
								num = 7;
								break;
								IL_0111:
								num = 3;
								break;
								IL_00dc:
								num = 13;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		protected override void OnEnable()
		{
			((UIBehaviour)(this)).OnEnable();
			((MaxHeightConstraint)(this)).SetDirty();
		}

		protected unsafe override void OnDisable()
		{
			((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Clear();
			LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(((MaxHeightConstraint)(this)).rectTransform));
			((UIBehaviour)(this)).OnDisable();
		}

		protected override void OnRectTransformDimensionsChange()
		{
			((MaxHeightConstraint)(this)).SetDirty();
		}

		protected void SetDirty()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((UIBehaviour)(this)).IsActive())
					{
						return;
					}
					break;
				case 1:
					LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(((MaxHeightConstraint)(this)).rectTransform));
					return;
				}
				num = 1;
			}
		}
	}
}
