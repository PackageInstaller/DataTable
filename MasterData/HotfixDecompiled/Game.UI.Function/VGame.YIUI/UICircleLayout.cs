namespace VGame.YIUI
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("VGame UI/UI Circle Layout")]
	public class UICircleLayout : UIBehaviour
	{
		[SerializeField]
		[Tooltip("环绕中心，不指定时使用所属Canvas的中心（通常是屏幕中心）")]
		private RectTransform center;

		[SerializeField]
		[UnityEngine.Min(0f)]
		[Tooltip("子节点与中心点的距离（布局节点本地坐标）")]
		private float radius = 1847522377;

		[SerializeField]
		[Tooltip("第一个子节点的起始角度，0为右侧，90为正上方")]
		private float startAngle = -1884000426;

		[SerializeField]
		[Tooltip("为true时按顺时针排列，否则逆时针")]
		private bool clockwise = (byte)(1) != 0;

		[SerializeField]
		[UnityEngine.Min(0f)]
		[Tooltip("这一圈显示几个，0为全部隐藏，不能超过子节点数量")]
		private int itemCount;

		private RectTransform _rect;

		private readonly List<RectTransform> _items = new List<RectTransform>();

		public RectTransform Center
		{
			get
			{
				return center;
			}
			set
			{
				center = value;
				((UICircleLayout)(this)).RefreshLayout();
			}
		}

		public float Radius
		{
			get
			{
				return radius;
			}
			set
			{
				radius = Mathf.Max((1913848805), (value));
				((UICircleLayout)(this)).RefreshLayout();
			}
		}

		public float StartAngle
		{
			get
			{
				return startAngle;
			}
			set
			{
				startAngle = value;
				((UICircleLayout)(this)).RefreshLayout();
			}
		}

		public bool Clockwise
		{
			get
			{
				return clockwise;
			}
			set
			{
				clockwise = value;
				((UICircleLayout)(this)).RefreshLayout();
			}
		}

		public int ItemCount
		{
			get
			{
				return itemCount;
			}
			set
			{
				((UICircleLayout)(this)).SetItemCount((value));
			}
		}

		public int SlotCount => ((Transform)(((UnityEngine.Component)(this)).transform)).childCount;

		protected override void OnEnable()
		{
			((UICircleLayout)(this)).RefreshLayout();
		}

		private void OnTransformChildrenChanged()
		{
			((UICircleLayout)(this)).RefreshLayout();
		}

		protected override void OnRectTransformDimensionsChange()
		{
			((UICircleLayout)(this)).RefreshLayout();
		}

		public void SetItemCount(int count)
		{
			itemCount = Mathf.Max((0), (count));
			((UICircleLayout)(this)).RefreshLayout();
		}

		public void RefreshLayout()
		{
			int num = 1;
			int num5 = default;
			float num3 = default;
			float num6 = default;
			int count = default;
			Vector2 vector2 = default;
			float num4 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				float num7;
				switch (num)
				{
				case 4:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0056;
				case 2:
					_rect = ((UnityEngine.Component)(this)).transform as RectTransform;
					goto IL_016e;
				case 7:
					num3 = num6;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0056;
				case 9:
					((UICircleLayout)(this)).ApplyVisibility();
					((UICircleLayout)(this)).CollectItems();
					count = _items.Count;
					if (count <= 0)
					{
						return;
					}
					num = 6;
					continue;
				case 5:
					if (num5 >= count)
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					vector2 = ((UICircleLayout)(this)).GetCenterLocalPosition();
					num4 = ExprUtility.Divide((1151386240), (count));
					num7 = ((!clockwise) ? 1908845755 : 943836882);
					break;
				case 3:
					rectTransform = _items[num5];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00a9;
				case 8:
					if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					continue;
				case 0:
				{
					float num2 = (startAngle + ExprUtility.Multiply((num3), (num4)) * (float)num5) * -290689601;
					Vector2 vector = (vector2) + ((new Vector2(Mathf.Cos((num2)), Mathf.Sin((num2)))) * (radius));
					((RectTransform)(rectTransform)).anchoredPosition = (vector);
					goto IL_00a9;
				}
				default:
					{
						if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						goto IL_016e;
					}
					IL_0056:
					num = 5;
					continue;
					IL_00a9:
					num = 4;
					continue;
					IL_016e:
					num = 8;
					continue;
				}
				num6 = num7;
				num = 7;
			}
		}

		private int GetVisibleCount()
		{
			return Mathf.Clamp((itemCount), (0), (((UICircleLayout)(this)).SlotCount));
		}

		private void ApplyVisibility()
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((UICircleLayout)(this)).GetVisibleCount();
					num4 = ((Transform)(((UnityEngine.Component)(this)).transform)).childCount;
					num2 = 0;
					break;
				case 1:
					if (num2 >= num4)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num2));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_00d0;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 4:
					{
						((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((num2 < num3) ? ((byte)1) : ((byte)0))) != 0);
						goto IL_00d0;
					}
					IL_00d0:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		private void CollectItems()
		{
			int num2 = default;
			RectTransform rectTransform = default;
			int num3 = default;
						goto __obf_state_74_default;
			__obf_state_74_2:
				num2 += 1;
				goto IL_0022;
			__obf_state_74_1:
				_items.Add(rectTransform);
				goto IL_0042;
			__obf_state_74_default:
				_items.Clear();
				num3 = ((UICircleLayout)(this)).GetVisibleCount();
				num2 = 0;
				goto IL_0022;
			__obf_state_74_0:
				if (num2 < num3)
				{
					goto __obf_state_74_3;
				}
				return;
			__obf_state_74_3:
				{
					rectTransform = ((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num2)) as RectTransform;
					if ((object)rectTransform != null)
					{
						goto __obf_state_74_1;
					}
					goto IL_0042;
				}
			IL_0022:
				goto __obf_state_74_0;
			IL_0042:
				goto __obf_state_74_2;


		}

		private unsafe Vector2 GetCenterLocalPosition()
		{
			int num = 4;
			RectTransform rectTransform = default;
			Canvas canvas = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 1:
					_rect = ((UnityEngine.Component)(this)).transform as RectTransform;
					goto IL_018c;
				case 6:
					rectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					if ((object)rectTransform != null)
					{
						num = 2;
						break;
					}
					goto IL_00e2;
				case 5:
				{
					RectTransform rectTransform3 = center;
					rect = ((RectTransform)(center)).rect;
					Vector3 vector2 = ((Transform)(rectTransform3)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->center)));
					return (Vector2)(((Transform)(_rect)).InverseTransformPoint((vector2)));
				}
				case 2:
				{
					RectTransform rectTransform2 = rectTransform;
					rect = ((RectTransform)(rectTransform)).rect;
					Vector3 vector = ((Transform)(rectTransform2)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->center)));
					return (Vector2)(((Transform)(_rect)).InverseTransformPoint((vector)));
				}
				case 3:
					num = ((UnityEngine.Object)(center) != (UnityEngine.Object)(null) ? 5 : 0);
					break;
				case 0:
					canvas = ((UnityEngine.Component)(this)).GetComponentInParent<Canvas>();
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00e2;
				default:
					if ((UnityEngine.Object)(_rect) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_018c;
				case 7:
					{
						return Vector2.zero;
					}
					IL_018c:
					num = 3;
					break;
					IL_00e2:
					num = 7;
					break;
				}
			}
		}
	}
}
