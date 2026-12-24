namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class LoopHorizontalScrollRect : LoopScrollRect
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
			goto IL_00a1;
			IL_0008:
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 += LayoutUtility.GetPreferredWidth((RectTransform)(item));
					goto IL_006d;
				case 0:
					num3 = num4;
					num = ((!(UnityEngine.Object)(m_GridLayout) != (UnityEngine.Object)(null)) ? 1 : 2);
					continue;
				case 2:
					num3 += ((GridLayoutGroup)(m_GridLayout)).cellSize.x;
					goto IL_006d;
				case 3:
					{
						return num3 * ((Transform)(m_Content)).localScale.x;
					}
					IL_006d:
					num = 3;
					continue;
				}
				break;
			}
			num2 = ((LoopScrollRectBase)(this)).contentSpacing;
			goto IL_00a1;
			IL_00a1:
			num4 = num2;
			num = 0;
			goto IL_0008;
		}

		protected override float GetDimension(Vector2 vector)
		{
			return 0f - vector.x;
		}

		protected override float GetAbsDimension(Vector2 vector)
		{
			return vector.x;
		}

		protected override Vector2 GetVector(float value)
		{
			return new Vector2(ExprUtility.Negate((value)), 1913848805);
		}

		protected override void Awake()
		{
			int num = 1;
			GridLayoutGroup gridLayoutGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogWarning(("[LoopScrollRect] unsupported GridLayoutGroup constraint"));
					return;
				case 2:
					gridLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
					if ((UnityEngine.Object)(gridLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((GridLayoutGroup)(gridLayoutGroup)).constraint != (GridLayoutGroup.Constraint)2)
					{
						num = 0;
						continue;
					}
					return;
				}
				direction = (LoopScrollRectDirection)(1);
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_Content))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		protected unsafe override bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			int num = 36;
			float num10 = default;
			float num2 = default;
			RectTransform rectTransform2 = default;
			Vector2 vector2 = default;
			float num7 = default;
			float x2 = default;
			RectTransform rectTransform3 = default;
			Vector2 vector3 = default;
			float num11 = default;
			float num12 = default;
			float num13 = default;
			float x = default;
			bool flag = default;
			float num8 = default;
			float num9 = default;
			float num14 = default;
			float num15 = default;
			float num5 = default;
			int num3 = default;
			float num28 = default;
			float num16 = default;
			float num4 = default;
			int num23 = default;
			RectTransform rectTransform5 = default;
			Vector2 vector5 = default;
			float num20 = default;
			int num17 = default;
			RectTransform rectTransform7 = default;
			Vector2 vector7 = default;
			float num25 = default;
			float num24 = default;
			float num18 = default;
			while (true)
			{
				RectTransform rectTransform6;
				Vector2 vector6;
				float num21;
				float num22;
				RectTransform rectTransform8;
				Vector2 vector8;
				float num26;
				float num27;
				switch (num)
				{
				case 52:
					((LoopScrollRectBase)(this)).ClearTempPool();
					break;
				case 0:
					num10 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = num10;
					goto IL_0693;
				case 37:
					rectTransform6 = rectTransform2;
					vector6 = vector2;
					num21 = num7;
					num22 = x2;
					goto IL_0d0e;
				case 13:
					((RectTransform)(rectTransform3)).anchoredPosition = ((vector3) + (new Vector2(num11 + num12, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) + (new Vector3(num13 + ExprUtility.Divide((x), (-1492999995)), 1913848805, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)(1) != 0;
					goto IL_07b2;
				case 46:
					num8 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num9 += num8;
					goto IL_0211;
				case 6:
					num14 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num15 = ExprUtility.Add((num15), (num14));
					goto IL_0903;
				case 5:
					x2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.x;
					num5 = (x2 - ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).CurrentLines - (1)))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(0))) != 0, (ExprUtility.Subtract((itemTypeEnd), (itemTypeStart))));
					itemTypeEnd = itemTypeStart;
					num3 = Mathf.FloorToInt(((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x) / (num5 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_0233;
				case 4:
					flag = (byte)(1) != 0;
					goto IL_0bfc;
				case 51:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 8;
						continue;
					}
					goto IL_07b2;
				case 42:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - threshold - m_ContentRightPadding - num28))
					{
						goto IL_066f;
					}
					num = 19;
					continue;
				case 16:
					itemTypeStart = Mathf.Max((itemTypeStart), (0));
					goto IL_0629;
				case 32:
					if (num8 > 1913848805)
					{
						num = 10;
						continue;
					}
					goto IL_08c9;
				case 29:
					if (num16 > 1913848805)
					{
						num = 42;
						continue;
					}
					goto IL_066f;
				case 26:
				{
					itemTypeEnd = itemTypeStart;
					num4 = ExprUtility.Multiply((num3), (num5 + ((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform = m_Content;
					Vector2 vector = ((RectTransform)(rectTransform)).anchoredPosition;
					float num6 = num4;
					if (!reverseDirection)
					{
						num7 = num6;
						vector2 = vector;
						rectTransform2 = rectTransform;
						num = 12;
					}
					else
					{
						num7 = num6;
						vector2 = vector;
						rectTransform2 = rectTransform;
						num = 37;
					}
					continue;
				}
				case 15:
					num3 = Mathf.FloorToInt((ExprUtility.Divide((itemTypeStart), (((LoopScrollRectBase)(this)).contentConstraintCount))));
					goto IL_0233;
				case 48:
					flag = (byte)(1) != 0;
					goto IL_081a;
				case 18:
					if (num15 > 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_0bfc;
				case 23:
					num23 = Mathf.Max((0), (totalCount - (itemTypeEnd - itemTypeStart)));
					num23 = ExprUtility.Multiply((num23 / ((LoopScrollRectBase)(this)).contentConstraintCount), (((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_01f9;
				case 19:
					num16 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num28 += num16;
					goto IL_0447;
				case 1:
					if (itemTypeStart - ExprUtility.Multiply((num3), (((LoopScrollRectBase)(this)).contentConstraintCount)) < 0)
					{
						num = 15;
						continue;
					}
					goto IL_0233;
				case 30:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x < ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x), (m_ContentLeftPadding)))
					{
						num = 0;
						continue;
					}
					goto IL_0405;
				case 49:
					if (num9 > 1913848805)
					{
						num = 47;
						continue;
					}
					goto IL_0687;
				case 34:
					rectTransform8 = rectTransform5;
					vector8 = vector5;
					num26 = num20;
					num27 = x;
					goto IL_0d46;
				case 21:
					flag = (byte)(1) != 0;
					goto IL_0405;
				case 33:
					num16 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num28 = num16;
					goto IL_0447;
				case 45:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 5;
						continue;
					}
					goto IL_0b3b;
				case 39:
					num17 = Mathf.FloorToInt(((float)(num23 - itemTypeStart) / (float)((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_08f7;
				case 11:
					if (num14 > 1913848805)
					{
						num = 17;
						continue;
					}
					goto IL_035c;
				case 47:
					flag = (byte)(1) != 0;
					goto IL_0687;
				case 17:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - m_ContentRightPadding + num15)
					{
						num = 6;
						continue;
					}
					goto IL_035c;
				case 24:
					itemTypeStart -= num3 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 25;
						continue;
					}
					goto IL_067b;
				case 9:
					itemTypeStart += num17 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= 0)
					{
						num = 16;
						continue;
					}
					goto IL_0629;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x)
					{
						num = 45;
						continue;
					}
					goto IL_0b3b;
				case 25:
					itemTypeStart = Mathf.Max((itemTypeStart), (0));
					goto IL_067b;
				case 12:
					rectTransform6 = rectTransform2;
					vector6 = vector2;
					num21 = num7;
					num22 = 1913848805;
					goto IL_0d0e;
				case 40:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + threshold + m_ContentLeftPadding)
					{
						num = 41;
						continue;
					}
					goto IL_0687;
				case 14:
					if (num28 > 1913848805)
					{
						num = 48;
						continue;
					}
					goto IL_081a;
				case 8:
					num23 = -1;
					if (totalCount >= 0)
					{
						num = 23;
						continue;
					}
					goto IL_01f9;
				case 44:
					rectTransform8 = rectTransform5;
					vector8 = vector5;
					num26 = num20;
					num27 = 1913848805;
					goto IL_0d46;
				case 35:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + m_ContentLeftPadding), (num2))))
					{
						goto IL_0571;
					}
					num = 43;
					continue;
				case 2:
					((RectTransform)(rectTransform7)).anchoredPosition = ((vector7) - (new Vector2(num25 + num24, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) - (new Vector3(num4 + x2 / -1492999995, 1913848805, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)(1) != 0;
					goto IL_0b3b;
				case 50:
					if (itemTypeStart + ExprUtility.Multiply((num17), (((LoopScrollRectBase)(this)).contentConstraintCount)) > num23)
					{
						num = 39;
						continue;
					}
					goto IL_08f7;
				case 38:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - threshold - m_ContentRightPadding)
					{
						num = 33;
						continue;
					}
					goto IL_081a;
				case 27:
					x = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.x;
					num18 = (x - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - (1))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(1))) != 0, (itemTypeEnd - itemTypeStart));
					itemTypeStart = itemTypeEnd;
					num17 = Mathf.FloorToInt((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x)) / (num18 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (num23 >= 0)
					{
						num = 50;
						continue;
					}
					goto IL_08f7;
				case 3:
				{
					itemTypeEnd = itemTypeStart;
					num13 = (float)num17 * (num18 + ((LoopScrollRectBase)(this)).contentSpacing);
					RectTransform rectTransform4 = m_Content;
					Vector2 vector4 = ((RectTransform)(rectTransform4)).anchoredPosition;
					float num19 = num13;
					if (!reverseDirection)
					{
						num20 = num19;
						vector5 = vector4;
						rectTransform5 = rectTransform4;
						num = 34;
					}
					else
					{
						num20 = num19;
						vector5 = vector4;
						rectTransform5 = rectTransform4;
						num = 44;
					}
					continue;
				}
				case 10:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + threshold + m_ContentLeftPadding + num9)
					{
						num = 46;
						continue;
					}
					goto IL_08c9;
				case 22:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - m_ContentRightPadding)
					{
						num = 20;
						continue;
					}
					goto IL_0bfc;
				case 20:
					num14 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num15 = num14;
					goto IL_0903;
				case 43:
					num10 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = ExprUtility.Add((num2), (num10));
					goto IL_0693;
				case 28:
					if (num10 > 1913848805)
					{
						num = 35;
						continue;
					}
					goto IL_0571;
				case 41:
					num8 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num9 = num8;
					goto IL_0211;
				case 7:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.x)
					{
						num = 51;
						continue;
					}
					goto IL_07b2;
				case 31:
					{
						if (num2 > 1913848805)
						{
							num = 21;
							continue;
						}
						goto IL_0405;
					}
					IL_07b2:
					num = 38;
					continue;
					IL_0d0e:
					num24 = num22;
					num25 = num21;
					vector7 = vector6;
					rectTransform7 = rectTransform6;
					num = 2;
					continue;
					IL_08c9:
					num = 49;
					continue;
					IL_0571:
					num = 31;
					continue;
					IL_0629:
					num = 3;
					continue;
					IL_066f:
					num = 14;
					continue;
					IL_0693:
					num = 28;
					continue;
					IL_067b:
					num = 26;
					continue;
					IL_0bfc:
					num = 30;
					continue;
					IL_035c:
					num = 18;
					continue;
					IL_08f7:
					num = 9;
					continue;
					IL_0b3b:
					num = 7;
					continue;
					IL_0d46:
					num12 = num27;
					num11 = num26;
					vector3 = vector8;
					rectTransform3 = rectTransform8;
					num = 13;
					continue;
					IL_0233:
					num = 24;
					continue;
					IL_0687:
					num = 22;
					continue;
					IL_0405:
					if (flag)
					{
						num = 52;
						continue;
					}
					break;
					IL_0903:
					num = 11;
					continue;
					IL_0447:
					num = 29;
					continue;
					IL_01f9:
					num = 27;
					continue;
					IL_0211:
					num = 32;
					continue;
					IL_081a:
					num = 40;
					continue;
				}
				break;
			}
			return flag;
		}
	}
}
