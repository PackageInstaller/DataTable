namespace VGame.FunctionView
{
	public readonly struct BattleTextValue
	{
		public BattleTextValueKind Kind { get; }

		public decimal Number { get; }

		public string Text { get; }

		public string AutoText { get; }

		public FP? FixedPoint { get; }

		private BattleTextValue(BattleTextValueKind kind, decimal number, string text, string autoText, FP? fixedPoint = null)
		{
			Kind = kind;
			Number = number;
			Text = text;
			AutoText = autoText;
			FixedPoint = fixedPoint;
		}

		public static BattleTextValue FromNumber(decimal value, string autoText = null)
		{
			return new BattleTextValue((BattleTextValueKind)ExprUtility.Xor((-2097817526), (-2097817525)), value, null, autoText);
		}

		public unsafe static BattleTextValue FromFixedPoint(FP value, string autoText = null)
		{
			return new BattleTextValue((BattleTextValueKind)(1), ((FP*)((nint)(&value)))->AsDecimal(), null, autoText, value);
		}

		public static BattleTextValue FromSingle(float value)
		{
			int num = 3;
			double num2 = default;
			FP? fP = default;
			while (true)
			{
				FP? fP2;
				switch (num)
				{
				case 2:
					fP2 = (value);
					goto IL_008f;
				default:
					num2 = value;
					if (num2 > (double)(FP.MinValue))
					{
						num = 1;
						break;
					}
					goto IL_0074;
				case 0:
					fP2 = null;
					goto IL_008f;
				case 1:
					if (!(num2 < (double)(FP.MaxValue)))
					{
						goto IL_0074;
					}
					num = 2;
					break;
				case 4:
					{
						FP? fixedPoint = fP;
						return new BattleTextValue((BattleTextValueKind)(1), (decimal)value, null, null, fixedPoint);
					}
					IL_008f:
					fP = fP2;
					num = 4;
					break;
					IL_0074:
					num = 0;
					break;
				}
			}
		}

		public static BattleTextValue FromText(string value)
		{
			int num = 1;
			int num2 = default;
			decimal num3 = default;
			object text = default;
			while (true)
			{
				int num4;
				decimal num5;
				string text2;
				switch (num)
				{
				case 2:
					num4 = num2;
					num5 = num3;
					text2 = string.Empty;
					goto IL_004a;
				default:
					num4 = 2;
					num5 = 0m;
					text2 = value;
					if (text2 == null)
					{
						text = text2;
						num3 = num5;
						num2 = num4;
						num = 2;
						break;
					}
					goto IL_004a;
				case 0:
					{
						return new BattleTextValue((BattleTextValueKind)num2, num3, (string)text, null);
					}
					IL_004a:
					text = text2;
					num3 = num5;
					num2 = num4;
					num = 0;
					break;
				}
			}
		}
	}
}
