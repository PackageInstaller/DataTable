namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_DailyBlessing : Item_Festival_DailyBlessingBase
	{
		private long itemKey;

		private bool contentHeightChanged;

		private bool layoutInitialized;

		private FestivalBlessContentFit contentFit;

		protected override void Initialize()
		{
			contentFit = new FestivalBlessContentFit(OwnerGameObject, OwnerRectTransform, ((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldTextMeshProUGUI, ((Item_Festival_DailyBlessingBase)(this)).u_ComNodeVerticalLayoutGroup, ((Item_Festival_DailyBlessingBase)(this)).u_ComBtn_ExpandRectTransform, ((Item_Festival_DailyBlessingBase)(this)).u_ComItem_Festival_DailyBlessingFestivalBlessItemWidthWatcher, SetContentHeight, RebuildContentLayout);
			((TMP_Text)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldTextMeshProUGUI)).AddListenClickLinkPart((Action<int>)(new Action<int>(OnClickFoldIcon)), (-1719887780));
		}

		public void SetData(ZoneActVtuberBlessItem data, int index, VerticalLayoutGroup listLayout)
		{
			itemKey = FestivalBlessContentHelper.GetItemKey((((ZoneActVtuberBlessItem)(data)).UniqueId), (index));
			((Item_Festival_ClickLikeBtn)(((Item_Festival_DailyBlessingBase)(this)).u_UIItem_Festival_ClickLikeBtn)).SetLikeData((((ZoneActVtuberBlessItem)(data)).UniqueId), (Action<int>)(new Action<int>(PlayLikeCombo)));
			((FestivalBlessContentFit)(contentFit)).Refresh((VerticalLayoutGroup)(listLayout), (itemKey), (string)(((ZoneActVtuberBlessItem)(data)).Text));
		}

		protected override void OnEventClickExpandBtnAction()
		{
			Log.LogInfo((string)("[VtuberBless] 每日祝福点击展开"));
			FestivalBlessContentHelper.SetExpanded((itemKey), (((byte)(1))) != 0);
			((FestivalBlessContentFit)(contentFit)).ShowExpand();
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_DailyBlessing_Expand"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).Coroutine();
		}

		private void OnClickFoldIcon(int linkId)
		{
			Log.LogInfo((string)("[VtuberBless] 每日祝福点击收起"));
			FestivalBlessContentHelper.SetExpanded((itemKey), (((byte)(0))) != 0);
			((FestivalBlessContentFit)(contentFit)).ShowFold();
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_DailyBlessing_Fold"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
		}

		private void PlayLikeCombo(int addValue)
		{
			((TMP_Text)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("+" + addValue);
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_DailyBlessing_LikeCombo"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
		}

		private void SetContentHeight(float height)
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (!((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).ignoreLayout)
					{
						num = 3;
						break;
					}
					goto IL_00f3;
				case 3:
					if (Mathf.Approximately((((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).minHeight), (height)))
					{
						num = 1;
						break;
					}
					goto IL_00f3;
				case 4:
				{
					bool flag = (byte)num3 != 0;
					contentHeightChanged = (byte)ExprUtility.Or((((layoutInitialized ? 1 : 0) == 0) ? 1 : 0), (flag ? 1 : 0)) != 0;
					if (!flag)
					{
						return;
					}
					num = 5;
					break;
				}
				case 1:
					num2 = (((Mathf.Approximately((((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).preferredHeight), (height)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00ff;
				case 2:
					num2 = 1;
					goto IL_00ff;
				case 5:
					{
						((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).ignoreLayout = (((byte)(0))) != 0;
						((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).minHeight = (height);
						((LayoutElement)(((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement)).preferredHeight = (height);
						return;
					}
					IL_00ff:
					num3 = num2;
					num = 4;
					break;
					IL_00f3:
					num = 2;
					break;
				}
			}
		}

		private void RebuildContentLayout()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!contentHeightChanged)
					{
						return;
					}
					break;
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					layoutInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					contentHeightChanged = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}
	}
}
