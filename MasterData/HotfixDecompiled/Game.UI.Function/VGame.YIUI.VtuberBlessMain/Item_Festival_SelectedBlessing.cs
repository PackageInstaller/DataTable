namespace VGame.YIUI.VtuberBlessMain
{
	public sealed class Item_Festival_SelectedBlessing : Item_Festival_SelectedBlessingBase
	{
		private long itemKey;

		private bool contentHeightChanged;

		private bool layoutInitialized;

		private bool topStateChanged;

		private bool topStateInitialized;

		private bool isTop;

		private FestivalBlessContentFit contentFit;

		protected override void Initialize()
		{
			contentFit = new FestivalBlessContentFit(OwnerGameObject, OwnerRectTransform, ((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_BlessingContent_ExpandTextMeshProUGUI, ((Item_Festival_SelectedBlessingBase)(this)).u_ComNodeVerticalLayoutGroup, ((Item_Festival_SelectedBlessingBase)(this)).u_ComBtn_ExpandRectTransform, ((Item_Festival_SelectedBlessingBase)(this)).u_ComItem_Festival_SelectedBlessingFestivalBlessItemWidthWatcher, SetContentHeight, RebuildContentLayout);
			((TMP_Text)(((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_BlessingContent_ExpandTextMeshProUGUI)).AddListenClickLinkPart((Action<int>)(new Action<int>(OnClickFoldIcon)), (-1719887780));
		}

		public void SetData(ZoneActVtuberBlessItem data, int index, VerticalLayoutGroup listLayout)
		{
			int num = 4;
			bool flag = default;
			Item_Festival_SelectedBlessing item_Festival_SelectedBlessing3 = default;
			Item_Festival_SelectedBlessing item_Festival_SelectedBlessing = default;
			int num3 = default;
			while (true)
			{
				Item_Festival_SelectedBlessing item_Festival_SelectedBlessing2;
				int num4;
				switch (num)
				{
				default:
					flag = index == 0;
					if (topStateInitialized)
					{
						item_Festival_SelectedBlessing3 = this;
						num = 1;
					}
					else
					{
						item_Festival_SelectedBlessing3 = this;
						num = 8;
					}
					break;
				case 1:
					item_Festival_SelectedBlessing2 = item_Festival_SelectedBlessing3;
					num4 = ((((isTop == flag) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0164;
				case 5:
					((Item_Festival_SelectedBlessingBase)(this)).ApplyStateIsTop((Item_Festival_SelectedBlessingBase.EIsTop)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a0;
				case 3:
					if (isTop)
					{
						num = 7;
						break;
					}
					goto IL_00dd;
				case 8:
					item_Festival_SelectedBlessing2 = item_Festival_SelectedBlessing3;
					num4 = 1;
					goto IL_0164;
				case 2:
					if (topStateChanged)
					{
						num = 5;
						break;
					}
					goto IL_00a0;
				case 7:
					((Item_Festival_SelectedBlessingBase)(this)).ApplyStateIsTop((Item_Festival_SelectedBlessingBase.EIsTop)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_00a0;
				case 6:
					item_Festival_SelectedBlessing.topStateChanged = (byte)num3 != 0;
					topStateInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					isTop = flag;
					if (topStateChanged)
					{
						num = 3;
						break;
					}
					goto IL_00dd;
				case 0:
					{
						((TMP_Text)(((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)("TOP." + (index + ExprUtility.Xor((-2097817526), (-2097817525))));
						itemKey = FestivalBlessContentHelper.GetItemKey((((ZoneActVtuberBlessItem)(data)).UniqueId), (index));
						((Item_Festival_ClickLikeBtn)(((Item_Festival_SelectedBlessingBase)(this)).u_UIItem_Festival_ClickLikeBtn)).SetLikeData((((ZoneActVtuberBlessItem)(data)).UniqueId), (Action<int>)(new Action<int>(PlayLikeCombo)));
						((FestivalBlessContentFit)(contentFit)).Refresh((VerticalLayoutGroup)(listLayout), (itemKey), (string)(((ZoneActVtuberBlessItem)(data)).Text));
						float num2 = (float)((ZoneActVtuberBlessItem)(data)).Permillage / -649406715;
						((TMP_Text)(((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI)).text = (string)(num2.ToString("0.#"));
						return;
					}
					IL_0164:
					num3 = num4;
					item_Festival_SelectedBlessing = item_Festival_SelectedBlessing2;
					num = 6;
					break;
					IL_00dd:
					num = 2;
					break;
					IL_00a0:
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventClickExpandBtnAction()
		{
			Log.LogInfo((string)("[VtuberBless] 精选祝福点击展开"));
			FestivalBlessContentHelper.SetExpanded((itemKey), (((byte)(1))) != 0);
			((FestivalBlessContentFit)(contentFit)).ShowExpand();
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_SelectedBlessing_Expand"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
		}

		private void OnClickFoldIcon(int linkId)
		{
			Log.LogInfo((string)("[VtuberBless] 精选祝福点击收起"));
			FestivalBlessContentHelper.SetExpanded((itemKey), (((byte)(0))) != 0);
			((FestivalBlessContentFit)(contentFit)).ShowFold();
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_SelectedBlessing_Fold"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (1913848805)))).Coroutine();
		}

		private void PlayLikeCombo(int addValue)
		{
			((TMP_Text)(((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("+" + addValue);
			((ETTask)(((UIBase)(this)).PlayAnimation((string)("UI_Item_Festival_SelectedBlessing_LikeCombo"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (1913848805)))).Coroutine();
		}

		private void SetContentHeight(float height)
		{
			int num = 2;
			int num3 = default;
			LayoutElement layoutElement = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					bool flag = (byte)num3 != 0;
					contentHeightChanged = (byte)ExprUtility.Or((((layoutInitialized ? 1 : 0) == 0) ? 1 : 0), (flag ? 1 : 0)) != 0;
					if (!flag)
					{
						return;
					}
					num = 1;
					break;
				}
				default:
					layoutElement = ((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_BlessingContent_ExpandLayoutElement;
					if (!((LayoutElement)(layoutElement)).ignoreLayout)
					{
						num = 3;
						break;
					}
					goto IL_00da;
				case 5:
					num2 = 1;
					goto IL_00f0;
				case 4:
					num2 = (((Mathf.Approximately((((LayoutElement)(layoutElement)).preferredHeight), (height)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00f0;
				case 3:
					if (Mathf.Approximately((((LayoutElement)(layoutElement)).minHeight), (height)))
					{
						num = 4;
						break;
					}
					goto IL_00da;
				case 1:
					{
						((LayoutElement)(layoutElement)).ignoreLayout = (((byte)(0))) != 0;
						((LayoutElement)(layoutElement)).minHeight = (height);
						((LayoutElement)(layoutElement)).preferredHeight = (height);
						return;
					}
					IL_00da:
					num = 5;
					break;
					IL_00f0:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		private void RebuildContentLayout()
		{
						goto __obf_state_155_default;
			__obf_state_155_default:
				if (!contentHeightChanged)
				{
					goto __obf_state_155_2;
				}
				goto IL_0023;
			__obf_state_155_2:
				if (!topStateChanged)
				{
					return;
				}
				goto IL_0023;
			__obf_state_155_0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					layoutInitialized = (byte)(1) != 0;
					contentHeightChanged = (byte)(0) != 0;
					topStateChanged = (byte)(0) != 0;
					return;
				}
			IL_0023:
				goto __obf_state_155_0;


		}
	}
}
