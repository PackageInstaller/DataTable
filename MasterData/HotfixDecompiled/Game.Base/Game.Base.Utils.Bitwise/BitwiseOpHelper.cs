namespace Game.Base.Utils.Bitwise
{
	public static class BitwiseOpHelper
	{
		public static int SetBit(int value, int position)
		{
			return ExprUtility.Or((value), (ExprUtility.Xor((-2097817526), (-2097817525)) << ExprUtility.And((position), (31))));
		}

		public static long SetBit(long value, int position)
		{
			return value | ((long)(1) << ExprUtility.And((position), (63)));
		}

		public static int ClearBit(int value, int position)
		{
			return value & ~((1) << ExprUtility.And((position), (ExprUtility.Add((-883016648), (883016679)))));
		}

		public static long ClearBit(long value, int position)
		{
			return value & ~((long)(1) << (position & (63)));
		}

		public static int ToggleBit(int value, int position)
		{
			return value ^ ((1) << (position & ExprUtility.Add((-883016648), (883016679))));
		}

		public static long ToggleBit(long value, int position)
		{
			return value ^ ((long)ExprUtility.Xor((-2097817526), (-2097817525)) << (position & (63)));
		}

		public static bool IsBitSet(int value, int position)
		{
			return (uint)(value & ((1) << (position & (31)))) > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsBitSet(long value, int position)
		{
			return (ulong)(value & ExprUtility.ShiftLeft((1), (ExprUtility.And((position), (63))))) > (ulong)ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsBitClear(int value, int position)
		{
			return ExprUtility.And((value), (ExprUtility.Xor((-2097817526), (-2097817525)) << (position & (31)))) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsBitClear(long value, int position)
		{
			return (value & ((long)(1) << ExprUtility.And((position), (63)))) == 0;
		}

		public static int SetBits(int value, int startPos, int length)
		{
			int num = BitwiseOpHelper.CreateMaskRange((startPos), (length));
			return ExprUtility.Or((value), (num));
		}

		public static int ClearBits(int value, int startPos, int length)
		{
			int num = BitwiseOpHelper.CreateMaskRange((startPos), (length));
			return ExprUtility.And((value), (~num));
		}

		public static int GetBits(int value, int startPos, int length)
		{
			int num = BitwiseOpHelper.CreateMaskRange((startPos), (length));
			return (value & num) >> (startPos & (31));
		}

		public static int SetBitsValue(int value, int startPos, int length, int newValue)
		{
			int num = BitwiseOpHelper.CreateMaskRange((startPos), (length));
			value &= ExprUtility.Not((num));
			return value | ((newValue << (startPos & (31))) & num);
		}

		public static int CreateMask(int position)
		{
			return (1) << (position & (31));
		}

		public static int CreateMaskRange(int startPos, int length)
		{
			return ExprUtility.Subtract((ExprUtility.Xor((-2097817526), (-2097817525)) << ExprUtility.And((length), (31))), (ExprUtility.Xor((-2097817526), (-2097817525)))) << (startPos & ExprUtility.Add((-883016648), (883016679)));
		}

		public static int ApplyMask(int value, int mask)
		{
			return ExprUtility.And((value), (mask));
		}

		public static int InvertMask(int mask)
		{
			return ~mask;
		}

		public static int CountSetBits(int value)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = ExprUtility.And((value), (ExprUtility.Subtract((value), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					num2 += 1;
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				if (value == 0)
				{
					break;
				}
				num = 0;
			}
			return num2;
		}

		public static int CountSetBits(long value)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					break;
				case 1:
					value &= ExprUtility.Subtract((value), (1));
					num2 += 1;
					break;
				}
				if (value == 0L)
				{
					break;
				}
				num = 1;
			}
			return num2;
		}

		public static int CountClearBits(int value)
		{
			return 32 - BitwiseOpHelper.CountSetBits((value));
		}

		public static bool IsPowerOfTwo(int value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.And((value), (ExprUtility.Subtract((value), (ExprUtility.Xor((-2097817526), (-2097817525)))))) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((value > 0) ? 1 : 2);
			}
		}

		public static bool IsPowerOfTwo(long value)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (value & (value - (1))) == 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((value > 0) ? 0 : 1);
			}
		}

		public static bool IsAllBitsSet(int value, int mask)
		{
			return ExprUtility.And((value), (mask)) == mask;
		}

		public static bool IsAnyBitSet(int value, int mask)
		{
			return (uint)(value & mask) > (uint)(0);
		}

		public static bool IsNoBitSet(int value, int mask)
		{
			return ExprUtility.And((value), (mask)) == 0;
		}
	}
}
