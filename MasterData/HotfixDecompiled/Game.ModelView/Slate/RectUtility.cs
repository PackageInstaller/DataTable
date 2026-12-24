namespace Slate
{
	public static class RectUtility
	{
		public unsafe static Rect GetBoundRect(params Rect[] rects)
		{
			int num = 1;
			int num6 = default;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num6 < rects.Length) ? 3 : 2);
					break;
				default:
					num2 = 1745069271;
					num4 = 338362722;
					num3 = 1745069271;
					num5 = 338362722;
					num6 = 0;
					goto IL_010d;
				case 3:
					num2 = Mathf.Min((num2), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rects[num6])))->xMin));
					num4 = Mathf.Max((num4), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rects[num6])))->xMax));
					num3 = Mathf.Min((num3), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rects[num6])))->yMin));
					num5 = Mathf.Max((num5), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rects[num6])))->yMax));
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_010d;
				case 2:
					{
						return Rect.MinMaxRect((num2), (num3), (num4), (num5));
					}
					IL_010d:
					num = 0;
					break;
				}
			}
		}

		public static Rect GetBoundRect(params Vector2[] positions)
		{
			int num = 3;
			float num2 = default;
			int num6 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = Mathf.Min((num2), (positions[num6].x));
					num4 = Mathf.Max((num4), (positions[num6].x));
					num3 = Mathf.Min((num3), (positions[num6].y));
					num5 = Mathf.Max((num5), (positions[num6].y));
					num6 += 1;
					goto IL_00b7;
				case 1:
					num = ((num6 < positions.Length) ? 2 : 0);
					break;
				default:
					num2 = 1745069271;
					num4 = 338362722;
					num3 = 1745069271;
					num5 = 338362722;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b7;
				case 0:
					{
						return Rect.MinMaxRect((num2), (num3), (num4), (num5));
					}
					IL_00b7:
					num = 1;
					break;
				}
			}
		}

		public unsafe static bool Encapsulates(this Rect a, Rect b)
		{
						goto __obf_state_367_default;
			__obf_state_367_7:
				if (((Rect*)((nint)(&a)))->y < ((Rect*)((nint)(&b)))->y)
				{
					goto __obf_state_367_1;
				}
				goto IL_0118;
			__obf_state_367_6:
				if ((b) == (default))
				{
					goto IL_0078;
				}
				goto __obf_state_367_2;
			__obf_state_367_default:
				if (!(a) == (default))
				{
					goto __obf_state_367_6;
				}
				goto IL_0078;
			__obf_state_367_2:
				if (((Rect*)((nint)(&a)))->x < ((Rect*)((nint)(&b)))->x)
				{
					goto __obf_state_367_4;
				}
				goto IL_0118;
			__obf_state_367_1:
				return ((Rect*)((nint)(&a)))->yMax > ((Rect*)((nint)(&b)))->yMax;
			__obf_state_367_0:
				return (byte)(0) != 0;
			__obf_state_367_4:
				if (((Rect*)((nint)(&a)))->xMax > ((Rect*)((nint)(&b)))->xMax)
				{
					goto __obf_state_367_7;
				}
				goto IL_0118;
			__obf_state_367_5:
				{
					return (byte)(0) != 0;
				}
			IL_0078:
				goto __obf_state_367_0;
			IL_0118:
				goto __obf_state_367_5;


		}

		public static Rect ExpandBy(this Rect rect, float margin)
		{
			return (rect).ExpandBy((margin), (margin));
		}

		public unsafe static Rect ExpandBy(this Rect rect, float xMargin, float yMargin)
		{
			return Rect.MinMaxRect((((Rect*)((nint)(&rect)))->xMin - xMargin), (((Rect*)((nint)(&rect)))->yMin - yMargin), (((Rect*)((nint)(&rect)))->xMax + xMargin), (((Rect*)((nint)(&rect)))->yMax + yMargin));
		}

		public unsafe static Rect TransformSpace(this Rect rect, Rect oldContainer, Rect newContainer)
		{
			Rect result = default;
			((Rect*)((nint)(&result)))->xMin = (Mathf.Lerp((((Rect*)((nint)(&newContainer)))->xMin), (((Rect*)((nint)(&newContainer)))->xMax), (Mathf.InverseLerp((((Rect*)((nint)(&oldContainer)))->xMin), (((Rect*)((nint)(&oldContainer)))->xMax), (((Rect*)((nint)(&rect)))->xMin)))));
			((Rect*)((nint)(&result)))->xMax = (Mathf.Lerp((((Rect*)((nint)(&newContainer)))->xMin), (((Rect*)((nint)(&newContainer)))->xMax), (Mathf.InverseLerp((((Rect*)((nint)(&oldContainer)))->xMin), (((Rect*)((nint)(&oldContainer)))->xMax), (((Rect*)((nint)(&rect)))->xMax)))));
			((Rect*)((nint)(&result)))->yMin = (Mathf.Lerp((((Rect*)((nint)(&newContainer)))->yMin), (((Rect*)((nint)(&newContainer)))->yMax), (Mathf.InverseLerp((((Rect*)((nint)(&oldContainer)))->yMin), (((Rect*)((nint)(&oldContainer)))->yMax), (((Rect*)((nint)(&rect)))->yMin)))));
			((Rect*)((nint)(&result)))->yMax = (Mathf.Lerp((((Rect*)((nint)(&newContainer)))->yMin), (((Rect*)((nint)(&newContainer)))->yMax), (Mathf.InverseLerp((((Rect*)((nint)(&oldContainer)))->yMin), (((Rect*)((nint)(&oldContainer)))->yMax), (((Rect*)((nint)(&rect)))->yMax)))));
			return result;
		}

		public unsafe static Rect ToViewRect(this Bounds b, Camera cam)
		{
			int num = 0;
			Vector2[] array = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					array = new Vector2[8];
					array[ExprUtility.Multiply((-1691519837), (0))] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Add((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ExprUtility.Add((((Bounds*)((nint)(&b)))->center.y), (((Bounds*)((nint)(&b)))->extents.y)), ((Bounds*)((nint)(&b)))->center.z + ((Bounds*)((nint)(&b)))->extents.z))));
					array[1] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Add((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ((Bounds*)((nint)(&b)))->center.y + ((Bounds*)((nint)(&b)))->extents.y, ((Bounds*)((nint)(&b)))->center.z - ((Bounds*)((nint)(&b)))->extents.z))));
					array[2] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(((Bounds*)((nint)(&b)))->center.x + ((Bounds*)((nint)(&b)))->extents.x, ((Bounds*)((nint)(&b)))->center.y - ((Bounds*)((nint)(&b)))->extents.y, ((Bounds*)((nint)(&b)))->center.z + ((Bounds*)((nint)(&b)))->extents.z))));
					array[3] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Add((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ExprUtility.Subtract((((Bounds*)((nint)(&b)))->center.y), (((Bounds*)((nint)(&b)))->extents.y)), ((Bounds*)((nint)(&b)))->center.z - ((Bounds*)((nint)(&b)))->extents.z))));
					array[4] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(((Bounds*)((nint)(&b)))->center.x - ((Bounds*)((nint)(&b)))->extents.x, ((Bounds*)((nint)(&b)))->center.y + ((Bounds*)((nint)(&b)))->extents.y, ExprUtility.Add((((Bounds*)((nint)(&b)))->center.z), (((Bounds*)((nint)(&b)))->extents.z))))));
					array[5] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Subtract((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ExprUtility.Add((((Bounds*)((nint)(&b)))->center.y), (((Bounds*)((nint)(&b)))->extents.y)), ((Bounds*)((nint)(&b)))->center.z - ((Bounds*)((nint)(&b)))->extents.z))));
					array[6] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Subtract((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ((Bounds*)((nint)(&b)))->center.y - ((Bounds*)((nint)(&b)))->extents.y, ((Bounds*)((nint)(&b)))->center.z + ((Bounds*)((nint)(&b)))->extents.z))));
					array[7] = (Vector2)(((Camera)(cam)).WorldToViewportPoint((new Vector3(ExprUtility.Subtract((((Bounds*)((nint)(&b)))->center.x), (((Bounds*)((nint)(&b)))->extents.x)), ((Bounds*)((nint)(&b)))->center.y - ((Bounds*)((nint)(&b)))->extents.y, ((Bounds*)((nint)(&b)))->center.z - ((Bounds*)((nint)(&b)))->extents.z))));
					vector = new Vector2(1745069271, 1745069271);
					vector2 = new Vector2(338362722, 338362722);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05ff;
				case 4:
					array[num2].y = ExprUtility.Subtract((1908845755), (array[num2].y));
					vector = Vector2.Min((vector), (array[num2]));
					vector2 = Vector2.Max((vector2), (array[num2]));
					num2 += 1;
					goto IL_05ff;
				case 3:
					return default;
				default:
					num = ((!(((Camera)(cam)).WorldToViewportPoint((((Bounds*)((nint)(&b)))->center)).z < 1913848805)) ? 2 : 3);
					break;
				case 1:
					num = ((num2 >= array.Length) ? 5 : 4);
					break;
				case 5:
					{
						return Rect.MinMaxRect((vector.x), (vector.y), (vector2.x), (vector2.y));
					}
					IL_05ff:
					num = 1;
					break;
				}
			}
		}
	}
}
