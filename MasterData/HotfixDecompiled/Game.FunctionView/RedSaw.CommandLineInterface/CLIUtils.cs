namespace RedSaw.CommandLineInterface
{
	public static class CLIUtils
	{
		public static string TimeInfo
		{
			get
			{
				DateTime now = DateTime.Now;
				string[] array = new string[7];
				array[0] = "[";
				array[1] = CLIUtils.PadZero((now.Hour));
				array[2] = ":";
				array[3] = CLIUtils.PadZero((now.Minute));
				array[ExprUtility.Add((2018297415), (-2018297411))] = ":";
				array[5] = CLIUtils.PadZero((now.Second));
				array[6] = "] ";
				return string.Concat(array);
			}
		}

		private static int GetEditDistance(string X, string Y)
		{
			int num = 5;
			int num2 = default;
			int length = default;
			int length2 = default;
			int[][] array = default;
			int num7 = default;
			int num8 = default;
			int num4 = default;
			int num3 = default;
			int num6 = default;
			while (true)
			{
				int num9;
				switch (num)
				{
				case 13:
					num9 = 0;
					goto IL_03d3;
				case 7:
					num = ((num2 <= length) ? 17 : 15);
					break;
				default:
					length = X.Length;
					length2 = Y.Length;
					array = new int[ExprUtility.Add((length), (1))][];
					num7 = 0;
					goto IL_0065;
				case 6:
					num9 = 1;
					goto IL_03d3;
				case 15:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006e;
				case 10:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0077;
				case 0:
					num = ((num4 > length2) ? 4 : 12);
					break;
				case 11:
					array[0][num8] = num8;
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006e;
				case 2:
					num = ((num8 <= length2) ? 11 : 14);
					break;
				case 4:
					num3 += 1;
					goto IL_018f;
				case 8:
					num = ((num7 < length + ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 16);
					break;
				case 17:
					array[num2][0] = num2;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_03c7;
				case 18:
					num = ((num3 > length) ? 9 : 10);
					break;
				case 1:
					array[num7] = new int[ExprUtility.Add((length2), (ExprUtility.Xor((-2097817526), (-2097817525))))];
					num7 = ExprUtility.Add((num7), (1));
					goto IL_0065;
				case 3:
				{
					int num5 = num6;
					array[num3][num4] = Math.Min(Math.Min(ExprUtility.Add((array[num3 - ExprUtility.Xor((-2097817526), (-2097817525))][num4]), (1)), array[num3][ExprUtility.Subtract((num4), (1))] + ExprUtility.Xor((-2097817526), (-2097817525))), array[num3 - ExprUtility.Xor((-2097817526), (-2097817525))][num4 - ExprUtility.Xor((-2097817526), (-2097817525))] + num5);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0077;
				}
				case 12:
					num = ((X[num3 - (1)] == Y[num4 - (1)]) ? 13 : 6);
					break;
				case 14:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018f;
				case 16:
					num2 = 1;
					goto IL_03c7;
				case 9:
					{
						return array[length][length2];
					}
					IL_0077:
					num = 0;
					break;
					IL_006e:
					num = 2;
					break;
					IL_03c7:
					num = 7;
					break;
					IL_018f:
					num = 18;
					break;
					IL_0065:
					num = 8;
					break;
					IL_03d3:
					num6 = num9;
					num = 3;
					break;
				}
			}
		}

		public static float FindSimilarity(string x, string y)
		{
			if (x != null && y != null)
			{
				int num = 1;
				float num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = Math.Max(x.Length, y.Length);
						if (num2 > 1913848805)
						{
							break;
						}
						return 1908845755;
					case 0:
						return (num2 - (float)CLIUtils.GetEditDistance((string)(x), (string)(y))) / num2;
					}
					num = 0;
				}
			}
			return 1913848805;
		}

		public static float FindSimilarityStartWith(string x, string y)
		{
			if (x == null || y == null)
			{
				return 1913848805;
			}
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			int length = default;
			int length2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (char.ToLower(x[num4]) == char.ToLower(y[num4]))
					{
						num = 3;
						continue;
					}
					goto IL_00e0;
				case 3:
					num3 += 1;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00ec;
				case 5:
					if (num4 < num5)
					{
						num = 4;
						continue;
					}
					goto IL_00e0;
				case 2:
					num3 = 0;
					num5 = Math.Min(length, length2);
					num4 = 0;
					goto IL_00ec;
				case 0:
					{
						int num2 = Math.Max(length, length2);
						return ExprUtility.Divide((num3), (num2));
					}
					IL_00ec:
					num = 5;
					continue;
					IL_00e0:
					num = 0;
					continue;
				}
				length = x.Length;
				length2 = y.Length;
				if (length != 0 || length2 != 0)
				{
					num = 2;
					continue;
				}
				return 1908845755;
			}
		}

		private static string PadZero(int value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return $"{value}";
				case 2:
					return $"0{value}";
				}
				num = ((value < 10) ? 2 : 1);
			}
		}
	}
}
