namespace VGame.YIUI.Common
{
	public sealed class Item_Common_Rating : Item_Common_RatingBase
	{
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

		public unsafe void SetData(int ratingStyleID)
		{
			int num = 1;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			Color color2 = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.LogError((string)("[Item_Common_Rating] SetData: ratingStyleID is not defined {0}"), (ratingStyleID));
					return;
				case 3:
					((TMP_Text)(((Item_Common_RatingBase)(this)).u_ComTxt_RatingTextMeshProUGUI)).text = (string)(Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName), (((byte)(0))) != 0));
					return;
				case 4:
					cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)(ratingStyleID));
					if (cCultivationRatingStyle != null)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					((Graphic)(((Item_Common_RatingBase)(this)).u_ComTxt_RatingTextMeshProUGUI)).color = (color2);
					goto IL_007c;
				default:
					num = (Enum.IsDefined(typeof(cfg.Cultivation.EMemoryCardGradeType), ratingStyleID) ? 4 : 6);
					break;
				case 0:
					if (((Item_Common_Rating)(this)).TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color2))
					{
						num = 5;
						break;
					}
					goto IL_007c;
				case 7:
					if (((Item_Common_Rating)(this)).TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color))
					{
						num = 2;
						break;
					}
					goto IL_0084;
				case 2:
					{
						((Graphic)(((Item_Common_RatingBase)(this)).u_ComBg_RatingProceduralImage)).color = (color);
						goto IL_0084;
					}
					IL_007c:
					num = 3;
					break;
					IL_0084:
					num = 0;
					break;
				}
			}
		}

		private unsafe bool TryParseColor(string hex, out Color color)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					color = Color.white;
					num = ((!string.IsNullOrEmpty(hex)) ? 0 : 3);
					break;
				case 2:
					hex = "#" + hex;
					goto IL_007f;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (!hex.StartsWith("#"))
					{
						num = 2;
						break;
					}
					goto IL_007f;
				case 1:
					{
						return UnityEngine.ColorUtility.TryParseHtmlString((string)(hex), out color);
					}
					IL_007f:
					num = 1;
					break;
				}
			}
		}
	}
}
