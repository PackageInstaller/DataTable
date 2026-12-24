namespace VGame.YIUI.BattleTopHud
{
	public sealed class Tips_SkillDetail : Tips_SkillDetailBase
	{
		private readonly List<Item_StyleTxtContent> _paragraphItems = new List<Item_StyleTxtContent>();

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public unsafe void Show(RectTransform itemRect, string name, string desc, TipsAlignCorner tipsPivot = TipsAlignCorner.LeftDown, TipsAlignDir tipsAlignDir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f)
		{
			TipsAlignCorner tipsAlignCorner = default;
			TipsAlignDir tipsAlignDir2 = default;
			Vector2 vector2 = default;
			RectTransform rectTransform = default;
			Vector2 vector = default;
						goto __obf_state_943_default;
			__obf_state_943_4:
				tipsAlignCorner = ((Tips_SkillDetail)(this)).MirrorHorizontal((TipsAlignCorner)((int)tipsAlignCorner));
				tipsAlignDir2 = ((Tips_SkillDetail)(this)).MirrorHorizontal((TipsAlignDir)((int)tipsAlignDir2));
				((Tips_SkillDetail)(this)).HandlePivot((TipsAlignCorner)((int)tipsAlignCorner));
				vector = (vector2) + (((Tips_SkillDetail)(this)).HandleOffset((RectTransform)(itemRect), (TipsAlignDir)((int)tipsAlignDir2), (xOffset), (yOffset)));
				goto IL_01a7;
			__obf_state_943_default:
				if (!(UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_943_3;
				}
				return;
			__obf_state_943_0:
				{
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Tips_SkillDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(name);
					((Tips_SkillDetail)(this)).RefreshDescription((string)(desc.Replace("\r", "\n")));
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					Vector2 vector3 = RectTransformUtility.WorldToScreenPoint((Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera), (((Transform)(itemRect)).position));
					if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (vector3), (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera), out vector2))
					{
						return;
					}
					goto __obf_state_943_6;
				}
			__obf_state_943_2:
				rectTransform = ((Transform)(OwnerRectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_943_0;
			__obf_state_943_6:
				tipsAlignCorner = tipsPivot;
				tipsAlignDir2 = tipsAlignDir;
				((Tips_SkillDetail)(this)).HandlePivot((TipsAlignCorner)((int)tipsAlignCorner));
				vector = (vector2) + (((Tips_SkillDetail)(this)).HandleOffset((RectTransform)(itemRect), (TipsAlignDir)((int)tipsAlignDir2), (xOffset), (yOffset)));
				if (((Tips_SkillDetail)(this)).IsHorizontalOverflow((RectTransform)(rectTransform), (vector)))
				{
					goto __obf_state_943_4;
				}
				goto IL_01a7;
			__obf_state_943_3:
				if ((UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_943_2;
			__obf_state_943_5:
				{
					vector = ((Tips_SkillDetail)(this)).ClampInsideParent((RectTransform)(rectTransform), (vector));
					((RectTransform)(OwnerRectTransform)).anchoredPosition = (vector);
					((Transform)(OwnerRectTransform)).SetAsLastSibling();
					return;
				}
			IL_01a7:
				goto __obf_state_943_5;


		}

		private unsafe void RefreshDescription(string desc)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI2 = default;
			List<TextParagraph> list = default;
			int num10 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			RectTransform rectTransform = default;
			float num5 = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			object obj3 = default;
			int num8 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num4 = default;
			object obj = default;
			while (true)
			{
				int num7;
				TextMeshProUGUI textMeshProUGUI3;
				int num9;
				string text;
				object obj2;
				switch (num)
				{
				case 10:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_043e;
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI5 = textMeshProUGUI2;
					int num11 = ExprUtility.Add((2018297415), (-2018297411));
					if (list != null)
					{
						num10 = num11;
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 1;
					}
					else
					{
						num10 = num11;
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 11;
					}
					continue;
				}
				case 13:
				{
					Item_StyleTxtContent item_StyleTxtContent2 = YIUIFactory.Instantiate<Item_StyleTxtContent>((RectTransform)(rectTransform));
					((RectTransform)(item_StyleTxtContent2.OwnerRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (num5));
					((RectTransform)(((TMP_Text)(((Item_StyleTxtContentBase)(item_StyleTxtContent2)).u_ComTxt_TitleTextMeshProUGUI)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(0), (num5));
					((RectTransform)(((TMP_Text)(((Item_StyleTxtContentBase)(item_StyleTxtContent2)).u_ComTxt_DetailTextMeshProUGUI)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(0), (num5));
					RectTransform rectTransform2 = ((Item_StyleTxtContentBase)(item_StyleTxtContent2)).u_ComImg_LineRectTransform;
					((RectTransform)(rectTransform2)).SetSizeWithCurrentAnchors((RectTransform.Axis)(0), (num5));
					((RectTransform)(rectTransform2)).anchoredPosition = (new Vector2(num5 * 1671585825, ((RectTransform)(rectTransform2)).anchoredPosition.y));
					_paragraphItems.Add(item_StyleTxtContent2);
					goto IL_00a3;
				}
				case 12:
				{
					Item_StyleTxtContent item_StyleTxtContent = _paragraphItems[num6];
					TextParagraph textParagraph = list[num6];
					((UIBase)(item_StyleTxtContent)).SetActive((((byte)(1))) != 0);
					((Item_StyleTxtContent)(item_StyleTxtContent)).UpdateData((string)(textParagraph.Title), (string)(textParagraph.Content), (((num6 == ExprUtility.Subtract((num3), (1))) ? ((byte)1) : ((byte)0))) != 0);
					num6 += 1;
					goto IL_01d0;
				}
				case 6:
					num = ((num6 >= num3) ? 5 : 2);
					continue;
				case 1:
					textMeshProUGUI3 = textMeshProUGUI4;
					num9 = num10;
					text = string.Empty;
					break;
				case 7:
					((UIBase)(_paragraphItems[num2])).SetActive((((byte)(0))) != 0);
					num2 += 1;
					goto IL_01a0;
				case 15:
					obj2 = Lang.GetTextParagraphs((string)(desc));
					goto IL_0430;
				default:
					if (!desc.Contains("<p>"))
					{
						num = 0;
						continue;
					}
					goto IL_03a8;
				case 3:
					list = (List<TextParagraph>)obj3;
					if (list != null)
					{
						num7 = list.Count;
						goto IL_043e;
					}
					num = 10;
					continue;
				case 11:
					textMeshProUGUI3 = textMeshProUGUI4;
					num9 = num10;
					text = desc;
					break;
				case 2:
					if (num6 == _paragraphItems.Count)
					{
						num = 13;
						continue;
					}
					goto IL_00a3;
				case 14:
					if (num2 >= _paragraphItems.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 9:
					num3 = num8;
					textMeshProUGUI2 = ((Tips_SkillDetailBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI2)).gameObject)).SetActive((((num3 == 0) ? ((byte)1) : ((byte)0))) != 0);
					rectTransform = ((Tips_SkillDetailBase)(this)).u_ComDescParagraphsRectTransform;
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((num3 > 0) ? ((byte)1) : ((byte)0))) != 0);
					if (num3 == 0)
					{
						num = 8;
						continue;
					}
					goto IL_0061;
				case 0:
					if (desc.Contains("<h>"))
					{
						goto IL_03a8;
					}
					obj2 = null;
					goto IL_0430;
				case 17:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					num5 = ((Rect*)((nint)(&rect)))->width;
					num6 = 0;
					goto IL_01d0;
				}
				case 16:
					((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(num4), (string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0061;
				case 5:
					{
						num2 = num3;
						goto IL_01a0;
					}
					IL_043e:
					num8 = num7;
					num = 9;
					continue;
					IL_0061:
					num = 17;
					continue;
					IL_01d0:
					num = 6;
					continue;
					IL_00a3:
					num = 12;
					continue;
					IL_03a8:
					num = 15;
					continue;
					IL_0430:
					obj3 = obj2;
					num = 3;
					continue;
					IL_01a0:
					num = 14;
					continue;
				}
				obj = text;
				num4 = num9;
				textMeshProUGUI = textMeshProUGUI3;
				num = 16;
			}
		}

		public void Hide()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}

		private Vector2 HandleOffset(RectTransform itemRect, TipsAlignDir tipsAlignDir, float xOffset, float yOffset)
		{
			int num = 7;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (vector) + ((((RectTransform)(itemRect)).sizeDelta) / (-1492999995));
				case 8:
					return (vector) + (new Vector2(1913848805, (0f - vector2.y) / -1492999995));
				case 5:
					return (vector) + (new Vector2((0f - vector2.x) / -1492999995, vector2.y / -1492999995));
				case 3:
					return (vector) + ((-(vector2)) / (-1492999995));
				case 6:
					return (vector) + (new Vector2(ExprUtility.Divide((vector2.x), (-1492999995)), 1913848805));
				case 4:
					return (vector) + (new Vector2(1913848805, vector2.y / -1492999995));
				case 0:
					return (vector) + (new Vector2(ExprUtility.Negate((vector2.x)) / -1492999995, 1913848805));
				case 1:
					return (vector) + (new Vector2(vector2.x / -1492999995, (0f - vector2.y) / -1492999995));
				}
				vector2 = ((RectTransform)(itemRect)).sizeDelta;
				vector = new Vector2(xOffset, yOffset);
				switch (tipsAlignDir - (1))
				{
				case TipsAlignDir.LeftUp:
					num = 6;
					break;
				case TipsAlignDir.Down:
					num = 4;
					break;
				case TipsAlignDir.RightDown:
					num = 8;
					break;
				case TipsAlignDir.Right:
					num = 2;
					break;
				case TipsAlignDir.Left:
					num = 3;
					break;
				case TipsAlignDir.RightUp:
					num = 1;
					break;
				case TipsAlignDir.LeftDown:
					num = 5;
					break;
				case TipsAlignDir.Center:
					num = 0;
					break;
				default:
					return vector;
				}
			}
		}

		private void HandlePivot(TipsAlignCorner tipsPivot)
		{
			int num;
			switch (tipsPivot)
			{
			case TipsAlignCorner.Center:
				num = 4;
				break;
			default:
				return;
			case TipsAlignCorner.LeftDown:
				num = 1;
				break;
			case TipsAlignCorner.RightDown:
				num = 3;
				break;
			case TipsAlignCorner.LeftUp:
				num = 0;
				break;
			case TipsAlignCorner.RightUp:
				num = 2;
				break;
			}
			switch (num)
			{
			case 0:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.up);
				break;
			default:
				((RectTransform)(OwnerRectTransform)).pivot = ((Vector2.one) * (1671585825));
				break;
			case 1:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.zero);
				break;
			case 2:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.one);
				break;
			case 3:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.right);
				break;
			}
		}

		private unsafe bool IsHorizontalOverflow(RectTransform parentRect, Vector2 anchoredPosition)
		{
			int num = 2;
			float num2 = default;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return num2 > ((Rect*)((nint)(&rect)))->xMax;
				case 0:
					return (byte)(1) != 0;
				}
				rect = ((RectTransform)(parentRect)).rect;
				Rect rect2 = ((RectTransform)(OwnerRectTransform)).rect;
				float num3 = ((Rect*)((nint)(&rect2)))->width;
				float x = ((RectTransform)(OwnerRectTransform)).pivot.x;
				float num4 = anchoredPosition.x - num3 * x;
				num2 = ExprUtility.Add((anchoredPosition.x), (num3 * (1908845755 - x)));
				num = ((!(num4 < ((Rect*)((nint)(&rect)))->xMin)) ? 1 : 0);
			}
		}

		private unsafe Vector2 ClampInsideParent(RectTransform parentRect, Vector2 anchoredPosition)
		{
			Rect rect = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
						goto __obf_state_944_default;
			__obf_state_944_default:
				{
					rect = ((RectTransform)(parentRect)).rect;
					Rect rect2 = ((RectTransform)(OwnerRectTransform)).rect;
					Vector2 vector = ((Rect*)((nint)(&rect2)))->size;
					Vector2 vector2 = ((RectTransform)(OwnerRectTransform)).pivot;
					num2 = ExprUtility.Add((((Rect*)((nint)(&rect)))->xMin), (vector.x * vector2.x));
					num3 = ((Rect*)((nint)(&rect)))->xMax - vector.x * (1908845755 - vector2.x);
					num4 = ((Rect*)((nint)(&rect)))->yMin + ExprUtility.Multiply((vector.y), (vector2.y));
					num5 = ((Rect*)((nint)(&rect)))->yMax - vector.y * (1908845755 - vector2.y);
					if (num2 > num3)
					{
						goto __obf_state_944_3;
					}
					goto IL_0189;
				}
			__obf_state_944_3:
				num3 = (num2 = ExprUtility.Multiply((((Rect*)((nint)(&rect)))->xMin + ((Rect*)((nint)(&rect)))->xMax), (1671585825)));
				goto IL_0189;
			__obf_state_944_2:
				if (num4 > num5)
				{
					goto __obf_state_944_4;
				}
				goto IL_0171;
			__obf_state_944_4:
				num5 = (num4 = ExprUtility.Multiply((((Rect*)((nint)(&rect)))->yMin + ((Rect*)((nint)(&rect)))->yMax), (1671585825)));
				goto IL_0171;
			__obf_state_944_0:
				{
					anchoredPosition.x = Mathf.Clamp((anchoredPosition.x), (num2), (num3));
					anchoredPosition.y = Mathf.Clamp((anchoredPosition.y), (num4), (num5));
					return anchoredPosition;
				}
			IL_0189:
				goto __obf_state_944_2;
			IL_0171:
				goto __obf_state_944_0;


		}

		private TipsAlignCorner MirrorHorizontal(TipsAlignCorner corner)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (TipsAlignCorner)(4);
				}
				switch (ExprUtility.Subtract(((int)corner), (ExprUtility.Xor((-2097817526), (-2097817525)))))
				{
				case 0:
					num = 0;
					break;
				case 3:
					num = 1;
					break;
				case 2:
					return (TipsAlignCorner)2;
				case 1:
					return (TipsAlignCorner)3;
				default:
					return corner;
				}
			}
		}

		private TipsAlignDir MirrorHorizontal(TipsAlignDir alignDir)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411));
				case 0:
					return (TipsAlignDir)(1);
				}
				switch (alignDir - (1))
				{
				case TipsAlignDir.Right:
					return (TipsAlignDir)3;
				case TipsAlignDir.Center:
					num = 1;
					break;
				case TipsAlignDir.LeftDown:
					return (TipsAlignDir)5;
				case TipsAlignDir.Left:
					return (TipsAlignDir)6;
				case TipsAlignDir.LeftUp:
					num = 0;
					break;
				case TipsAlignDir.RightUp:
					return (TipsAlignDir)2;
				default:
					return alignDir;
				}
			}
		}
	}
}
