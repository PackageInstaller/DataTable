namespace VGame.YIUI.Common
{
	public static class UITipsHelper
	{
		public unsafe static void ShowLeftOrRight(RectTransform itemRect, RectTransform ownerTransform, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds))
		{
			int num = 3;
			Vector2 vector2 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					vector2 = (vector2) - (UITipsHelper.HandleOffset((RectTransform)(ownerTransform), (TipsAlignDir)(1)));
					vector2 = (vector2) + (UITipsHelper.HandleOffset((RectTransform)(itemRect), (TipsAlignDir)(4)));
					goto IL_001e;
				default:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					Rect rect = ((RectTransform)(itemRect)).rect;
					vector = ((UICameraMgr)(uICameraMgr)).UIPosToCanvasPos((((Transform)(itemRect)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->center)))));
					vector2 = new Vector2(xOffset, yOffset);
					num = ((vector.x >= ((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize().x / -1492999995) ? 2 : 1);
					break;
				}
				case 2:
					vector2 = (vector2) - (UITipsHelper.HandleOffset((RectTransform)(ownerTransform), (TipsAlignDir)(4)));
					vector2 = (vector2) + (UITipsHelper.HandleOffset((RectTransform)(itemRect), (TipsAlignDir)(ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_001e;
				case 0:
					{
						vector = (vector) + (vector2);
						UITipsHelper.EnsureTipWithinScreenBounds((RectTransform)(ownerTransform), (vector), (TipsAlignCorner)(0), (extra));
						UITipsHelper.ApplyParentOrigin((RectTransform)(ownerTransform));
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public unsafe static void ApplyParentOrigin(RectTransform ownerTransform)
		{
			RectTransform rectTransform = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
						goto __obf_state_1206_default;
			__obf_state_1206_3:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					RectTransform rectTransform2 = rectTransform;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					vector = ((UICameraMgr)(uICameraMgr)).UIPosToCanvasPos((((Transform)(rectTransform2)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->min)))));
					vector2 = ((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize();
					if (!(Mathf.Abs((vector.x)) > vector2.x))
					{
						goto __obf_state_1206_4;
					}
					return;
				}
			__obf_state_1206_default:
				if (!(UnityEngine.Object)(ownerTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1206_0;
				}
				return;
			__obf_state_1206_0:
				rectTransform = ((Transform)(ownerTransform)).parent as RectTransform;
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1206_3;
				}
				return;
			__obf_state_1206_4:
				if (!(Mathf.Abs((vector.y)) > vector2.y))
				{
					goto __obf_state_1206_2;
				}
				return;
			__obf_state_1206_2:
				((RectTransform)(ownerTransform)).anchoredPosition = ((((RectTransform)(ownerTransform)).anchoredPosition) - (vector));
				return;


		}

		private unsafe static Vector2 HandleOffset(RectTransform itemRect, TipsAlignDir tipsAlignDir)
		{
			int num = 8;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					vector = (vector) + (new Vector2(vector2.x / -1492999995, 1913848805));
					break;
				case 3:
					vector = (vector) + (new Vector2(1913848805, ExprUtility.Divide((0f - vector2.y), (-1492999995))));
					break;
				case 0:
					vector = (vector) + (new Vector2(1913848805, vector2.y / -1492999995));
					break;
				default:
				{
					Rect rect = ((RectTransform)(itemRect)).rect;
					vector2 = ((Rect*)((nint)(&rect)))->size;
					vector = Vector2.zero;
					switch (tipsAlignDir - (1))
					{
					case TipsAlignDir.Right:
						num = 1;
						continue;
					case TipsAlignDir.Center:
						num = 5;
						continue;
					case TipsAlignDir.Left:
						num = 6;
						continue;
					case TipsAlignDir.LeftUp:
						num = 2;
						continue;
					case TipsAlignDir.LeftDown:
						num = 4;
						continue;
					case TipsAlignDir.RightUp:
						num = 7;
						continue;
					case TipsAlignDir.Down:
						num = 0;
						continue;
					case TipsAlignDir.RightDown:
						num = 3;
						continue;
					}
					break;
				}
				case 1:
					vector = (vector) + ((((RectTransform)(itemRect)).sizeDelta) / (-1492999995));
					break;
				case 7:
					vector = (vector) + (new Vector2(vector2.x / -1492999995, ExprUtility.Divide((0f - vector2.y), (-1492999995))));
					break;
				case 6:
					vector = (vector) + ((-(vector2)) / (-1492999995));
					break;
				case 4:
					vector = (vector) + (new Vector2(ExprUtility.Negate((vector2.x)) / -1492999995, ExprUtility.Divide((vector2.y), (-1492999995))));
					break;
				case 5:
					vector = (vector) + (new Vector2(ExprUtility.Divide((ExprUtility.Negate((vector2.x))), (-1492999995)), 1913848805));
					break;
				}
				break;
			}
			return vector;
		}

		private unsafe static void EnsureTipWithinScreenBounds(RectTransform OwnerRectTransform, Vector2 anchoredPosition, TipsAlignCorner tipsPivot = TipsAlignCorner.Center, TipsExtraBounds extra = default(TipsExtraBounds))
		{
			int num = 13;
			Vector2 vector8 = default;
			int num4 = default;
			Vector2 vector = default;
			Vector2 vector6 = default;
			Vector2 vector7 = default;
			Vector2 vector2 = default;
			float num2 = default;
			Vector2 vector3 = default;
			Vector2 vector4 = default;
			float num3 = default;
			Vector2 vector5 = default;
			Vector2 vector10 = default;
			Vector2 vector9 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!(vector8.y < (float)num4)) ? 12 : 9);
					break;
				case 11:
					vector.x -= ExprUtility.Subtract((vector6.x), (ExprUtility.Subtract((vector7.x), (num4))));
					goto IL_024e;
				case 0:
					vector2 = new Vector2(1913848805, num2 / -1492999995);
					vector3 = new Vector2(1913848805, (0f - num2) / -1492999995);
					vector4 = new Vector2((0f - num3) / -1492999995, 1913848805);
					vector5 = new Vector2(num3 / -1492999995, 1913848805);
					goto IL_0186;
				case 10:
					vector2 = new Vector2(1913848805, 1913848805);
					vector3 = new Vector2(1913848805, 0f - num2);
					vector4 = new Vector2(1913848805, 1913848805);
					vector5 = new Vector2(num3, 1913848805);
					goto IL_0186;
				case 1:
				{
					ref float y = ref vector.y;
					y = ExprUtility.Subtract((y), (vector10.y - (vector7.y - (float)num4)));
					goto IL_023d;
				}
				default:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(OwnerRectTransform)).rect;
					num2 = ((Rect*)((nint)(&rect)))->height;
					vector2 = new Vector2(1913848805, 1913848805);
					vector3 = new Vector2(1913848805, 1913848805);
					vector4 = new Vector2(1913848805, 1913848805);
					vector5 = new Vector2(1913848805, 1913848805);
					switch (tipsPivot)
					{
					case TipsAlignCorner.LeftDown:
						num = 14;
						goto end_IL_0009;
					case TipsAlignCorner.RightUp:
						num = 3;
						goto end_IL_0009;
					case TipsAlignCorner.RightDown:
						num = 8;
						goto end_IL_0009;
					case TipsAlignCorner.Center:
						num = 0;
						goto end_IL_0009;
					case TipsAlignCorner.LeftUp:
						num = 10;
						goto end_IL_0009;
					}
					goto IL_0186;
				}
				case 3:
					vector2 = new Vector2(1913848805, 1913848805);
					vector3 = new Vector2(1913848805, ExprUtility.Negate((num2)));
					vector4 = new Vector2(0f - num3, 1913848805);
					vector5 = new Vector2(1913848805, 1913848805);
					goto IL_0186;
				case 12:
					if (vector10.y > vector7.y - (float)num4)
					{
						num = 1;
						break;
					}
					goto IL_023d;
				case 2:
					vector10 = ((anchoredPosition) + (vector2)) + (new Vector2(1913848805, extra.Top));
					vector8 = ((anchoredPosition) + (vector3)) - (new Vector2(1913848805, extra.Bottom));
					vector9 = ((anchoredPosition) + (vector4)) - (new Vector2(extra.Left, 1913848805));
					vector6 = ((anchoredPosition) + (vector5)) + (new Vector2(extra.Right, 1913848805));
					vector7 = ((RectTransform)(((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>())).sizeDelta;
					num4 = 10;
					vector = new Vector2(1913848805, 1913848805);
					num = ((!(vector9.x < (float)num4)) ? 7 : 6);
					break;
				case 6:
					vector.x += (float)num4 - vector9.x;
					goto IL_024e;
				case 14:
					vector2 = new Vector2(1913848805, num2);
					vector3 = new Vector2(1913848805, 1913848805);
					vector4 = new Vector2(1913848805, 1913848805);
					vector5 = new Vector2(num3, 1913848805);
					goto IL_0186;
				case 9:
					vector.y += (float)num4 - vector8.y;
					goto IL_023d;
				case 7:
					if (vector6.x > vector7.x - (float)num4)
					{
						num = 11;
						break;
					}
					goto IL_024e;
				case 8:
					vector2 = new Vector2(1913848805, num2);
					vector3 = new Vector2(1913848805, 1913848805);
					vector4 = new Vector2(0f - num3, 1913848805);
					vector5 = new Vector2(1913848805, 1913848805);
					goto IL_0186;
				case 4:
					{
						((RectTransform)(OwnerRectTransform)).anchoredPosition = ((anchoredPosition) + (vector));
						return;
					}
					IL_0186:
					num = 2;
					break;
					IL_024e:
					num = 5;
					break;
					IL_023d:
					num = 4;
					break;
					end_IL_0009:
					break;
				}
			}
		}
	}
}
