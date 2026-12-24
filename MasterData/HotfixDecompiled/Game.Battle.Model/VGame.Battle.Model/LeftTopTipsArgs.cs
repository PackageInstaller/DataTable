namespace VGame.Battle.Model
{
	public struct LeftTopTipsArgs
	{
		public const cfg.common.ETextStyle AutoTextStyle = (cfg.common.ETextStyle)(-1);

		public string Tips;

		public ELeftTopTips ETips;

		public ELeftTopTipsIcon EIcon;

		public string IconPath;

		public ELeftTopTipsStatus ELeftTopTipsStatus;

		public int Duration;

		public int SoundID;

		public int CurProgress;

		public int MaxProgress;

		public int IconScale;

		public ELeftTopTipsRightTopIcon EFrontIcon;

		public TipsWildcardContext WildcardCtx;

		public bool HasWildcardCtx;

		public cfg.common.ETextStyle TextStyle;

		public bool ReplaceDefault;

		public LeftTopTipsArgs(string tips, ELeftTopTips eTips = ELeftTopTips.IconTextTips, ELeftTopTipsIcon eIcon = ELeftTopTipsIcon.CheckMark, string iconPath = null, ELeftTopTipsStatus eLeftTopTipsStatus = ELeftTopTipsStatus.Normal, int duration = 3000, int soundID = 0, int curProgress = 0, int maxProgress = 0, int iconScale = 1000, ELeftTopTipsRightTopIcon eFrontIcon = ELeftTopTipsRightTopIcon.None, cfg.common.ETextStyle textStyle = (cfg.common.ETextStyle)(-1), bool replaceDefault = false)
		{
			int num = 2;
			ref LeftTopTipsArgs reference3 = default;
			int num3 = default;
			ref LeftTopTipsArgs reference = default;
			object tips2 = default;
			while (true)
			{
				ref LeftTopTipsArgs reference2;
				string text;
				int num2;
				switch (num)
				{
				case 3:
					ETips = eTips;
					EIcon = eIcon;
					IconPath = iconPath;
					ELeftTopTipsStatus = eLeftTopTipsStatus;
					Duration = duration;
					SoundID = soundID;
					CurProgress = curProgress;
					MaxProgress = maxProgress;
					IconScale = iconScale;
					EFrontIcon = eFrontIcon;
					WildcardCtx = default;
					HasWildcardCtx = (byte)(0) != 0;
					TextStyle = textStyle;
					ReplaceDefault = replaceDefault;
					if (string.IsNullOrEmpty(tips))
					{
						reference3 = ref this;
						num = 6;
					}
					else
					{
						reference3 = ref this;
						num = 7;
					}
					break;
				default:
					if (textStyle == (cfg.common.ETextStyle)-1)
					{
						num = 5;
						break;
					}
					goto IL_0108;
				case 7:
					reference2 = ref reference3;
					text = ((string)(tips)).ToStyle((cfg.common.ETextStyle)((int)TextStyle), ((ReplaceDefault ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0170;
				case 5:
					if (eLeftTopTipsStatus != (ELeftTopTipsStatus)(1))
					{
						num2 = 2;
						goto IL_014c;
					}
					num = 1;
					break;
				case 0:
					textStyle = (cfg.common.ETextStyle)num3;
					goto IL_0108;
				case 6:
					reference2 = ref reference3;
					text = string.Empty;
					goto IL_0170;
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014c;
				case 4:
					{
						reference.Tips = (string)tips2;
						return;
					}
					IL_014c:
					num3 = num2;
					num = 0;
					break;
					IL_0108:
					num = 3;
					break;
					IL_0170:
					tips2 = text;
					reference = ref reference2;
					num = 4;
					break;
				}
			}
		}

		public LeftTopTipsArgs WithWildcardCtx(TipsWildcardContext ctx)
		{
			WildcardCtx = ctx;
			HasWildcardCtx = (byte)(1) != 0;
			return this;
		}
	}
}
