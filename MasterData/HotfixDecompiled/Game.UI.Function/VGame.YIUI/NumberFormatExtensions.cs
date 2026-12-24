namespace VGame.YIUI
{
	public static class NumberFormatExtensions
	{
		private readonly struct NumberUnitDef(long threshold, double divisor, string en, string cn)
		{
			public readonly long Threshold = threshold;

			public readonly double Divisor = divisor;

			public readonly string En = en;

			public readonly string Cn = cn;
		}

		private static readonly NumberUnitDef[] AutoUnits;

		private static readonly NumberUnitDef[] KUnits;

		private static readonly NumberUnitDef[] WUnits;

		public static string ToBigNumber(this int value, ENumberUnit unit = ENumberUnit.Auto, ENumberLang lang = ENumberLang.English)
		{
			return (value).ToBigNumber((ENumberUnit)((int)unit), (ENumberLang)((int)lang));
		}

		public static string ToBigNumber(this long value, ENumberUnit unit = ENumberUnit.Auto, ENumberLang lang = ENumberLang.English)
		{
			int num = 9;
			int num2 = default;
			NumberUnitDef[] array = default;
			long num3 = default;
			long num5 = default;
			int num4 = default;
			object obj3 = default;
			NumberUnitDef numberUnitDef = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				string text2;
				switch (num)
				{
				case 11:
					num = ((num2 >= array.Length) ? 10 : 3);
					break;
				case 5:
					return value.ToString();
				case 8:
					num3 = num5;
					num4 = -1;
					num2 = 0;
					goto IL_0082;
				case 13:
					obj4 = obj3;
					text2 = numberUnitDef.En;
					goto IL_023e;
				case 6:
					obj4 = obj3;
					text2 = numberUnitDef.Cn;
					goto IL_023e;
				case 2:
					if (ExprUtility.Add((num4), (1)) < array.Length)
					{
						num = 12;
						break;
					}
					goto IL_00c6;
				case 10:
					if (num4 < 0)
					{
						num = 5;
						break;
					}
					goto IL_0068;
				default:
					array = NumberFormatExtensions.GetUnits((ENumberUnit)((int)unit));
					num5 = ((value >= 0) ? value : (-value));
					num = 8;
					break;
				case 7:
					num4 += 1;
					goto IL_0068;
				case 0:
				{
					numberUnitDef = array[num4];
					string text = ZString.Format((string)("{0:F1}"), ((double)value / numberUnitDef.Divisor));
					if (lang != (ENumberLang)(1))
					{
						obj3 = text;
						num = 13;
					}
					else
					{
						obj3 = text;
						num = 6;
					}
					break;
				}
				case 3:
					if (num3 >= array[num2].Threshold)
					{
						num4 = num2;
					}
					num = 1;
					break;
				case 12:
					if (ExprUtility.Divide((num3), (array[num4 + (1)].Divisor)) >= -982968870)
					{
						num = 7;
						break;
					}
					goto IL_00c6;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0082;
				case 4:
					{
						return ZString.Concat((string)(obj), (string)(obj2));
					}
					IL_00c6:
					num = 0;
					break;
					IL_0082:
					num = 11;
					break;
					IL_023e:
					obj2 = text2;
					obj = obj4;
					num = 4;
					break;
					IL_0068:
					num = 2;
					break;
				}
			}
		}

		public static string ToCompactBigNumber(this int value, ENumberUnit unit = ENumberUnit.Auto, ENumberLang lang = ENumberLang.English)
		{
			return (value).ToCompactBigNumber((ENumberUnit)((int)unit), (ENumberLang)((int)lang));
		}

		public static string ToCompactBigNumber(this long value, ENumberUnit unit = ENumberUnit.Auto, ENumberLang lang = ENumberLang.English)
		{
			int num = 0;
			long num3 = default;
			NumberUnitDef[] array = default;
			int num5 = default;
			object obj4 = default;
			NumberUnitDef numberUnitDef = default;
			long num6 = default;
			int num4 = default;
			double num2 = default;
			object obj3 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj5;
				string text2;
				switch (num)
				{
				case 2:
					if (!((double)num3 >= array[ExprUtility.Add((num5), (1))].Divisor - array[num5].Divisor / -733227358))
					{
						goto IL_0256;
					}
					num = 9;
					break;
				case 9:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0156;
				case 5:
					obj5 = obj4;
					text2 = numberUnitDef.En;
					goto IL_02b2;
				case 1:
					num3 = num6;
					num5 = -1;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0262;
				case 10:
					if (num5 < 0)
					{
						num = 11;
						break;
					}
					goto IL_0156;
				case 7:
					num4 += 1;
					goto IL_0262;
				case 6:
					if (num3 >= array[num4].Threshold)
					{
						num5 = num4;
					}
					num = 7;
					break;
				case 11:
					return value.ToString();
				case 14:
					numberUnitDef = array[num5];
					num2 = (double)value / numberUnitDef.Divisor;
					obj3 = ((Math.Abs(Math.Round(num2, 1, (MidpointRounding)(1))) < -652000555) ? "{0:F1}" : "{0:F0}");
					num = 4;
					break;
				case 13:
					obj5 = obj4;
					text2 = numberUnitDef.Cn;
					goto IL_02b2;
				default:
					array = NumberFormatExtensions.GetUnits((ENumberUnit)((int)unit));
					num6 = ((value >= 0) ? value : (-value));
					num = 1;
					break;
				case 8:
					num = ((num4 >= array.Length) ? 10 : 6);
					break;
				case 12:
					if (num5 + ExprUtility.Xor((-2097817526), (-2097817525)) < array.Length)
					{
						num = 2;
						break;
					}
					goto IL_0256;
				case 4:
				{
					string text = ZString.Format((string)(obj3), (num2));
					if (lang != (ENumberLang)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						obj4 = text;
						num = 5;
					}
					else
					{
						obj4 = text;
						num = 13;
					}
					break;
				}
				case 3:
					{
						return ZString.Concat((string)(obj), (string)(obj2));
					}
					IL_0156:
					num = 12;
					break;
					IL_0262:
					num = 8;
					break;
					IL_0256:
					num = 14;
					break;
					IL_02b2:
					obj2 = text2;
					obj = obj5;
					num = 3;
					break;
				}
			}
		}

		private static NumberUnitDef[] GetUnits(ENumberUnit unit)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (unit == (ENumberUnit)2)
					{
						return WUnits;
					}
					return AutoUnits;
				}
				if (unit == (ENumberUnit)(1))
				{
					return KUnits;
				}
				num = 0;
			}
		}

		public static PooledStringBuilder ToThousandFloor(this int number, PooledStringBuilder sb)
		{
			return ((PooledStringBuilder)(sb)).Append((string)((number).ToThousandFloorText()));
		}

		public static string ToThousandFloorText(this int number)
		{
			int num = number / (100);
			int num2 = num / ExprUtility.Add((-201418147), (201418157));
			int num3 = num % (10);
			return ZString.Format((string)("{0}.{1}"), (num2), (num3));
		}

		public static PooledStringBuilder ToTenThousandFloor(this int number, PooledStringBuilder sb)
		{
			_ = number / (1000);
			return ((PooledStringBuilder)(sb)).Append((string)(number.ToString()));
		}

		static NumberFormatExtensions()
		{
			NumberUnitDef[] array = new NumberUnitDef[3];
			array[0] = new NumberUnitDef(1000, -1748121018, "K", "千");
			array[1] = new NumberUnitDef(10000, 1813649190, "W", "万");
			array[2] = new NumberUnitDef(100000000, 2011917454, "Y", "亿");
			AutoUnits = array;
			NumberUnitDef[] array2 = new NumberUnitDef[3];
			array2[0] = new NumberUnitDef(ExprUtility.Multiply((654786763), (-1431824712)), -1748121018, "K", "千");
			array2[1] = new NumberUnitDef(1000000, -1279509272, "M", "百万");
			array2[2] = new NumberUnitDef(1000000000, 294116283, "B", "十亿");
			KUnits = array2;
			NumberUnitDef[] array3 = new NumberUnitDef[2];
			array3[0] = new NumberUnitDef(1000, 1813649190, "W", "万");
			array3[1] = new NumberUnitDef(100000000, 2011917454, "Y", "亿");
			WUnits = array3;
		}
	}
}
