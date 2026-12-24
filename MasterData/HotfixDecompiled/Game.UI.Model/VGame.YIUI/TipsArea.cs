namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class TipsArea : UIBehaviour
	{
		private RectTransform m_CanvasRectTransform;

		public RectTransform InfoArea;

		public bool LeftFirst = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool AlignTopOnOverflow { get; set; }

		protected override void Awake()
		{
			Canvas canvas = default;
						goto __obf_state_17_default;
			__obf_state_17_1:
				canvas = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInParent<Canvas>((((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_17_0;
				}
				return;
			__obf_state_17_default:
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_CanvasRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_17_1;
				}
				return;
			__obf_state_17_0:
				m_CanvasRectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
				return;


		}

		public unsafe Vector2 GetCurPos()
		{
			int num = 4;
			float num3 = default;
			Vector3[] array = default;
			Vector2 vector = default;
			Vector3[] array2 = default;
			int num4 = default;
			float num5 = default;
			float num2 = default;
			Canvas canvas = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((TipsArea)(this)).AlignTopOnOverflow)
					{
						num = 5;
						break;
					}
					goto IL_01e7;
				case 6:
					num3 = Mathf.Clamp((num3), (array[0].y + ExprUtility.Divide((vector.y), (-1492999995))), (array[1].y - vector.y / -1492999995));
					goto IL_01e7;
				case 7:
					array2[num4] = ((Transform)(m_CanvasRectTransform)).InverseTransformPoint((array2[num4]));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_017d;
				case 5:
					num3 = array[ExprUtility.Xor((-2097817526), (-2097817525))].y - vector.y / -1492999995;
					goto IL_01e7;
				case 9:
					array2 = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];
					((RectTransform)(InfoArea)).GetWorldCorners((array2));
					num4 = 0;
					goto IL_017d;
				case 11:
					return new Vector2(num5, num3);
				case 3:
				{
					num5 = ExprUtility.Subtract((array2[1].x), (vector.x / -1492999995));
					num2 = array2[2].x + vector.x / -1492999995;
					bool flag = ExprUtility.Add((array[0].x), (vector.x / -1492999995)) < num5;
					bool flag2 = array[2].x - ExprUtility.Divide((vector.x), (-1492999995)) > num2;
					num = ((LeftFirst && (flag || !flag2)) ? 11 : 2);
					break;
				}
				default:
					if ((UnityEngine.Object)(m_CanvasRectTransform) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_0065;
				case 8:
				{
					array = new Vector3[4];
					((RectTransform)(m_CanvasRectTransform)).GetLocalCorners((array));
					Rect rect = ((RectTransform)(((UnityEngine.Component)(this)).transform as RectTransform)).rect;
					vector = ((Rect*)((nint)(&rect)))->size;
					rect = ((RectTransform)(InfoArea)).rect;
					((Rect*)((nint)(&rect)))->size;
					num3 = array2[ExprUtility.Xor((-2097817526), (-2097817525))].y - ExprUtility.Divide((vector.y), (-1492999995));
					num = ((!(ExprUtility.Add((array[0].y), (ExprUtility.Divide((vector.y), (-1492999995)))) < ExprUtility.Subtract((array[1].y), (vector.y / -1492999995)))) ? 1 : 6);
					break;
				}
				case 12:
					m_CanvasRectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					goto IL_0065;
				case 0:
					num = ((num4 >= 4) ? 8 : 7);
					break;
				case 10:
					canvas = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInParent<Canvas>((((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0065;
				case 2:
					{
						return new Vector2(num2, num3);
					}
					IL_017d:
					num = 0;
					break;
					IL_0065:
					num = 9;
					break;
					IL_01e7:
					num = 3;
					break;
				}
			}
		}

		public void Update()
		{
			Vector2 vector = ((TipsArea)(this)).GetCurPos();
			Vector3 vector2 = ((Transform)(m_CanvasRectTransform)).TransformPoint(((Vector3)(vector)));
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector2);
		}
	}
}
