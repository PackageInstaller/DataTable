namespace VGame.YIUI.Common
{
	public sealed class Item_Info_Content : Item_Info_ContentBase, IUIBasePoolable
	{
		private Color? _defaultLineColor;

		private float _initialWidth;

		protected unsafe override void Initialize()
		{
			Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
			_initialWidth = ((Rect*)((nint)(&rect)))->width;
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

		public void SetWidthOverride(float width)
		{
			((RectTransform)(OwnerRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (width));
		}

		void IUIBasePoolable.OnRelease()
		{
			((RectTransform)(OwnerRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (_initialWidth));
		}

		public void SetData(string title, string content, ETextStyle textStyle = ETextStyle.BlackNotInBattle, Color? lineColor = null)
		{
			int num = 6;
			Color? color2 = default;
			Image image2 = default;
			Image image3 = default;
			Color color3 = default;
			while (true)
			{
				Image image;
				Color color;
				switch (num)
				{
				case 1:
				{
					Image image4 = ((Item_Info_ContentBase)(this)).u_ComImg_LineImage;
					color2 = lineColor;
					if (!color2.HasValue)
					{
						image2 = image4;
						num = 8;
					}
					else
					{
						image2 = image4;
						num = 5;
					}
					break;
				}
				case 2:
				{
					Color valueOrDefault = ((Graphic)(((Item_Info_ContentBase)(this)).u_ComImg_LineImage)).color;
					_defaultLineColor = valueOrDefault;
					goto IL_00fa;
				}
				case 0:
					((Graphic)(image3)).color = (color3);
					goto IL_0095;
				case 3:
					if (_defaultLineColor.HasValue)
					{
						num = 1;
						break;
					}
					goto IL_0095;
				case 5:
					image = image2;
					color = color2.GetValueOrDefault();
					goto IL_014e;
				default:
					if (lineColor.HasValue)
					{
						num = 4;
						break;
					}
					goto IL_00fa;
				case 8:
					image = image2;
					color = _defaultLineColor.Value;
					goto IL_014e;
				case 4:
				{
					Color valueOrDefault = _defaultLineColor.GetValueOrDefault();
					if (!_defaultLineColor.HasValue)
					{
						num = 2;
						break;
					}
					goto IL_00fa;
				}
				case 7:
					{
						((GameObject)(((UnityEngine.Component)(((Item_Info_ContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).gameObject)).SetActive(((((string.IsNullOrEmpty(title) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(((Item_Info_ContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)textStyle), (string)(Lang.ConvertPAndHTags((string)(title))), (((byte)(1))) != 0);
						((TMP_Text)(((Item_Info_ContentBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)textStyle), (string)(Lang.ConvertPAndHTags((string)(content))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00fa:
					num = 3;
					break;
					IL_014e:
					color3 = color;
					image3 = image;
					num = 0;
					break;
					IL_0095:
					if (title == null)
					{
						title = string.Empty;
					}
					if (content == null)
					{
						content = string.Empty;
					}
					num = 7;
					break;
				}
			}
		}
	}
}
