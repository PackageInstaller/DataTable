namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class LoopVerticalScrollRectMulti : LoopScrollRectMulti
	{
		protected override float GetSize(RectTransform item, bool includeSpacing)
		{
			int num;
			if (includeSpacing)
			{
				num = 4;
				goto IL_0008;
			}
			float num2 = 1913848805;
			goto IL_009e;
			IL_0008:
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 += ((GridLayoutGroup)(m_GridLayout)).cellSize.y;
					goto IL_007f;
				case 1:
					num3 += LayoutUtility.GetPreferredHeight((RectTransform)(item));
					goto IL_007f;
				case 3:
					num3 = num4;
					num = ((!(UnityEngine.Object)(m_GridLayout) != (UnityEngine.Object)(null)) ? 1 : 0);
					continue;
				case 2:
					{
						return num3 * ((Transform)(m_Content)).localScale.y;
					}
					IL_007f:
					num = 2;
					continue;
				}
				break;
			}
			num2 = ((LoopScrollRectBase)(this)).contentSpacing;
			goto IL_009e;
			IL_009e:
			num4 = num2;
			num = 3;
			goto IL_0008;
		}

		protected override float GetDimension(Vector2 vector)
		{
			return vector.y;
		}

		protected override float GetAbsDimension(Vector2 vector)
		{
			return vector.y;
		}

		protected override Vector2 GetVector(float value)
		{
			return new Vector2(1913848805, value);
		}

		protected override void Awake()
		{
			int num = 0;
			GridLayoutGroup gridLayoutGroup = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					gridLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
					if ((UnityEngine.Object)(gridLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					UnityEngine.Debug.LogWarning(("[LoopScrollRect] unsupported GridLayoutGroup constraint"));
					return;
				case 2:
					if (((GridLayoutGroup)(gridLayoutGroup)).constraint != (GridLayoutGroup.Constraint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					return;
				}
				direction = (LoopScrollRectDirection)(0);
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_Content))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		protected unsafe override bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			int num = 22;
			float num16 = default;
			RectTransform rectTransform6 = default;
			Vector2 vector6 = default;
			float x = default;
			float num27 = default;
			float num28 = default;
			float num29 = default;
			float y2 = default;
			bool flag = default;
			float num3 = default;
			float y = default;
			float num24 = default;
			int num23 = default;
			int num4 = default;
			RectTransform rectTransform4 = default;
			Vector2 vector4 = default;
			float num18 = default;
			float num20 = default;
			float num2 = default;
			float num6 = default;
			int num9 = default;
			RectTransform rectTransform8 = default;
			Vector2 vector8 = default;
			float x2 = default;
			float num34 = default;
			float num33 = default;
			float num22 = default;
			float num30 = default;
			float num7 = default;
			float num15 = default;
			float num8 = default;
			float num13 = default;
			float num11 = default;
			Vector2 vector2 = default;
			RectTransform rectTransform2 = default;
			float num5 = default;
			while (true)
			{
				RectTransform rectTransform3;
				Vector2 vector3;
				float num17;
				float num19;
				float num21;
				RectTransform rectTransform;
				Vector2 vector;
				float num10;
				float num12;
				float num14;
				switch (num)
				{
				case 14:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + m_ContentBottomPadding)
					{
						num = 41;
						continue;
					}
					goto IL_0c61;
				case 6:
					if (num16 > 1913848805)
					{
						num = 21;
						continue;
					}
					goto IL_0547;
				case 20:
					((RectTransform)(rectTransform6)).anchoredPosition = ((vector6) + (new Vector2(x, num27 + num28)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) + (new Vector3(1913848805, ExprUtility.Add((num29), (ExprUtility.Divide((y2), (-1492999995)))), 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0a25;
				case 17:
					if (num3 > 1913848805)
					{
						num = 28;
						continue;
					}
					goto IL_0c61;
				case 21:
					flag = (byte)(1) != 0;
					goto IL_0547;
				case 37:
					y = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.y;
					num24 = ExprUtility.Subtract((y), (((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - (1)))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(1))) != 0, (itemTypeEnd - itemTypeStart));
					itemTypeStart = itemTypeEnd;
					num23 = Mathf.FloorToInt(((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y) / ExprUtility.Add((num24), (((LoopScrollRectBase)(this)).contentSpacing))));
					if (num4 >= 0)
					{
						num = 25;
						continue;
					}
					goto IL_03d6;
				case 15:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 50;
						continue;
					}
					goto IL_0a31;
				case 4:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.y)
					{
						num = 32;
						continue;
					}
					goto IL_0a25;
				case 33:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + threshold), (m_ContentBottomPadding)))
					{
						num = 11;
						continue;
					}
					goto IL_0a3d;
				case 1:
					rectTransform3 = rectTransform4;
					vector3 = vector4;
					num17 = num18;
					num19 = num20;
					num21 = 1913848805;
					goto IL_0d35;
				case 25:
					if (itemTypeStart + num23 * ((LoopScrollRectBase)(this)).contentConstraintCount > num4)
					{
						num = 8;
						continue;
					}
					goto IL_03d6;
				case 8:
					num23 = Mathf.FloorToInt(((float)(num4 - itemTypeStart) / (float)((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_03d6;
				case 50:
					num4 = -1;
					if (totalCount >= 0)
					{
						num = 42;
						continue;
					}
					goto IL_0c33;
				case 0:
					itemTypeStart = Mathf.Max((itemTypeStart), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0b40;
				default:
					flag = (byte)(0) != 0;
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.y < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y)))
					{
						num = 15;
						continue;
					}
					goto IL_0a31;
				case 23:
					num2 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num3 = ExprUtility.Add((num3), (num2));
					goto IL_05e1;
				case 34:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y), (threshold)) - m_ContentTopPadding - num6))
					{
						goto IL_03e2;
					}
					num = 35;
					continue;
				case 49:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y - threshold), (m_ContentTopPadding)))
					{
						num = 26;
						continue;
					}
					goto IL_095d;
				case 51:
					num9 = Mathf.FloorToInt(((float)itemTypeStart / (float)((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_090d;
				case 52:
					if (num6 > 1913848805)
					{
						num = 48;
						continue;
					}
					goto IL_095d;
				case 16:
					itemTypeStart = Mathf.Max((itemTypeStart), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_04f7;
				case 43:
					((RectTransform)(rectTransform8)).anchoredPosition = ((vector8) - (new Vector2(x2, num34 + num33)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) - (new Vector3(1913848805, num22 + y / -1492999995, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0a31;
				case 5:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y - m_ContentTopPadding), (num16))))
					{
						goto IL_07d1;
					}
					num = 9;
					continue;
				case 24:
					y2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.y;
					num30 = (y2 - ((LoopScrollRectBase)(this)).contentSpacing * (float)ExprUtility.Subtract((((LoopScrollRectBase)(this)).CurrentLines), (ExprUtility.Xor((-2097817526), (-2097817525))))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(0))) != 0, (itemTypeEnd - itemTypeStart));
					itemTypeEnd = itemTypeStart;
					num9 = Mathf.FloorToInt(((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y) / (num30 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (totalCount >= 0)
					{
						num = 47;
						continue;
					}
					goto IL_090d;
				case 7:
					itemTypeStart -= num9 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= 0)
					{
						num = 16;
						continue;
					}
					goto IL_04f7;
				case 19:
					if (num7 > 1913848805)
					{
						num = 39;
						continue;
					}
					goto IL_0b8d;
				case 38:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y - m_ContentTopPadding)
					{
						num = 3;
						continue;
					}
					goto IL_0547;
				case 48:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_095d;
				case 10:
					if (num15 > 1913848805)
					{
						num = 5;
						continue;
					}
					goto IL_07d1;
				case 2:
					itemTypeStart += ExprUtility.Multiply((num23), (((LoopScrollRectBase)(this)).contentConstraintCount));
					if (totalCount >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0b40;
				case 39:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + threshold + m_ContentBottomPadding), (num8))))
					{
						goto IL_0b8d;
					}
					num = 27;
					continue;
				case 31:
					((LoopScrollRectBase)(this)).ClearTempPool();
					break;
				case 9:
					num15 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num16 += num15;
					goto IL_06a8;
				case 12:
				{
					itemTypeEnd = itemTypeStart;
					num29 = (float)num9 * ExprUtility.Add((num30), (((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform7 = m_Content;
					Vector2 vector7 = ((RectTransform)(rectTransform7)).anchoredPosition;
					float num31 = 1913848805;
					float num32 = num29;
					if (!reverseDirection)
					{
						num13 = num32;
						num11 = num31;
						vector2 = vector7;
						rectTransform2 = rectTransform7;
						num = 36;
					}
					else
					{
						num13 = num32;
						num11 = num31;
						vector2 = vector7;
						rectTransform2 = rectTransform7;
						num = 45;
					}
					continue;
				}
				case 32:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 24;
						continue;
					}
					goto IL_0a25;
				case 45:
					rectTransform = rectTransform2;
					vector = vector2;
					num10 = num11;
					num12 = num13;
					num14 = y2;
					goto IL_0d73;
				case 18:
					if (num5 > 1913848805)
					{
						num = 34;
						continue;
					}
					goto IL_03e2;
				case 11:
					num7 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num8 = num7;
					goto IL_0979;
				case 41:
					num2 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num3 = num2;
					goto IL_05e1;
				case 46:
					flag = (byte)(1) != 0;
					goto IL_0a3d;
				case 13:
				{
					itemTypeEnd = itemTypeStart;
					num22 = (float)num23 * (num24 + ((LoopScrollRectBase)(this)).contentSpacing);
					RectTransform rectTransform5 = m_Content;
					Vector2 vector5 = ((RectTransform)(rectTransform5)).anchoredPosition;
					float num25 = 1913848805;
					float num26 = num22;
					if (!reverseDirection)
					{
						num20 = num26;
						num18 = num25;
						vector4 = vector5;
						rectTransform4 = rectTransform5;
						num = 29;
					}
					else
					{
						num20 = num26;
						num18 = num25;
						vector4 = vector5;
						rectTransform4 = rectTransform5;
						num = 1;
					}
					continue;
				}
				case 29:
					rectTransform3 = rectTransform4;
					vector3 = vector4;
					num17 = num18;
					num19 = num20;
					num21 = y;
					goto IL_0d35;
				case 3:
					num15 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num16 = num15;
					goto IL_06a8;
				case 36:
					rectTransform = rectTransform2;
					vector = vector2;
					num10 = num11;
					num12 = num13;
					num14 = 1913848805;
					goto IL_0d73;
				case 30:
					if (num8 > 1913848805)
					{
						num = 46;
						continue;
					}
					goto IL_0a3d;
				case 47:
					if (itemTypeStart - num9 * ((LoopScrollRectBase)(this)).contentConstraintCount < 0)
					{
						num = 51;
						continue;
					}
					goto IL_090d;
				case 27:
					num7 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num8 = ExprUtility.Add((num8), (num7));
					goto IL_0979;
				case 35:
					num5 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num6 += num5;
					goto IL_0a8d;
				case 26:
					num5 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num6 = num5;
					goto IL_0a8d;
				case 28:
					flag = (byte)(1) != 0;
					goto IL_0c61;
				case 42:
					num4 = Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((totalCount), (itemTypeEnd - itemTypeStart))));
					goto IL_0c33;
				case 40:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + m_ContentBottomPadding - num3)
					{
						num = 23;
						continue;
					}
					goto IL_0a81;
				case 44:
					{
						if (num2 > 1913848805)
						{
							num = 40;
							continue;
						}
						goto IL_0a81;
					}
					IL_0b40:
					num = 13;
					continue;
					IL_0a81:
					num = 17;
					continue;
					IL_0a8d:
					num = 18;
					continue;
					IL_0c61:
					num = 38;
					continue;
					IL_0c33:
					num = 37;
					continue;
					IL_0979:
					num = 19;
					continue;
					IL_0d73:
					num28 = num14;
					num27 = num12;
					x = num10;
					vector6 = vector;
					rectTransform6 = rectTransform;
					num = 20;
					continue;
					IL_0d35:
					num33 = num21;
					num34 = num19;
					x2 = num17;
					vector8 = vector3;
					rectTransform8 = rectTransform3;
					num = 43;
					continue;
					IL_06a8:
					num = 10;
					continue;
					IL_0a25:
					num = 33;
					continue;
					IL_0a3d:
					num = 49;
					continue;
					IL_0b8d:
					num = 30;
					continue;
					IL_0a31:
					num = 4;
					continue;
					IL_07d1:
					num = 6;
					continue;
					IL_04f7:
					num = 12;
					continue;
					IL_0547:
					if (flag)
					{
						num = 31;
						continue;
					}
					break;
					IL_090d:
					num = 7;
					continue;
					IL_03d6:
					num = 2;
					continue;
					IL_095d:
					num = 14;
					continue;
					IL_03e2:
					num = 52;
					continue;
					IL_05e1:
					num = 44;
					continue;
				}
				break;
			}
			return flag;
		}
	}
}
