namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class LoopVerticalScrollRect : LoopScrollRect
	{
		protected override float GetSize(RectTransform item, bool includeSpacing)
		{
			int num;
			if (includeSpacing)
			{
				num = 3;
				goto IL_0008;
			}
			float num2 = 1913848805;
			goto IL_00a1;
			IL_0008:
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = num4;
					num = ((!(UnityEngine.Object)(m_GridLayout) != (UnityEngine.Object)(null)) ? 1 : 4);
					continue;
				case 4:
					num3 += ((GridLayoutGroup)(m_GridLayout)).cellSize.y;
					goto IL_006a;
				case 1:
					num3 += LayoutUtility.GetPreferredHeight((RectTransform)(item));
					goto IL_006a;
				case 0:
					{
						return ExprUtility.Multiply((num3), (((Transform)(m_Content)).localScale.y));
					}
					IL_006a:
					num = 0;
					continue;
				}
				break;
			}
			num2 = ((LoopScrollRectBase)(this)).contentSpacing;
			goto IL_00a1;
			IL_00a1:
			num4 = num2;
			num = 2;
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
			int num = 1;
			GridLayoutGroup gridLayoutGroup = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogWarning(("[LoopScrollRect] unsupported GridLayoutGroup constraint"));
					return;
				case 0:
					gridLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
					if ((UnityEngine.Object)(gridLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((GridLayoutGroup)(gridLayoutGroup)).constraint != (GridLayoutGroup.Constraint)(1))
					{
						num = 2;
						continue;
					}
					return;
				}
				direction = (LoopScrollRectDirection)ExprUtility.Multiply((-1691519837), (0));
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_Content))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected unsafe override bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			int num = 51;
			float num9 = default;
			float num7 = default;
			float num4 = default;
			float num5 = default;
			int num29 = default;
			float num25 = default;
			float num6 = default;
			int num8 = default;
			int num16 = default;
			bool flag = default;
			float num2 = default;
			float y2 = default;
			float num30 = default;
			RectTransform rectTransform5 = default;
			Vector2 vector5 = default;
			float num21 = default;
			float num23 = default;
			RectTransform rectTransform8 = default;
			Vector2 vector8 = default;
			float x2 = default;
			float num33 = default;
			float num34 = default;
			float num28 = default;
			RectTransform rectTransform2 = default;
			Vector2 vector2 = default;
			float num11 = default;
			float num13 = default;
			float y = default;
			float num3 = default;
			RectTransform rectTransform6 = default;
			Vector2 vector6 = default;
			float x = default;
			float num26 = default;
			float num27 = default;
			float num15 = default;
			float num17 = default;
			while (true)
			{
				RectTransform rectTransform4;
				Vector2 vector4;
				float num20;
				float num22;
				float num24;
				RectTransform rectTransform;
				Vector2 vector;
				float num10;
				float num12;
				float num14;
				switch (num)
				{
				case 10:
					num9 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num7 = ExprUtility.Add((num7), (num9));
					goto IL_0343;
				case 0:
					if (num4 > 1913848805)
					{
						num = 15;
						continue;
					}
					goto IL_051f;
				case 5:
					if (num5 > 1913848805)
					{
						num = 7;
						continue;
					}
					goto IL_07b1;
				case 46:
					itemTypeStart += num29 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= 0)
					{
						num = 11;
						continue;
					}
					goto IL_0125;
				case 12:
					num25 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num6 = num25;
					goto IL_01f3;
				case 41:
					num29 = Mathf.FloorToInt(((float)(num8 - itemTypeStart) / (float)((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_082f;
				case 30:
					if (itemTypeStart + num29 * ((LoopScrollRectBase)(this)).contentConstraintCount > num8)
					{
						num = 41;
						continue;
					}
					goto IL_082f;
				case 28:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y > ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y), (m_ContentTopPadding)))
					{
						num = 12;
						continue;
					}
					goto IL_0b09;
				case 43:
					num16 = Mathf.FloorToInt((ExprUtility.Divide((itemTypeStart), (((LoopScrollRectBase)(this)).contentConstraintCount))));
					goto IL_0337;
				case 22:
					num25 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num6 = ExprUtility.Add((num6), (num25));
					goto IL_01f3;
				case 16:
					flag = (byte)(1) != 0;
					goto IL_014b;
				case 14:
					num8 = -1;
					if (totalCount >= 0)
					{
						num = 42;
						continue;
					}
					goto IL_02ab;
				case 33:
					itemTypeStart = Mathf.Max((itemTypeStart), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0777;
				case 34:
					if (num2 > 1913848805)
					{
						num = 35;
						continue;
					}
					goto IL_076b;
				case 45:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y), (threshold)) - m_ContentTopPadding)
					{
						num = 4;
						continue;
					}
					goto IL_07b1;
				case 13:
					y2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.y;
					num30 = (y2 - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - ExprUtility.Xor((-2097817526), (-2097817525)))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(1))) != 0, (ExprUtility.Subtract((itemTypeEnd), (itemTypeStart))));
					itemTypeStart = itemTypeEnd;
					num29 = Mathf.FloorToInt((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y)) / (num30 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (num8 >= 0)
					{
						num = 30;
						continue;
					}
					goto IL_082f;
				case 6:
					if (num25 > 1913848805)
					{
						num = 23;
						continue;
					}
					goto IL_0cfb;
				case 48:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 27;
						continue;
					}
					goto IL_0c08;
				case 2:
					rectTransform4 = rectTransform5;
					vector4 = vector5;
					num20 = num21;
					num22 = num23;
					num24 = y2;
					goto IL_0d60;
				case 17:
					num9 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num7 = num9;
					goto IL_0343;
				case 20:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y - extraY < ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y), (m_ContentBottomPadding)))
					{
						num = 17;
						continue;
					}
					goto IL_03d0;
				case 25:
					((RectTransform)(rectTransform8)).anchoredPosition = ((vector8) - (new Vector2(x2, ExprUtility.Add((num33), (num34)))));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) - (new Vector3(1913848805, num28 + y2 / -1492999995, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)(1) != 0;
					goto IL_0196;
				case 31:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_03d0;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y)
					{
						num = 8;
						continue;
					}
					goto IL_0196;
				case 36:
					if (num9 > 1913848805)
					{
						num = 29;
						continue;
					}
					goto IL_0d07;
				case 26:
					itemTypeStart -= num16 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= 0)
					{
						num = 33;
						continue;
					}
					goto IL_0777;
				case 49:
					rectTransform = rectTransform2;
					vector = vector2;
					num10 = num11;
					num12 = num13;
					num14 = y;
					goto IL_0d9e;
				case 39:
				{
					itemTypeEnd = itemTypeStart;
					num28 = ExprUtility.Multiply((num29), (num30 + ((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform7 = m_Content;
					Vector2 vector7 = ((RectTransform)(rectTransform7)).anchoredPosition;
					float num31 = 1913848805;
					float num32 = num28;
					if (!reverseDirection)
					{
						num23 = num32;
						num21 = num31;
						vector5 = vector7;
						rectTransform5 = rectTransform7;
						num = 2;
					}
					else
					{
						num23 = num32;
						num21 = num31;
						vector5 = vector7;
						rectTransform5 = rectTransform7;
						num = 3;
					}
					continue;
				}
				case 24:
					((LoopScrollRectBase)(this)).ClearTempPool();
					break;
				case 38:
					num2 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num3 = num2;
					goto IL_01ff;
				case 47:
					if (num3 > 1913848805)
					{
						num = 16;
						continue;
					}
					goto IL_014b;
				case 23:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y - m_ContentTopPadding), (num6))))
					{
						goto IL_0cfb;
					}
					num = 22;
					continue;
				case 19:
					((RectTransform)(rectTransform6)).anchoredPosition = ((vector6) + (new Vector2(x, num26 + num27)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) + (new Vector3(1913848805, num15 + y / -1492999995, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0c08;
				case 37:
					if (ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y)) > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.y)
					{
						num = 48;
						continue;
					}
					goto IL_0c08;
				case 11:
					itemTypeStart = Mathf.Max((itemTypeStart), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0125;
				case 27:
					y = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.y;
					num17 = (y - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - ExprUtility.Xor((-2097817526), (-2097817525)))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(0))) != 0, (itemTypeEnd - itemTypeStart));
					itemTypeEnd = itemTypeStart;
					num16 = Mathf.FloorToInt((ExprUtility.Divide((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y), (num17 + ((LoopScrollRectBase)(this)).contentSpacing))));
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 50;
						continue;
					}
					goto IL_0337;
				case 44:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + threshold + m_ContentBottomPadding)
					{
						num = 38;
						continue;
					}
					goto IL_014b;
				case 50:
					if (itemTypeStart - num16 * ((LoopScrollRectBase)(this)).contentConstraintCount < 0)
					{
						num = 43;
						continue;
					}
					goto IL_0337;
				case 3:
					rectTransform4 = rectTransform5;
					vector4 = vector5;
					num20 = num21;
					num22 = num23;
					num24 = 1913848805;
					goto IL_0d60;
				case 32:
					flag = (byte)(1) != 0;
					goto IL_0b09;
				case 7:
					flag = (byte)(1) != 0;
					goto IL_07b1;
				case 4:
					num4 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num5 = num4;
					goto IL_04f1;
				case 21:
				{
					itemTypeEnd = itemTypeStart;
					num15 = (float)num16 * ExprUtility.Add((num17), (((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform3 = m_Content;
					Vector2 vector3 = ((RectTransform)(rectTransform3)).anchoredPosition;
					float num18 = 1913848805;
					float num19 = num15;
					if (!reverseDirection)
					{
						num13 = num19;
						num11 = num18;
						vector2 = vector3;
						rectTransform2 = rectTransform3;
						num = 52;
					}
					else
					{
						num13 = num19;
						num11 = num18;
						vector2 = vector3;
						rectTransform2 = rectTransform3;
						num = 49;
					}
					continue;
				}
				case 52:
					rectTransform = rectTransform2;
					vector = vector2;
					num10 = num11;
					num12 = num13;
					num14 = 1913848805;
					goto IL_0d9e;
				case 42:
					num8 = Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((totalCount), (itemTypeEnd - itemTypeStart))));
					goto IL_02ab;
				case 35:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y), (threshold)) + m_ContentBottomPadding + num3)
					{
						num = 9;
						continue;
					}
					goto IL_076b;
				case 29:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.y + m_ContentBottomPadding - num7)
					{
						num = 10;
						continue;
					}
					goto IL_0d07;
				case 8:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 14;
						continue;
					}
					goto IL_0196;
				case 1:
					if (num7 > 1913848805)
					{
						num = 31;
						continue;
					}
					goto IL_03d0;
				case 40:
					if (num6 > 1913848805)
					{
						num = 32;
						continue;
					}
					goto IL_0b09;
				case 15:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y < ExprUtility.Subtract((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.y), (threshold))), (m_ContentTopPadding)) - num5)
					{
						num = 18;
						continue;
					}
					goto IL_051f;
				case 18:
					num4 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num5 += num4;
					goto IL_04f1;
				case 9:
					{
						num2 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
						num3 += num2;
						goto IL_01ff;
					}
					IL_076b:
					num = 47;
					continue;
					IL_0777:
					num = 21;
					continue;
					IL_02ab:
					num = 13;
					continue;
					IL_014b:
					num = 45;
					continue;
					IL_04f1:
					num = 0;
					continue;
					IL_0337:
					num = 26;
					continue;
					IL_07b1:
					num = 20;
					continue;
					IL_0b09:
					if (flag)
					{
						num = 24;
						continue;
					}
					break;
					IL_01ff:
					num = 34;
					continue;
					IL_0d9e:
					num27 = num14;
					num26 = num12;
					x = num10;
					vector6 = vector;
					rectTransform6 = rectTransform;
					num = 19;
					continue;
					IL_0343:
					num = 36;
					continue;
					IL_0d07:
					num = 1;
					continue;
					IL_082f:
					num = 46;
					continue;
					IL_0196:
					num = 37;
					continue;
					IL_03d0:
					num = 28;
					continue;
					IL_0d60:
					num34 = num24;
					num33 = num22;
					x2 = num20;
					vector8 = vector4;
					rectTransform8 = rectTransform4;
					num = 25;
					continue;
					IL_01f3:
					num = 6;
					continue;
					IL_0c08:
					num = 44;
					continue;
					IL_0cfb:
					num = 40;
					continue;
					IL_051f:
					num = 5;
					continue;
					IL_0125:
					num = 39;
					continue;
				}
				break;
			}
			return flag;
		}
	}
}
