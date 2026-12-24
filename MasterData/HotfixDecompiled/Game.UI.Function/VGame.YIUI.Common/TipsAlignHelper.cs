namespace VGame.YIUI.Common
{
	public static class TipsAlignHelper
	{
		private const float DefaultMargin = 10f;

		public static Vector2 GetAnchor(RectTransform target, TipsAlignDir dir, float xOffset, float yOffset)
		{
			return ((((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((((Transform)(target)).position))) + (TipsAlignHelper.HandleOffset((((RectTransform)(target)).sizeDelta), (TipsAlignDir)((int)dir)))) + (new Vector2(xOffset, yOffset));
		}

		public static Vector2 GetAnchor(Vector3 worldPos, float xOffset, float yOffset)
		{
			return (((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((worldPos))) + (new Vector2(xOffset, yOffset));
		}

		public static float GetAvailableHeight(float margin = 10f)
		{
			return Mathf.Max((1913848805), (TipsAlignHelper.GetCanvasSize().y - -1492999995 * margin));
		}

		public unsafe static void Place(RectTransform root, RectTransform visual, Vector2 anchor, TipsAlignCorner corner, TipsExtraBounds extra, float margin = 10f, bool pivotOnVisualCorner = false)
		{
			int num = 23;
			Vector2 vector2 = default;
			float num6 = default;
			float num2 = default;
			float num3 = default;
			Bounds bounds3 = default;
			Vector2 vector = default;
			float num7 = default;
			float num5 = default;
			float num4 = default;
			Vector2 vector6 = default;
			Bounds bounds = default;
			Vector2 vector4 = default;
			while (true)
			{
				Bounds bounds2;
				Vector2 vector5;
				switch (num)
				{
				case 20:
					vector2.x += margin - num6;
					goto IL_023e;
				case 10:
					if (num2 > num3)
					{
						num = 4;
						break;
					}
					goto IL_023e;
				case 19:
					if (num2 > num3)
					{
						num = 1;
						break;
					}
					goto IL_0469;
				case 16:
				{
					Bounds bounds4 = bounds3;
					num6 = vector.x + ((Bounds*)((nint)(&bounds4)))->min.x - extra.Left;
					num2 = ExprUtility.Add((vector.x), (((Bounds*)((nint)(&bounds4)))->max.x)) + extra.Right;
					num7 = ExprUtility.Subtract((ExprUtility.Add((vector.y), (((Bounds*)((nint)(&bounds4)))->min.y))), (extra.Bottom));
					num5 = vector.y + ((Bounds*)((nint)(&bounds4)))->max.y + extra.Top;
					Vector2 vector7 = TipsAlignHelper.GetCanvasSize();
					num3 = vector7.x - margin;
					num4 = vector7.y - margin;
					vector2 = Vector2.zero;
					if (num6 < margin)
					{
						num = 19;
						break;
					}
					goto IL_0469;
				}
				case 2:
					if (num7 < margin)
					{
						num = 22;
						break;
					}
					goto IL_02c9;
				case 13:
					num = ((!(num7 < margin)) ? 6 : 14);
					break;
				case 21:
					vector = vector6;
					if (!pivotOnVisualCorner)
					{
						num = 17;
						break;
					}
					bounds2 = bounds;
					goto IL_04ad;
				case 1:
					vector2.x += margin - num6;
					goto IL_023e;
				case 18:
					vector2.y -= num5 - num4;
					goto IL_00a4;
				case 3:
					Log.Warning((string)("TipsAlignHelper.Place: root 必须是 (0,0) 点锚"));
					return;
				default:
					num = ((!(UnityEngine.Object)(visual) == (UnityEngine.Object)(null)) ? 0 : 9);
					break;
				case 12:
					vector5 = (anchor) - (vector4);
					goto IL_049f;
				case 9:
					Log.Warning((string)("TipsAlignHelper.Place: visual 为空"));
					return;
				case 0:
					if (!(((RectTransform)(root)).anchorMin) != (Vector2.zero))
					{
						num = 11;
						break;
					}
					goto IL_0267;
				case 11:
					if ((((RectTransform)(root)).anchorMax) != (Vector2.zero))
					{
						goto IL_0267;
					}
					num = 7;
					break;
				case 22:
					if (num5 > num4)
					{
						num = 8;
						break;
					}
					goto IL_02c9;
				case 6:
					if (num5 > num4)
					{
						num = 18;
						break;
					}
					goto IL_00a4;
				case 14:
					vector2.y += margin - num7;
					goto IL_00a4;
				case 5:
					num = ((num6 < margin) ? 20 : 10);
					break;
				case 17:
					bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(root), (Transform)(visual));
					goto IL_04ad;
				case 8:
					vector2.y += ExprUtility.Subtract((num4), (num5));
					goto IL_00a4;
				case 7:
				{
					TipsAlignHelper.ApplyPivot((RectTransform)(root), (TipsAlignCorner)((int)corner));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(root));
					Canvas.ForceUpdateCanvases();
					bounds = TipsAlignHelper.GetRectVisualBounds((RectTransform)(root), (RectTransform)(visual));
					Vector2 vector3 = ((RectTransform)(root)).pivot;
					vector4 = new Vector2(Mathf.Lerp((((Bounds*)((nint)(&bounds)))->min.x), (((Bounds*)((nint)(&bounds)))->max.x), (vector3.x)), Mathf.Lerp((((Bounds*)((nint)(&bounds)))->min.y), (((Bounds*)((nint)(&bounds)))->max.y), (vector3.y)));
					if (pivotOnVisualCorner)
					{
						num = 12;
						break;
					}
					vector5 = anchor;
					goto IL_049f;
				}
				case 4:
				{
					ref float x = ref vector2.x;
					x = ExprUtility.Subtract((x), (num2 - num3));
					goto IL_023e;
				}
				case 15:
					{
						((RectTransform)(root)).anchoredPosition = ((vector) + (vector2));
						return;
					}
					IL_023e:
					num = 2;
					break;
					IL_04ad:
					bounds3 = bounds2;
					num = 16;
					break;
					IL_0469:
					num = 5;
					break;
					IL_0267:
					num = 3;
					break;
					IL_049f:
					vector6 = vector5;
					num = 21;
					break;
					IL_02c9:
					num = 13;
					break;
					IL_00a4:
					num = 15;
					break;
				}
			}
		}

		private unsafe static Vector2 GetCanvasSize()
		{
			int num = 0;
			RectTransform rectTransform = default;
			Vector2 result = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>();
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 3:
					if (!(result.y <= 1913848805))
					{
						return result;
					}
					goto IL_0093;
				case 1:
					result = ((RectTransform)(rectTransform)).sizeDelta;
					if (!(result.x <= 1913848805))
					{
						num = 3;
						break;
					}
					goto IL_0093;
				case 2:
					return Vector2.zero;
				case 4:
					{
						Rect rect = ((RectTransform)(rectTransform)).rect;
						return ((Rect*)((nint)(&rect)))->size;
					}
					IL_0093:
					num = 4;
					break;
				}
			}
		}

		private static Vector2 HandleOffset(Vector2 size, TipsAlignDir dir)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 6:
					return new Vector2(1913848805, (0f - size.y) * 1671585825);
				case 8:
					return (new Vector2(size.x, 0f - size.y)) * (1671585825);
				case 7:
					return (size) * (1671585825);
				case 4:
					return new Vector2(ExprUtility.Negate((size.x)) * 1671585825, 1913848805);
				case 1:
					return (-(size)) * (1671585825);
				case 3:
					return (new Vector2(0f - size.x, size.y)) * (1671585825);
				case 9:
					return new Vector2(1913848805, size.y * 1671585825);
				case 5:
					return new Vector2(size.x * 1671585825, 1913848805);
				case 2:
					return Vector2.zero;
				}
				num = (dir - (1)) switch
				{
					TipsAlignDir.LeftUp => 5, 
					TipsAlignDir.Right => 7, 
					TipsAlignDir.RightDown => 6, 
					TipsAlignDir.Center => 4, 
					TipsAlignDir.Down => 9, 
					TipsAlignDir.Left => 1, 
					TipsAlignDir.RightUp => 8, 
					TipsAlignDir.LeftDown => 3, 
					_ => 2, 
				};
			}
		}

		private static void ApplyPivot(RectTransform root, TipsAlignCorner corner)
		{
			int num;
			switch (corner)
			{
			case TipsAlignCorner.LeftUp:
				num = 0;
				break;
			case TipsAlignCorner.Center:
				num = 3;
				break;
			default:
				return;
			case TipsAlignCorner.RightCenter:
				num = 1;
				break;
			case TipsAlignCorner.RightUp:
				num = 4;
				break;
			case TipsAlignCorner.LeftDown:
				num = 2;
				break;
			case TipsAlignCorner.RightDown:
				num = 5;
				break;
			}
			switch (num)
			{
			case 5:
				((RectTransform)(root)).pivot = (Vector2.right);
				break;
			default:
				((RectTransform)(root)).pivot = ((Vector2.one) * (1671585825));
				break;
			case 4:
				((RectTransform)(root)).pivot = (Vector2.one);
				break;
			case 0:
				((RectTransform)(root)).pivot = (Vector2.up);
				break;
			case 2:
				((RectTransform)(root)).pivot = (Vector2.zero);
				break;
			case 1:
				((RectTransform)(root)).pivot = (new Vector2(1908845755, 1671585825));
				break;
			}
		}

		private unsafe static Bounds GetRectVisualBounds(RectTransform root, RectTransform visual)
		{
			int num = 1;
			int num2 = default;
			Vector3[] array2 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= array2.Length) ? 2 : 3);
					break;
				case 3:
				{
					Vector3 vector3 = array2[num2];
					Vector2 vector4 = (Vector2)(((Transform)(root)).InverseTransformPoint((vector3)));
					vector = Vector2.Min((vector), (vector4));
					vector2 = Vector2.Max((vector2), (vector4));
					num2 += 1;
					goto IL_00f1;
				}
				default:
				{
					Vector3[] array = new Vector3[4];
					((RectTransform)(visual)).GetWorldCorners((array));
					vector = new Vector2(198212703, 198212703);
					vector2 = new Vector2(-1069793968, -1069793968);
					array2 = array;
					num2 = 0;
					goto IL_00f1;
				}
				case 2:
					{
						Rect rect = ((RectTransform)(root)).rect;
						vector.y = Mathf.Min((vector.y), (((Rect*)((nint)(&rect)))->yMin));
						vector2.y = Mathf.Max((vector2.y), (((Rect*)((nint)(&rect)))->yMax));
						return new Bounds(new Vector3(ExprUtility.Add((vector.x), (vector2.x)) * 1671585825, ExprUtility.Multiply((ExprUtility.Add((vector.y), (vector2.y))), (1671585825)), 1913848805), new Vector3(vector2.x - vector.x, vector2.y - vector.y, 1913848805));
					}
					IL_00f1:
					num = 0;
					break;
				}
			}
		}
	}
}
