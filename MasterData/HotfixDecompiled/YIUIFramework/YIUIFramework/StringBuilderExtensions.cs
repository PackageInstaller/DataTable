namespace YIUIFramework
{
	public static class StringBuilderExtensions
	{
		private static readonly char[] Digits = new char[16]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};

		private static readonly uint DefaultDecimalPlaces = 5u;

		private static readonly char DefaultPadChar = '0';

		[IDTag(0)]
		public static StringBuilder Concat(this StringBuilder builder, uint uintVal, uint padAmount, char padChar, uint baseVal)
		{
			if (WrappersManagerImpl.IsPatched(2383))
			{
				return WrappersManagerImpl.GetPatch(2383).__Gen_Wrap_431(builder, uintVal, padAmount, padChar, baseVal);
			}
			uint num = 0u;
			uint num2 = uintVal;
			do
			{
				num2 /= baseVal;
				num++;
			}
			while (num2 != 0);
			builder.Append(padChar, (int)Mathf.Max(padAmount, num));
			int num3 = builder.Length;
			while (num != 0)
			{
				num3--;
				builder[num3] = Digits[uintVal % baseVal];
				uintVal /= baseVal;
				num--;
			}
			return builder;
		}

		[IDTag(1)]
		public static StringBuilder Concat(this StringBuilder builder, uint uintVal)
		{
			if (WrappersManagerImpl.IsPatched(2384))
			{
				return WrappersManagerImpl.GetPatch(2384).__Gen_Wrap_432(builder, uintVal);
			}
			builder.Concat(uintVal, 0u, DefaultPadChar, 10u);
			return builder;
		}

		[IDTag(2)]
		public static StringBuilder Concat(this StringBuilder builder, uint uintVal, uint padAmount)
		{
			if (WrappersManagerImpl.IsPatched(2385))
			{
				return WrappersManagerImpl.GetPatch(2385).__Gen_Wrap_433(builder, uintVal, padAmount);
			}
			builder.Concat(uintVal, padAmount, DefaultPadChar, 10u);
			return builder;
		}

		[IDTag(3)]
		public static StringBuilder Concat(this StringBuilder builder, uint uintVal, uint padAmount, char padChar)
		{
			if (WrappersManagerImpl.IsPatched(2386))
			{
				return WrappersManagerImpl.GetPatch(2386).__Gen_Wrap_434(builder, uintVal, padAmount, padChar);
			}
			builder.Concat(uintVal, padAmount, padChar, 10u);
			return builder;
		}

		[IDTag(4)]
		public static StringBuilder Concat(this StringBuilder builder, int intVal, uint padAmount, char padChar, uint baseVal)
		{
			if (WrappersManagerImpl.IsPatched(2387))
			{
				return WrappersManagerImpl.GetPatch(2387).__Gen_Wrap_435(builder, intVal, padAmount, padChar, baseVal);
			}
			if (intVal < 0)
			{
				builder.Append('-');
				uint uintVal = (uint)(-1 - intVal + 1);
				builder.Concat(uintVal, padAmount, padChar, baseVal);
			}
			else
			{
				builder.Concat((uint)intVal, padAmount, padChar, baseVal);
			}
			return builder;
		}

		[IDTag(5)]
		public static StringBuilder Concat(this StringBuilder builder, int intVal)
		{
			if (WrappersManagerImpl.IsPatched(2388))
			{
				return WrappersManagerImpl.GetPatch(2388).__Gen_Wrap_436(builder, intVal);
			}
			builder.Concat(intVal, 0u, DefaultPadChar, 10u);
			return builder;
		}

		[IDTag(6)]
		public static StringBuilder Concat(this StringBuilder builder, int intVal, uint padAmount)
		{
			if (WrappersManagerImpl.IsPatched(2389))
			{
				return WrappersManagerImpl.GetPatch(2389).__Gen_Wrap_437(builder, intVal, padAmount);
			}
			builder.Concat(intVal, padAmount, DefaultPadChar, 10u);
			return builder;
		}

		[IDTag(7)]
		public static StringBuilder Concat(this StringBuilder builder, int intVal, uint padAmount, char padChar)
		{
			if (WrappersManagerImpl.IsPatched(2390))
			{
				return WrappersManagerImpl.GetPatch(2390).__Gen_Wrap_438(builder, intVal, padAmount, padChar);
			}
			builder.Concat(intVal, padAmount, padChar, 10u);
			return builder;
		}

		[IDTag(8)]
		public static StringBuilder Concat(this StringBuilder builder, float floatVal, uint decimalPlaces, uint padAmount, char padChar)
		{
			if (WrappersManagerImpl.IsPatched(2391))
			{
				return WrappersManagerImpl.GetPatch(2391).__Gen_Wrap_439(builder, floatVal, decimalPlaces, padAmount, padChar);
			}
			if (decimalPlaces == 0)
			{
				int intVal = ((!(floatVal >= 0f)) ? ((int)(floatVal - 0.5f)) : ((int)(floatVal + 0.5f)));
				builder.Concat(intVal, padAmount, padChar, 10u);
			}
			else
			{
				int num = (int)floatVal;
				builder.Concat(num, padAmount, padChar, 10u);
				builder.Append('.');
				float num2 = Mathf.Abs(floatVal - (float)num);
				do
				{
					num2 *= 10f;
					decimalPlaces--;
				}
				while (decimalPlaces != 0);
				num2 += 0.5f;
				builder.Concat((uint)num2, 0u, '0', 10u);
			}
			return builder;
		}

		[IDTag(9)]
		public static StringBuilder Concat(this StringBuilder builder, float floatVal)
		{
			if (WrappersManagerImpl.IsPatched(2392))
			{
				return WrappersManagerImpl.GetPatch(2392).__Gen_Wrap_440(builder, floatVal);
			}
			builder.Concat(floatVal, DefaultDecimalPlaces, 0u, DefaultPadChar);
			return builder;
		}

		[IDTag(10)]
		public static StringBuilder Concat(this StringBuilder builder, float floatVal, uint decimalPlaces)
		{
			if (WrappersManagerImpl.IsPatched(2393))
			{
				return WrappersManagerImpl.GetPatch(2393).__Gen_Wrap_441(builder, floatVal, decimalPlaces);
			}
			builder.Concat(floatVal, decimalPlaces, 0u, DefaultPadChar);
			return builder;
		}

		[IDTag(11)]
		public static StringBuilder Concat(this StringBuilder builder, float floatVal, uint decimalPlaces, uint padAmount)
		{
			if (WrappersManagerImpl.IsPatched(2394))
			{
				return WrappersManagerImpl.GetPatch(2394).__Gen_Wrap_442(builder, floatVal, decimalPlaces, padAmount);
			}
			builder.Concat(floatVal, decimalPlaces, padAmount, DefaultPadChar);
			return builder;
		}
	}
}
