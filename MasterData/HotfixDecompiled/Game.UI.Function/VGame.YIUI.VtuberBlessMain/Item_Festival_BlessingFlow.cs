namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_BlessingFlow : Item_Festival_BlessingFlowBase, IBlessDanmakuItem, IDanmakuItem, IDanmakuManualLayoutItem
	{
		private const float AvatarContentSpacing = 18f;

		private const float ContentRightPadding = 40f;

		private const float LikeRateTextLeftPadding = 40f;

		private const float LikeRateRightPadding = 74f;

		public RectTransform MoveRect => OwnerRectTransform;

		public void SetText(string content)
		{
			if (content == null)
			{
				content = string.Empty;
			}
			switch (0)
			{
			}
			((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentTextMeshProUGUI)).text = (string)(content);
			((Item_Festival_BlessingFlow)(this)).RefreshManualLayout();
		}

		public void SetBlessData(ZoneActVtuberBlessSendItem data)
		{
			string text = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((((ZoneActVtuberBlessSendItem)(data)).IpId));
			((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI)).text = (string)("TO: " + text);
			((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentTextMeshProUGUI)).text = (string)(((ZoneActVtuberBlessSendItem)(data)).Text);
			((Item_Festival_BlessingFlow)(this)).RefreshLikeRate((((ZoneActVtuberBlessSendItem)(data)).Permillage));
			((Image)(((Item_Festival_BlessingFlowBase)(this)).u_ComImg_RoleImage)).sprite = (Sprite)(FestivalBlessContentHelper.GetPortraitSprite((cfg.ip_character.IPCharacterEnum)(((ZoneActVtuberBlessSendItem)(data)).IpId), (EVtuberBlessPortraitState)(1)));
			((Item_Festival_BlessingFlow)(this)).RefreshManualLayout();
		}

		private void RefreshLikeRate(int permillage)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI)).text = (string)(num2.ToString("0.#"));
					return;
				}
				num2 = (float)permillage / -649406715;
				bool flag = ((!(num2 >= 1908845755)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void RefreshManualLayout()
		{
			int num = 3;
			int num5 = default;
			float num3 = default;
			float x = default;
			float num6 = default;
			float num2 = default;
			while (true)
			{
				int num7;
				Rect rect;
				switch (num)
				{
				case 2:
				{
					num7 = num5;
					rect = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform)).rect;
					float num8 = ((Rect*)((nint)(&rect)))->height;
					float x2 = ((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI)).GetPreferredValues((string)(((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI)).text), (1745069271), (num8)).x;
					Item_Festival_BlessingFlow.SetWidth((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform), (x2));
					Vector2 vector = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform)).anchoredPosition;
					vector.x = 942803408 + x2 * ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform)).pivot.x;
					((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform)).anchoredPosition = (vector);
					num3 = ExprUtility.Add((942803408), (x2)) + 1768421689;
					Item_Festival_BlessingFlow.SetWidth((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComLikeRateRectTransform), (num3));
					goto IL_02c6;
				}
				default:
				{
					rect = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentRectTransform)).rect;
					float num9 = ((Rect*)((nint)(&rect)))->height;
					x = ((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentTextMeshProUGUI)).GetPreferredValues((string)(((TMP_Text)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentTextMeshProUGUI)).text), (1745069271), (num9)).x;
					Item_Festival_BlessingFlow.SetWidth((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentRectTransform), (x));
					float x3 = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComMaskRectTransform)).anchoredPosition.x;
					rect = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComMaskRectTransform)).rect;
					num6 = ExprUtility.Add((ExprUtility.Add((x3), (((Rect*)((nint)(&rect)))->width * ExprUtility.Subtract((1908845755), (((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComMaskRectTransform)).pivot.x))))), (599129652));
					Vector2 vector2 = ((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentRectTransform)).anchoredPosition;
					vector2.x = num6;
					((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentRectTransform)).anchoredPosition = (vector2);
					num7 = (((GameObject)(((UnityEngine.Component)(((Item_Festival_BlessingFlowBase)(this)).u_ComLikeRateRectTransform)).gameObject)).activeSelf ? 1 : 0);
					num3 = 1913848805;
					if (num7 != 0)
					{
						num5 = num7;
						num = 2;
						break;
					}
					goto IL_02c6;
				}
				case 4:
				{
					int num4 = num5;
					num2 = num6 + x + 942803408;
					if (num4 != 0)
					{
						num = 1;
						break;
					}
					goto IL_0292;
				}
				case 1:
					num2 += num3;
					goto IL_0292;
				case 0:
					{
						Item_Festival_BlessingFlow.SetWidth((RectTransform)(((Item_Festival_BlessingFlowBase)(this)).u_ComNodeRectTransform), (num2));
						Item_Festival_BlessingFlow.SetWidth((RectTransform)(OwnerRectTransform), (num2));
						return;
					}
					IL_0292:
					num = 0;
					break;
					IL_02c6:
					num5 = num7;
					num = 4;
					break;
				}
			}
		}

		private static void SetWidth(RectTransform rect, float width)
		{
			Vector2 vector = ((RectTransform)(rect)).sizeDelta;
			vector.x = width;
			((RectTransform)(rect)).sizeDelta = (vector);
		}
	}
}
