namespace VGame.YIUI.FinalChallenge
{
	public sealed class FinalChallengePanel_DesignLayer : FinalChallengePanel_DesignLayerBase
	{
		public void SetTitle(string title)
		{
			if (title == null)
			{
				title = string.Empty;
			}
			switch (0)
			{
			}
			((TMP_Text)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1)).text = (string)(title);
		}

		public void SetBackBar(string title)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(title))
					{
						return;
					}
					break;
				case 0:
					((Panel_Back)(((FinalChallengePanel_DesignLayerBase)(this)).u_UIPanel_Back)).SetTitle((string)(title));
					return;
				}
				num = 0;
			}
		}

		public void SetBackBar(System.Action clickBack)
		{
			if (clickBack != null)
			{
				switch (0)
				{
				}
				((Panel_Back)(((FinalChallengePanel_DesignLayerBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(clickBack));
			}
		}

		public void SetBackBar(string title, System.Action clickBack)
		{
			((FinalChallengePanel_DesignLayer)(this)).SetBackBar((string)(title));
			((FinalChallengePanel_DesignLayer)(this)).SetBackBar((System.Action)(clickBack));
		}

		public void SetChallengeButton(string btnName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(btnName))
					{
						return;
					}
					break;
				case 1:
					((Btn_Common_Big)(((FinalChallengePanel_DesignLayerBase)(this)).u_UIBtn_Challenge)).SetBtnName((string)(btnName));
					return;
				}
				num = 1;
			}
		}

		public void SetChallengeButton(UnityAction click)
		{
			if (click != null)
			{
				switch (0)
				{
				}
				((Btn_Common_Big)(((FinalChallengePanel_DesignLayerBase)(this)).u_UIBtn_Challenge)).SetBtnAction((UnityAction)(click));
			}
		}

		public void SetChallengeButton(string btnName, UnityAction click)
		{
			((FinalChallengePanel_DesignLayer)(this)).SetChallengeButton((string)(btnName));
			((FinalChallengePanel_DesignLayer)(this)).SetChallengeButton((UnityAction)(click));
		}

		public void SetBubbleTexts(IList<int> textIds)
		{
			int num2 = default;
			List<string> list = default;
						goto __obf_state_631_default;
			__obf_state_631_0:
				if (num2 >= textIds.Count)
				{
					goto IL_0059;
				}
				goto __obf_state_631_3;
			__obf_state_631_4:
				list = new List<string>();
				num2 = 0;
				goto IL_0049;
			__obf_state_631_3:
				list.Add(Lang.GetText((textIds[num2]), (((byte)(0))) != 0));
				num2 += 1;
				goto IL_0049;
			__obf_state_631_default:
				list = null;
				if (textIds != null)
				{
					goto __obf_state_631_4;
				}
				goto IL_0059;
			__obf_state_631_1:
				{
					((FinalChallengePanel_DesignLayer)(this)).SetBubbleTexts((List<string>)(list));
					return;
				}
			IL_0059:
				goto __obf_state_631_1;
			IL_0049:
				goto __obf_state_631_0;


		}

		public void SetBubbleTexts(List<string> texts)
		{
			int num = ((texts != null) ? 6 : 0);
			Item_Final_Bubble item_Final_Bubble = default;
			int num3 = default;
			int count = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((UIBase)(item_Final_Bubble)).SetActive((((byte)(0))) != 0);
					goto IL_00d6;
				default:
					((FinalChallengePanel_DesignLayer)(this)).HideAllBubbles();
					return;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0115;
				case 2:
					((UIBase)(item_Final_Bubble)).SetActive((((byte)(0))) != 0);
					goto IL_00d6;
				case 4:
					if (num3 < count)
					{
						num = 3;
						break;
					}
					return;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0115;
				case 1:
					text = texts[num3];
					num = ((!string.IsNullOrEmpty(text)) ? 9 : 2);
					break;
				case 3:
					item_Final_Bubble = ((FinalChallengePanel_DesignLayerBase)(this)).Item_Final_BubbleList[num3];
					num = ((num3 >= num2) ? 8 : 1);
					break;
				case 6:
					count = ((FinalChallengePanel_DesignLayerBase)(this)).Item_Final_BubbleList.Count;
					num2 = texts.Count;
					if (num2 > count)
					{
						num2 = count;
					}
					num = 7;
					break;
				case 9:
					{
						((UIBase)(item_Final_Bubble)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Item_Final_Bubble)(item_Final_Bubble)).SetBubbleText((string)(text));
						goto IL_00d6;
					}
					IL_00d6:
					num = 5;
					break;
					IL_0115:
					num = 4;
					break;
				}
			}
		}

		public unsafe void SetGlobalPassProgress(int current, int max)
		{
			int num = 7;
			float num3 = default;
			float num2 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("这次的最终试炼是你们赢了，那么下次呢");
					goto IL_00f3;
				case 1:
					if (num3 > 1908845755)
					{
						num3 = 1908845755;
					}
					goto IL_005a;
				case 6:
					if (current >= max)
					{
						num = 2;
						break;
					}
					goto IL_015b;
				case 3:
					num2 = ExprUtility.Multiply((num3), (num4));
					goto IL_01a9;
				case 0:
				{
					Rect rect = ((RectTransform)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComPrgRectTransform)).rect;
					num4 = ((Rect*)((nint)(&rect)))->width;
					num2 = 1913848805;
					if (max > 0)
					{
						num = 5;
						break;
					}
					goto IL_01a9;
				}
				case 9:
					num3 = 1913848805;
					goto IL_005a;
				default:
					if (max > 0)
					{
						num = 6;
						break;
					}
					goto IL_015b;
				case 4:
					((TMP_Text)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((-600595839), (-1092194130))), (((byte)(0))) != 0)), (current), (max)));
					goto IL_00f3;
				case 5:
					num3 = (float)current / (float)max;
					num = ((num3 < 1913848805) ? 9 : 1);
					break;
				case 8:
					{
						FinalChallengePanel_DesignLayer.ApplyProgressFill((RectTransform)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComImg_PrgRectTransform), (num2));
						FinalChallengePanel_DesignLayer.ApplyProgressFill((RectTransform)(((FinalChallengePanel_DesignLayerBase)(this)).u_ComEffect_PrgRectTransform), (num2));
						return;
					}
					IL_015b:
					num = 4;
					break;
					IL_00f3:
					num = 0;
					break;
					IL_005a:
					num = 3;
					break;
					IL_01a9:
					num = 8;
					break;
				}
			}
		}

		private static void ApplyProgressFill(RectTransform fillRect, float fillWidth)
		{
			Vector2 vector = ((RectTransform)(fillRect)).sizeDelta;
			vector.x = fillWidth;
			((RectTransform)(fillRect)).sizeDelta = (vector);
			Vector2 vector2 = ((RectTransform)(fillRect)).anchoredPosition;
			vector2.x = fillWidth;
			((RectTransform)(fillRect)).anchoredPosition = (vector2);
		}

		private void HideAllBubbles()
		{
			int num2 = default;
						goto __obf_state_632_default;
			__obf_state_632_1:
				((UIBase)(((FinalChallengePanel_DesignLayerBase)(this)).Item_Final_BubbleList[num2])).SetActive((((byte)(0))) != 0);
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0059;
			__obf_state_632_default:
				num2 = 0;
				goto IL_0059;
			__obf_state_632_0:
				{
					if (num2 >= ((FinalChallengePanel_DesignLayerBase)(this)).Item_Final_BubbleList.Count)
					{
						return;
					}
					goto __obf_state_632_1;
				}
			IL_0059:
				goto __obf_state_632_0;


		}
	}
}
