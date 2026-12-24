namespace VGame.YIUI.Common
{
	internal sealed class StrategyFeatureTips
	{
		private const int MaxTipsColumns = 3;

		private const float TipsGap = 12f;

		private readonly RectTransform[] tipsColumns;

		private readonly VerticalLayoutGroup[] tipsRows;

		private Transform tipsParent;

		private int tipsSibling;

		private Vector2 tipsOrigin;

		private Vector3 tipsScale;

		private Quaternion tipsRotation;

		private int tipsCount;

		private readonly RectTransform tips;

		private readonly List<Item_FeatureDesc> tipsDescList;

		private readonly ScrollRect tipsScroll;

		private readonly RectTransform tipsDismissArea;

		private Canvas followCanvas;

		private Vector3 followOffset;

		private Rect followBounds;

		public StrategyFeatureTips(RectTransform tips, StrategyTipsColumn columnTemplate, ScrollRect tipsScroll, Button dismissButton, List<Item_FeatureDesc> tipsDescList)
		{
			int num2 = default;
			StrategyTipsColumn strategyTipsColumn = default;
						goto __obf_state_1271_default;
			__obf_state_1271_0:
				if (num2 >= 3)
				{
					return;
				}
				goto __obf_state_1271_4;
			__obf_state_1271_2:
				{
					RectOffset rectOffset = ((LayoutGroup)(((StrategyTipsColumn)(strategyTipsColumn)).ColumnLayout)).padding;
					((RectOffset)(rectOffset)).top = (((RectOffset)(rectOffset)).bottom);
					((GameObject)(((UnityEngine.Component)(strategyTipsColumn)).gameObject)).SetActive((((byte)(0))) != 0);
					tipsColumns[num2] = (RectTransform)((UnityEngine.Component)(strategyTipsColumn)).transform;
					tipsRows[num2] = ((StrategyTipsColumn)(strategyTipsColumn)).FeatureRows;
					num2 += 1;
					goto IL_0162;
				}
			__obf_state_1271_4:
				strategyTipsColumn = UnityEngine.Object.Instantiate((StrategyTipsColumn)(columnTemplate), (Transform)(tips), (((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((StrategyTipsColumn)(strategyTipsColumn)).Title)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((StrategyTipsColumn)(strategyTipsColumn)).Intro)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if ((UnityEngine.Object)(((StrategyTipsColumn)(strategyTipsColumn)).TitleBackground) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1271_1;
				}
				goto IL_0025;
			__obf_state_1271_1:
				((GameObject)(((UnityEngine.Component)(((StrategyTipsColumn)(strategyTipsColumn)).TitleBackground)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0025;
			__obf_state_1271_default:
				{
					tipsColumns = new RectTransform[3];
					tipsRows = new VerticalLayoutGroup[3];
					base..ctor();
					this.tips = tips;
					this.tipsScroll = tipsScroll;
					tipsDismissArea = (RectTransform)((UnityEngine.Component)(dismissButton)).transform;
					((UnityEngine.Events.UnityEvent)(((Button)(dismissButton)).onClick)).AddListener((UnityAction)(new UnityAction(CloseTips)));
					this.tipsDescList = tipsDescList;
					tipsParent = ((Transform)(tips)).parent;
					tipsSibling = ((Transform)(tips)).GetSiblingIndex();
					tipsOrigin = ((RectTransform)(tips)).anchoredPosition;
					tipsColumns[0] = (RectTransform)((UnityEngine.Component)(columnTemplate)).transform;
					tipsRows[ExprUtility.Multiply((-1691519837), (0))] = ((StrategyTipsColumn)(columnTemplate)).FeatureRows;
					num2 = 1;
					goto IL_0162;
				}
			IL_0025:
				goto __obf_state_1271_2;
			IL_0162:
				goto __obf_state_1271_0;


		}

		public unsafe void SetData(List<int> featureList, FP? totalLogic)
		{
			int num = 9;
			int num2 = default;
			VerticalLayoutGroup[] array = default;
			int num4 = default;
			float num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (tipsCount > 0)
					{
						num = 8;
						break;
					}
					goto IL_02b0;
				case 1:
					num = ((num2 < tipsCount) ? 6 : 0);
					break;
				case 5:
					((HorizontalOrVerticalLayoutGroup)(array[num4])).spacing = (num5);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00e2;
				case 3:
					num3 = tipsCount;
					goto IL_0298;
				case 4:
					if (num3 >= tipsDescList.Count)
					{
						return;
					}
					num = 2;
					break;
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI = ((Item_FeatureDescBase)(tipsDescList[0])).u_ComTxt_ContentTextMeshProUGUI;
					FaceInfo faceInfo = ((TMP_FontAsset)(((TMP_Text)(textMeshProUGUI)).font)).faceInfo;
					num5 = ExprUtility.Divide((((FaceInfo*)((nint)(&faceInfo)))->lineHeight * ((TMP_Text)(textMeshProUGUI)).fontSize), (((FaceInfo*)((nint)(&faceInfo)))->pointSize));
					array = tipsRows;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				}
				case 10:
					if (num4 < array.Length)
					{
						num = 5;
						break;
					}
					goto IL_02b0;
				case 6:
					if (tipsDescList.Count <= num2)
					{
						num = 11;
						break;
					}
					goto IL_0075;
				case 11:
					tipsDescList.Add(YIUIFactory.Instantiate<Item_FeatureDesc>((RectTransform)((RectTransform)((UnityEngine.Component)(tipsRows[0])).transform)));
					goto IL_0075;
				case 7:
					((Item_FeatureDesc)(tipsDescList[num2])).SetData((featureList[num2]), (((byte)(1))) != 0, (totalLogic));
					num2 += 1;
					goto IL_01aa;
				case 2:
					((GameObject)(tipsDescList[num3].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0298;
				default:
					{
						tipsCount = featureList.Count;
						num2 = 0;
						goto IL_01aa;
					}
					IL_01aa:
					num = 1;
					break;
					IL_0075:
					num = 7;
					break;
					IL_02b0:
					num = 3;
					break;
					IL_0298:
					num = 4;
					break;
					IL_00e2:
					num = 10;
					break;
				}
			}
		}

		public unsafe void ShowTips(bool raiseAboveList = false, RectTransform followItem = null, bool expandRight = false)
		{
			int num = 16;
			RectTransform rectTransform = default;
			Vector3 vector = default;
			int num4 = default;
			Rect rect2 = default;
			Camera camera = default;
			object obj2 = default;
			Rect rect4 = default;
			Canvas canvas2 = default;
			float num3 = default;
			int num8 = default;
			int num10 = default;
			float num5 = default;
			float num9 = default;
			float num7 = default;
			Canvas canvas = default;
			Vector2 vector2 = default;
			Vector2 vector3 = default;
			float num12 = default;
			Rect rect = default;
			bool flag = default;
			while (true)
			{
				Rect rect3;
				object obj;
				switch (num)
				{
				case 8:
				{
					RectTransform rectTransform3 = tips;
					RectTransform rectTransform4 = rectTransform;
					rect3 = ((RectTransform)(rectTransform)).rect;
					float x = ((Rect*)((nint)(&rect3)))->xMax;
					rect3 = ((RectTransform)(rectTransform)).rect;
					vector = ((Transform)(rectTransform3)).InverseTransformPoint((((Transform)(rectTransform4)).TransformPoint((new Vector3(x, ((Rect*)((nint)(&rect3)))->yMax)))));
					rect3 = ((RectTransform)(tipsColumns[num4])).rect;
					if (((Rect*)((nint)(&rect3)))->height > ((Rect*)((nint)(&rect2)))->height)
					{
						num = 4;
						break;
					}
					goto IL_06e9;
				}
				case 6:
					camera = (Camera)obj2;
					rect4 = StrategyFeatureTips.GetVisiblePixels((Canvas)(canvas2));
					rect2 = StrategyFeatureTips.GetTipsBounds((RectTransform)(tips), (Camera)(camera), (rect4));
					rect3 = ((RectTransform)(rectTransform)).rect;
					num3 = ((Rect*)((nint)(&rect3)))->width;
					if (num3 > ((Rect*)((nint)(&rect2)))->width)
					{
						num = 7;
						break;
					}
					goto IL_0472;
				case 10:
					num4 = ((StrategyFeatureTips)(this)).SplitTips((((Rect*)((nint)(&rect2)))->height), (num8));
					goto IL_050f;
				case 0:
					num = ((num10 <= num4) ? 12 : 8);
					break;
				case 2:
					num5 = num9;
					num7 = 1913848805;
					num10 = 0;
					goto IL_013f;
				case 9:
					((StrategyFeatureTips)(this)).PositionDismissArea((Camera)(camera), (((Canvas)(canvas2)).pixelRect));
					((GameObject)(((UnityEngine.Component)(tipsDismissArea)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 1:
					((Transform)(tips)).SetParent((Transform)(((UnityEngine.Component)(canvas)).transform), (((byte)(1))) != 0);
					((Transform)(tips)).SetAsLastSibling();
					goto IL_0368;
				case 4:
					((StrategyFeatureTips)(this)).EnableTipsScroll((RectTransform)(tipsColumns[num4]), (((Rect*)((nint)(&rect2)))->height));
					num7 = ((Rect*)((nint)(&rect2)))->height;
					goto IL_06e9;
				case 5:
					num8 = Mathf.Clamp((Mathf.FloorToInt((ExprUtility.Divide((ExprUtility.Add((((Rect*)((nint)(&rect2)))->width), (1270270880))), (num3 + 1270270880))))), (1), (3));
					num4 = 0;
					rect3 = ((RectTransform)(rectTransform)).rect;
					if (((Rect*)((nint)(&rect3)))->height > ((Rect*)((nint)(&rect2)))->height)
					{
						num = 11;
						break;
					}
					goto IL_050f;
				case 7:
				{
					RectTransform rectTransform5 = tips;
					((Transform)(rectTransform5)).localScale = ((((Transform)(rectTransform5)).localScale) * (((Rect*)((nint)(&rect2)))->width / num3));
					rect2 = StrategyFeatureTips.GetTipsBounds((RectTransform)(tips), (Camera)(camera), (rect4));
					goto IL_0472;
				}
				case 15:
					obj = ((Canvas)(canvas2)).worldCamera;
					goto IL_0706;
				case 14:
					vector2 = ((RectTransform)(rectTransform)).anchoredPosition;
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(tips), (((Rect*)((nint)(&rect4)))->min), (Camera)(camera), out vector3);
					num12 = ((!(vector3.x > ((Rect*)((nint)(&rect2)))->center.x)) ? 943836882 : 1908845755);
					num = 13;
					break;
				case 12:
				{
					RectTransform rectTransform2 = tipsColumns[num10];
					((RectTransform)(rectTransform2)).anchoredPosition = ((vector2) + ((Vector2.right) * (ExprUtility.Multiply((num10), (num5)))));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform2));
					float num13 = num7;
					rect3 = ((RectTransform)(rectTransform2)).rect;
					num7 = Mathf.Max((num13), (((Rect*)((nint)(&rect3)))->height));
					num10 = ExprUtility.Add((num10), (1));
					goto IL_013f;
				}
				case 17:
					followCanvas = canvas2;
					followOffset = (((Transform)(tips)).position) - (((Transform)(followItem)).position);
					followBounds = rect;
					goto IL_01ef;
				case 13:
				{
					float num11 = num12 * (num3 + 1270270880);
					num9 = (expandRight ? (0f - num11) : num11);
					num = 2;
					break;
				}
				default:
					((StrategyFeatureTips)(this)).CloseTips();
					rectTransform = tipsColumns[ExprUtility.Multiply((-1691519837), (0))];
					((RectTransform)(tips)).anchoredPosition = (tipsOrigin);
					tipsScale = ((Transform)(tips)).localScale;
					tipsRotation = ((Transform)(tips)).localRotation;
					((GameObject)(((UnityEngine.Component)(tips)).gameObject)).SetActive((((byte)(1))) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					canvas = ((UnityEngine.Component)(tips)).GetComponentInParent<Canvas>();
					canvas2 = ((Canvas)(canvas)).rootCanvas;
					if (((Canvas)(canvas2)).renderMode == RenderMode.ScreenSpaceOverlay)
					{
						obj = null;
						goto IL_0706;
					}
					num = 15;
					break;
				case 11:
					if (num8 > (1))
					{
						num = 10;
						break;
					}
					goto IL_050f;
				case 18:
					((StrategyFeatureTips)(this)).ClampToVisibleArea((rect2), (rect));
					flag = ((GameObject)(((UnityEngine.Component)(tipsScroll)).gameObject)).activeSelf;
					if (ExprUtility.Or((raiseAboveList ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						num = 1;
						break;
					}
					goto IL_0368;
				case 3:
					{
						float num2 = vector.x - num3 + Mathf.Min((1913848805), (ExprUtility.Multiply((num4), (num5))));
						float num6 = ExprUtility.Add((vector.x), (Mathf.Max((1913848805), ((float)num4 * num5))));
						rect = Rect.MinMaxRect((num2), (vector.y - num7), (num6), (vector.y));
						if ((UnityEngine.Object)(followItem) != (UnityEngine.Object)(null))
						{
							num = 17;
							break;
						}
						goto IL_01ef;
					}
					IL_0368:
					if (flag)
					{
						num = 9;
						break;
					}
					return;
					IL_06e9:
					num = 3;
					break;
					IL_0472:
					num = 5;
					break;
					IL_013f:
					num = 0;
					break;
					IL_01ef:
					num = 18;
					break;
					IL_050f:
					num = 14;
					break;
					IL_0706:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		public void MoveWithItem(Vector3 itemPosition)
		{
			int num = 1;
			Camera camera = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (!((GameObject)(((UnityEngine.Component)(tips)).gameObject)).activeSelf)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					((StrategyFeatureTips)(this)).PositionDismissArea((Camera)(camera), (((Canvas)(followCanvas)).pixelRect));
					return;
				case 5:
					if (((Canvas)(followCanvas)).renderMode == RenderMode.ScreenSpaceOverlay)
					{
						obj = null;
						goto IL_0151;
					}
					num = 2;
					break;
				case 4:
					camera = (Camera)obj2;
					((Transform)(tips)).position = ((itemPosition) + (followOffset));
					((StrategyFeatureTips)(this)).ClampToVisibleArea((StrategyFeatureTips.GetTipsBounds((RectTransform)(tips), (Camera)(camera), (StrategyFeatureTips.GetVisiblePixels((Canvas)(followCanvas))))), (followBounds));
					if (((GameObject)(((UnityEngine.Component)(tipsScroll)).gameObject)).activeSelf)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(followCanvas) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 2:
					{
						obj = ((Canvas)(followCanvas)).worldCamera;
						goto IL_0151;
					}
					IL_0151:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		private unsafe void ClampToVisibleArea(Rect safe, Rect bounds)
		{
			float x = Mathf.Max((1913848805), (((Rect*)((nint)(&safe)))->xMin - ((Rect*)((nint)(&bounds)))->xMin)) + Mathf.Min((1913848805), (((Rect*)((nint)(&safe)))->xMax - ((Rect*)((nint)(&bounds)))->xMax));
			float y = Mathf.Max((1913848805), (((Rect*)((nint)(&safe)))->yMin - ((Rect*)((nint)(&bounds)))->yMin)) + Mathf.Min((1913848805), (((Rect*)((nint)(&safe)))->yMax - ((Rect*)((nint)(&bounds)))->yMax));
			RectTransform rectTransform = tips;
			((Transform)(rectTransform)).position = ((((Transform)(rectTransform)).position) + (((Transform)(tips)).TransformVector((new Vector3(x, y)))));
		}

		private unsafe void PositionDismissArea(Camera camera, Rect canvasPixels)
		{
			Rect rect = StrategyFeatureTips.GetTipsBounds((RectTransform)(tips), (Camera)(camera), (canvasPixels));
			((Transform)(tipsDismissArea)).localPosition = ((Vector3)(((Rect*)((nint)(&rect)))->center));
			((RectTransform)(tipsDismissArea)).sizeDelta = (((Rect*)((nint)(&rect)))->size);
		}

		private unsafe static Rect GetVisiblePixels(Canvas canvas)
		{
			Rect rect = Screen.safeArea;
			Rect rect2 = ((Canvas)(canvas)).pixelRect;
			return Rect.MinMaxRect((Mathf.Max((((Rect*)((nint)(&rect)))->xMin), (((Rect*)((nint)(&rect2)))->xMin))), (Mathf.Max((((Rect*)((nint)(&rect)))->yMin), (((Rect*)((nint)(&rect2)))->yMin))), (Mathf.Min((((Rect*)((nint)(&rect)))->xMax), (((Rect*)((nint)(&rect2)))->xMax))), (Mathf.Min((((Rect*)((nint)(&rect)))->yMax), (((Rect*)((nint)(&rect2)))->yMax))));
		}

		private unsafe int SplitTips(float height, int columnLimit)
		{
			int num = 12;
			RectTransform rectTransform = default;
			int num4 = default;
			int num5 = default;
			RectTransform ownerRectTransform = default;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 8:
					rect = ((RectTransform)(rectTransform)).rect;
					if (!(((Rect*)((nint)(&rect)))->height > height))
					{
						goto IL_009b;
					}
					num = 7;
					break;
				case 2:
					num4 = 0;
					goto IL_0233;
				case 3:
					if (num5 > 0)
					{
						num = 8;
						break;
					}
					goto IL_009b;
				case 15:
					ownerRectTransform = tipsDescList[num2].OwnerRectTransform;
					((Transform)(ownerRectTransform)).SetParent((Transform)(((UnityEngine.Component)(tipsRows[num3])).transform), (((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(ownerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (num3 < columnLimit - (1))
					{
						num = 5;
						break;
					}
					goto IL_0136;
				case 13:
					((GameObject)(((UnityEngine.Component)(tipsColumns[num3 += 1])).gameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(ownerRectTransform)).SetParent((Transform)(((UnityEngine.Component)(tipsRows[num3])).transform), (((byte)(0))) != 0);
					goto IL_0136;
				case 4:
					return 0;
				case 9:
					columnLimit = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0136;
				case 14:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					((GameObject)(((UnityEngine.Component)(tipsColumns[num3])).gameObject)).SetActive((((byte)(1))) != 0);
					flag = (byte)(0) != 0;
					num2 = num5;
					goto IL_037b;
				case 10:
					if (num2 < tipsCount)
					{
						num = 15;
						break;
					}
					return num3;
				case 11:
					((GameObject)(tipsDescList[num4].OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num4 += 1;
					goto IL_0233;
				case 5:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(tipsColumns[num3]));
					rect = ((RectTransform)(tipsColumns[num3])).rect;
					if (((Rect*)((nint)(&rect)))->height > height)
					{
						num = ((!flag) ? 9 : 13);
						break;
					}
					goto IL_0136;
				default:
					rectTransform = tipsColumns[0];
					num5 = tipsCount;
					goto IL_03c8;
				case 7:
					((GameObject)(tipsDescList[num5 = ExprUtility.Subtract((num5), (1))].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					goto IL_03c8;
				case 6:
					num = ((num4 < tipsCount) ? 11 : 4);
					break;
				case 1:
					rect = ((RectTransform)(rectTransform)).rect;
					num = ((!(((Rect*)((nint)(&rect)))->height > height)) ? 14 : 2);
					break;
				case 0:
					{
						flag = (byte)(1) != 0;
						num2 += 1;
						goto IL_037b;
					}
					IL_03c8:
					num = 3;
					break;
					IL_0136:
					num = 0;
					break;
					IL_009b:
					num = 1;
					break;
					IL_0233:
					num = 6;
					break;
					IL_037b:
					num = 10;
					break;
				}
			}
		}

		private unsafe static Rect GetTipsBounds(RectTransform tips, Camera camera, Rect screen)
		{
			Vector2 vector = default;
			RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(tips), (((Rect*)((nint)(&screen)))->min), (Camera)(camera), out vector);
			Vector2 vector2 = default;
			RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(tips), (((Rect*)((nint)(&screen)))->max), (Camera)(camera), out vector2);
			return Rect.MinMaxRect((Mathf.Min((vector.x), (vector2.x))), (Mathf.Min((vector.y), (vector2.y))), (Mathf.Max((vector.x), (vector2.x))), (Mathf.Max((vector.y), (vector2.y))));
		}

		private unsafe void EnableTipsScroll(RectTransform column, float height)
		{
			RectTransform rectTransform = ((ScrollRect)(tipsScroll)).viewport;
			((Transform)(rectTransform)).SetAsLastSibling();
			((RectTransform)(rectTransform)).anchorMin = (((RectTransform)(column)).anchorMin);
			((RectTransform)(rectTransform)).anchorMax = (((RectTransform)(column)).anchorMax);
			((RectTransform)(rectTransform)).pivot = (((RectTransform)(column)).pivot);
			Rect rect = ((RectTransform)(column)).rect;
			((RectTransform)(rectTransform)).sizeDelta = (new Vector2(((Rect*)((nint)(&rect)))->width, height));
			((RectTransform)(rectTransform)).anchoredPosition = (((RectTransform)(column)).anchoredPosition);
			((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((Transform)(column)).SetParent((Transform)(rectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((RectTransform)(column)).anchoredPosition = (Vector2.zero);
			((ScrollRect)(tipsScroll)).content = (RectTransform)(column);
			((ScrollRect)(tipsScroll)).StopMovement();
			((ScrollRect)(tipsScroll)).verticalNormalizedPosition = (1908845755);
		}

		public void OnTipsPointUp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((GameObject)(((UnityEngine.Component)(tipsScroll)).gameObject)).activeSelf)
					{
						break;
					}
					return;
				case 0:
					((StrategyFeatureTips)(this)).CloseTips();
					return;
				}
				num = 0;
			}
		}

		public void CloseTips()
		{
			int num = 1;
			RectTransform ownerRectTransform = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					followCanvas = null;
					if (!((GameObject)(((UnityEngine.Component)(tips)).gameObject)).activeSelf)
					{
						return;
					}
					num = 10;
					break;
				case 4:
					ownerRectTransform = tipsDescList[num3].OwnerRectTransform;
					if ((UnityEngine.Object)(((Transform)(ownerRectTransform)).parent) != (UnityEngine.Object)(((UnityEngine.Component)(tipsRows[0])).transform))
					{
						num = 11;
						break;
					}
					goto IL_0215;
				case 7:
					num = ((num2 >= 3) ? 13 : 5);
					break;
				case 2:
					num = ((num3 < tipsCount) ? 4 : 8);
					break;
				case 11:
					((Transform)(ownerRectTransform)).SetParent((Transform)(((UnityEngine.Component)(tipsRows[0])).transform), (((byte)(0))) != 0);
					goto IL_0215;
				case 13:
					if ((UnityEngine.Object)(((Transform)(tips)).parent) != (UnityEngine.Object)(tipsParent))
					{
						num = 6;
						break;
					}
					goto IL_00cb;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020a;
				case 10:
					((GameObject)(((UnityEngine.Component)(tips)).gameObject)).SetActive((((byte)(0))) != 0);
					if ((UnityEngine.Object)(((ScrollRect)(tipsScroll)).content) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_02cd;
				case 9:
					((Transform)(ownerRectTransform)).SetAsLastSibling();
					num3 += 1;
					goto IL_020a;
				case 3:
				{
					RectTransform rectTransform = ((ScrollRect)(tipsScroll)).content;
					((Transform)(rectTransform)).SetParent((Transform)(tips), (((byte)(0))) != 0);
					((RectTransform)(rectTransform)).anchoredPosition = (((RectTransform)(((ScrollRect)(tipsScroll)).viewport)).anchoredPosition);
					((ScrollRect)(tipsScroll)).content = (RectTransform)(null);
					((GameObject)(((UnityEngine.Component)(tipsScroll)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(tipsDismissArea)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_02cd;
				}
				case 6:
					((Transform)(tips)).SetParent((Transform)(tipsParent), (((byte)(0))) != 0);
					((Transform)(tips)).SetSiblingIndex((tipsSibling));
					((Transform)(tips)).localRotation = (tipsRotation);
					goto IL_00cb;
				case 8:
					num2 = 1;
					goto IL_011f;
				case 5:
					((GameObject)(((UnityEngine.Component)(tipsColumns[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_011f;
				case 12:
					{
						((Transform)(tips)).localScale = (tipsScale);
						return;
					}
					IL_011f:
					num = 7;
					break;
					IL_02cd:
					num = 0;
					break;
					IL_020a:
					num = 2;
					break;
					IL_00cb:
					num = 12;
					break;
					IL_0215:
					num = 9;
					break;
				}
			}
		}
	}
}
