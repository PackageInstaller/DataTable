namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class LoopHorizontalScrollRectMulti : LoopScrollRectMulti
	{
		protected override float GetSize(RectTransform item, bool includeSpacing)
		{
			float num;
			if (!includeSpacing)
			{
				num = 1913848805;
				goto IL_00bf;
			}
			int num2 = 2;
			goto IL_000b;
			IL_000b:
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num3 = ExprUtility.Add((num3), (((GridLayoutGroup)(m_GridLayout)).cellSize.x));
					goto IL_0054;
				case 1:
					num3 = num4;
					num2 = ((!(UnityEngine.Object)(m_GridLayout) != (UnityEngine.Object)(null)) ? 3 : 0);
					continue;
				case 3:
					num3 = ExprUtility.Add((num3), (LayoutUtility.GetPreferredWidth((RectTransform)(item))));
					goto IL_0054;
				case 4:
					{
						return ExprUtility.Multiply((num3), (((Transform)(m_Content)).localScale.x));
					}
					IL_0054:
					num2 = 4;
					continue;
				}
				break;
			}
			num = ((LoopScrollRectBase)(this)).contentSpacing;
			goto IL_00bf;
			IL_00bf:
			num4 = num;
			num2 = 1;
			goto IL_000b;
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
			int num = 0;
			GridLayoutGroup gridLayoutGroup = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((GridLayoutGroup)(gridLayoutGroup)).constraint != (GridLayoutGroup.Constraint)2)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					gridLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
					if ((UnityEngine.Object)(gridLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					UnityEngine.Debug.LogWarning(("[LoopScrollRect] unsupported GridLayoutGroup constraint"));
					return;
				}
				direction = (LoopScrollRectDirection)(1);
				((UIBehaviour)(this)).Awake();
				if ((UnityEngine.Object)(m_Content))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected unsafe override bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			int num = 19;
			float num11 = default;
			float num10 = default;
			int num3 = default;
			bool flag = default;
			float num24 = default;
			float num23 = default;
			float num12 = default;
			float x = default;
			float num2 = default;
			RectTransform rectTransform2 = default;
			Vector2 vector2 = default;
			float num9 = default;
			float num16 = default;
			int num6 = default;
			float num15 = default;
			float x2 = default;
			float num7 = default;
			float num17 = default;
			int num4 = default;
			RectTransform rectTransform6 = default;
			Vector2 vector6 = default;
			float num22 = default;
			float num20 = default;
			RectTransform rectTransform4 = default;
			Vector2 vector4 = default;
			float num18 = default;
			float num19 = default;
			RectTransform rectTransform3 = default;
			Vector2 vector3 = default;
			float num13 = default;
			float num14 = default;
			float num5 = default;
			while (true)
			{
				RectTransform rectTransform8;
				Vector2 vector8;
				float num27;
				float num28;
				RectTransform rectTransform7;
				Vector2 vector7;
				float num25;
				float num26;
				switch (num)
				{
				case 21:
					if (num11 > 1913848805)
					{
						num = 26;
						continue;
					}
					goto IL_0599;
				case 46:
					num10 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num11 = num10;
					goto IL_033b;
				case 47:
					itemTypeStart += num3 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= 0)
					{
						num = 16;
						continue;
					}
					goto IL_0494;
				case 32:
					flag = (byte)(1) != 0;
					goto IL_05a5;
				case 28:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + m_ContentLeftPadding - num24))
					{
						goto IL_032f;
					}
					num = 24;
					continue;
				case 27:
					num10 = ((LoopScrollRectBase)(this)).DeleteItemAtStart();
					num11 += num10;
					goto IL_033b;
				case 12:
					if (num24 > 1913848805)
					{
						num = 1;
						continue;
					}
					goto IL_0840;
				case 16:
					itemTypeStart = Mathf.Max((itemTypeStart), (0));
					goto IL_0494;
				default:
					flag = (byte)(0) != 0;
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.x < ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x)))
					{
						num = 23;
						continue;
					}
					goto IL_015c;
				case 24:
					num23 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num24 += num23;
					goto IL_0776;
				case 52:
					if (!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - threshold - m_ContentRightPadding - num12))
					{
						goto IL_0581;
					}
					num = 11;
					continue;
				case 40:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0ac6;
				case 42:
					x = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.x;
					num2 = ExprUtility.Divide((ExprUtility.Subtract((x), (ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).CurrentLines - ExprUtility.Xor((-2097817526), (-2097817525))))))), (((LoopScrollRectBase)(this)).CurrentLines));
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(1))) != 0, (itemTypeEnd - itemTypeStart));
					itemTypeStart = itemTypeEnd;
					num3 = Mathf.FloorToInt((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x)) / (num2 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (num4 >= 0)
					{
						num = 8;
						continue;
					}
					goto IL_05b1;
				case 50:
					if (num23 > 1913848805)
					{
						num = 28;
						continue;
					}
					goto IL_032f;
				case 9:
					rectTransform8 = rectTransform2;
					vector8 = vector2;
					num27 = num9;
					num28 = 1913848805;
					goto IL_0d29;
				case 25:
					if (num16 > 1913848805)
					{
						num = 35;
						continue;
					}
					goto IL_095e;
				case 37:
					num23 = ((LoopScrollRectBase)(this)).NewItemAtStart((((byte)(1))) != 0);
					num24 = num23;
					goto IL_0776;
				case 0:
					itemTypeStart -= num6 * ((LoopScrollRectBase)(this)).contentConstraintCount;
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 39;
						continue;
					}
					goto IL_01ef;
				case 51:
					if (num15 > 1913848805)
					{
						num = 52;
						continue;
					}
					goto IL_0581;
				case 11:
					num15 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num12 += num15;
					goto IL_0477;
				case 36:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - m_ContentRightPadding)
					{
						num = 30;
						continue;
					}
					goto IL_05a5;
				case 48:
					rectTransform8 = rectTransform2;
					vector8 = vector2;
					num27 = num9;
					num28 = x2;
					goto IL_0d29;
				case 4:
					((LoopScrollRectBase)(this)).ClearTempPool();
					break;
				case 26:
					flag = (byte)(1) != 0;
					goto IL_0599;
				case 6:
					x2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size.x;
					num7 = (x2 - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - (1))) / (float)((LoopScrollRectBase)(this)).CurrentLines;
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(0))) != 0, (ExprUtility.Subtract((itemTypeEnd), (itemTypeStart))));
					itemTypeEnd = itemTypeStart;
					num6 = Mathf.FloorToInt(((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x) / (num7 + ((LoopScrollRectBase)(this)).contentSpacing)));
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 41;
						continue;
					}
					goto IL_0168;
				case 8:
					if (ExprUtility.Add((itemTypeStart), (num3 * ((LoopScrollRectBase)(this)).contentConstraintCount)) > num4)
					{
						num = 14;
						continue;
					}
					goto IL_05b1;
				case 41:
					if (itemTypeStart - num6 * ((LoopScrollRectBase)(this)).contentConstraintCount < 0)
					{
						num = 17;
						continue;
					}
					goto IL_0168;
				case 14:
					num3 = Mathf.FloorToInt((ExprUtility.Divide((num4 - itemTypeStart), (((LoopScrollRectBase)(this)).contentConstraintCount))));
					goto IL_05b1;
				case 15:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - threshold - m_ContentRightPadding)
					{
						num = 38;
						continue;
					}
					goto IL_0ac6;
				case 23:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 6;
						continue;
					}
					goto IL_015c;
				case 3:
					if (num12 > 1913848805)
					{
						num = 40;
						continue;
					}
					goto IL_0ac6;
				case 13:
					num4 = -1;
					if (totalCount >= 0)
					{
						num = 43;
						continue;
					}
					goto IL_07ba;
				case 33:
					if (itemTypeEnd > itemTypeStart)
					{
						num = 13;
						continue;
					}
					goto IL_0beb;
				case 49:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.x)
					{
						num = 33;
						continue;
					}
					goto IL_0beb;
				case 35:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max.x - m_ContentRightPadding), (num17)))
					{
						num = 10;
						continue;
					}
					goto IL_095e;
				case 43:
					num4 = Mathf.Max((0), (totalCount - (itemTypeEnd - itemTypeStart)));
					num4 = ExprUtility.Divide((num4), (((LoopScrollRectBase)(this)).contentConstraintCount)) * ((LoopScrollRectBase)(this)).contentConstraintCount;
					goto IL_07ba;
				case 5:
					rectTransform7 = rectTransform6;
					vector7 = vector6;
					num25 = num22;
					num26 = 1913848805;
					goto IL_0d61;
				case 1:
					flag = (byte)(1) != 0;
					goto IL_0840;
				case 18:
					rectTransform7 = rectTransform6;
					vector7 = vector6;
					num25 = num22;
					num26 = x;
					goto IL_0d61;
				case 2:
					if (num17 > 1913848805)
					{
						num = 32;
						continue;
					}
					goto IL_05a5;
				case 10:
					num16 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num17 += num16;
					goto IL_0ade;
				case 45:
				{
					itemTypeEnd = itemTypeStart;
					num20 = ExprUtility.Multiply((num3), (num2 + ((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform5 = m_Content;
					Vector2 vector5 = ((RectTransform)(rectTransform5)).anchoredPosition;
					float num21 = num20;
					if (!reverseDirection)
					{
						num22 = num21;
						vector6 = vector5;
						rectTransform6 = rectTransform5;
						num = 18;
					}
					else
					{
						num22 = num21;
						vector6 = vector5;
						rectTransform6 = rectTransform5;
						num = 5;
					}
					continue;
				}
				case 17:
					num6 = Mathf.FloorToInt(((float)itemTypeStart / (float)((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_0168;
				case 22:
					((RectTransform)(rectTransform4)).anchoredPosition = ((vector4) + (new Vector2(num18 + num19, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) + (new Vector3(ExprUtility.Add((num20), (x / -1492999995)), 1913848805, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0beb;
				case 30:
					num16 = ((LoopScrollRectBase)(this)).NewItemAtEnd((((byte)(1))) != 0);
					num17 = num16;
					goto IL_0ade;
				case 38:
					num15 = ((LoopScrollRectBase)(this)).DeleteItemAtEnd();
					num12 = num15;
					goto IL_0477;
				case 29:
					((RectTransform)(rectTransform3)).anchoredPosition = ((vector3) - (new Vector2(num13 + num14, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->center) - (new Vector3(ExprUtility.Add((num5), (x2 / -1492999995)), 1913848805, 1913848805)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->size = (Vector3.zero);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_015c;
				case 39:
					itemTypeStart = Mathf.Max((itemTypeStart), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_01ef;
				case 20:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + threshold + m_ContentLeftPadding)
					{
						num = 46;
						continue;
					}
					goto IL_0599;
				case 34:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x + threshold + m_ContentLeftPadding + num11)
					{
						num = 27;
						continue;
					}
					goto IL_02c2;
				case 7:
					if (num10 > 1913848805)
					{
						num = 34;
						continue;
					}
					goto IL_02c2;
				case 31:
				{
					itemTypeEnd = itemTypeStart;
					num5 = ExprUtility.Multiply((num6), (num7 + ((LoopScrollRectBase)(this)).contentSpacing));
					RectTransform rectTransform = m_Content;
					Vector2 vector = ((RectTransform)(rectTransform)).anchoredPosition;
					float num8 = num5;
					if (!reverseDirection)
					{
						num9 = num8;
						vector2 = vector;
						rectTransform2 = rectTransform;
						num = 9;
					}
					else
					{
						num9 = num8;
						vector2 = vector;
						rectTransform2 = rectTransform;
						num = 48;
					}
					continue;
				}
				case 44:
					{
						if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x < ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min.x), (m_ContentLeftPadding)))
						{
							num = 37;
							continue;
						}
						goto IL_0840;
					}
					IL_05b1:
					num = 47;
					continue;
					IL_02c2:
					num = 21;
					continue;
					IL_0ac6:
					num = 20;
					continue;
					IL_0581:
					num = 3;
					continue;
					IL_0599:
					num = 36;
					continue;
					IL_0ade:
					num = 25;
					continue;
					IL_0d61:
					num19 = num26;
					num18 = num25;
					vector4 = vector7;
					rectTransform4 = rectTransform7;
					num = 22;
					continue;
					IL_0776:
					num = 50;
					continue;
					IL_0494:
					num = 45;
					continue;
					IL_0beb:
					num = 15;
					continue;
					IL_015c:
					num = 49;
					continue;
					IL_07ba:
					num = 42;
					continue;
					IL_0840:
					if (flag)
					{
						num = 4;
						continue;
					}
					break;
					IL_033b:
					num = 7;
					continue;
					IL_0168:
					num = 0;
					continue;
					IL_0477:
					num = 51;
					continue;
					IL_032f:
					num = 12;
					continue;
					IL_01ef:
					num = 31;
					continue;
					IL_095e:
					num = 2;
					continue;
					IL_0d29:
					num14 = num28;
					num13 = num27;
					vector3 = vector8;
					rectTransform3 = rectTransform8;
					num = 29;
					continue;
					IL_05a5:
					num = 44;
					continue;
				}
				break;
			}
			return flag;
		}
	}
}
