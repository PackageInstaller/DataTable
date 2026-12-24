namespace VGame.YIUI.DormStory
{
	public sealed class PopUpInfoView : PopUpInfoViewBase
	{
		private static readonly List<string> EmptyDescList = new List<string>();

		private readonly List<string> _descList = new List<string>(ExprUtility.Xor((-2097817526), (-2097817525)));

		private YIUILoopScroll<string, PlotSummaryItem> _textLoopScroll;

		private YIUILoopScroll<string, PlotSummaryItem> _pictureLoopScroll;

		protected override void Initialize()
		{
			_textLoopScroll = new YIUILoopScroll<string, PlotSummaryItem>(((PopUpInfoViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, RenderPlotSummary);
			_pictureLoopScroll = new YIUILoopScroll<string, PlotSummaryItem>(((PopUpInfoViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1, RenderPlotSummary);
			((GameObject)(((UnityEngine.Component)(((PopUpInfoViewBase)(this)).u_ComImg_GradientRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void SetData(PopUpInfoViewType mode, string icon, string description)
		{
			int num = 0;
			List<string> list2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					_descList.Add(description);
					goto IL_0145;
				case 1:
					if (!string.IsNullOrEmpty(icon))
					{
						num = 4;
						break;
					}
					goto IL_013a;
				case 5:
					list2 = ((_descList.Count <= 0) ? EmptyDescList : _descList);
					num = 2;
					break;
				case 3:
					((YIUILoopScroll<string, PlotSummaryItem>)(_pictureLoopScroll)).SetDataRefresh((IList<string>)(list));
					PopUpInfoView.RefreshGradientVisibility((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((PopUpInfoViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1), (RectTransform)(((PopUpInfoViewBase)(this)).u_ComContentRectTransform_1), (RectTransform)(((PopUpInfoViewBase)(this)).u_ComImg_GradientRectTransform));
					return;
				case 2:
					list = list2;
					num = ((mode == PopUpInfoViewType.Picture) ? 1 : 6);
					break;
				case 4:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((PopUpInfoViewBase)(this)).u_ComImg_PictureImage), (string)(icon), (string)("PopUpInfoView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_013a;
				default:
					((UIStateBinder)(((PopUpInfoViewBase)(this)).u_ComState)).ApplyState(((int)mode));
					_descList.Clear();
					if (!string.IsNullOrEmpty(description))
					{
						num = 7;
						break;
					}
					goto IL_0145;
				case 6:
					{
						((YIUILoopScroll<string, PlotSummaryItem>)(_textLoopScroll)).SetDataRefresh((IList<string>)(list));
						((GameObject)(((UnityEngine.Component)(((PopUpInfoViewBase)(this)).u_ComImg_GradientRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0145:
					num = 5;
					break;
					IL_013a:
					num = 3;
					break;
				}
			}
		}

		private static void RenderPlotSummary(int index, string text, PlotSummaryItem item, bool select)
		{
			((PlotSummaryItem)(item)).SetText((string)(text));
		}

		private unsafe static void RefreshGradientVisibility(UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect scroll, RectTransform content, RectTransform gradient)
		{
			int num = 5;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(content));
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).viewport;
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 4:
					if ((UnityEngine.Object)(gradient) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!(UnityEngine.Object)(scroll) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (!(UnityEngine.Object)(content) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(gradient)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
				{
					GameObject gameObject = ((UnityEngine.Component)(gradient)).gameObject;
					Rect rect = ((RectTransform)(content)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(rectTransform)).rect;
					((GameObject)(gameObject)).SetActive((((num2 > ((Rect*)((nint)(&rect)))->height) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}
	}
}
