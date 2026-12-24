namespace System.Numerics
{
	internal static class BigIntegerCalculator
	{
		private static int ReducerThreshold = 32;

		private static int SquareThreshold = 32;

		private static int AllocationThreshold = 256;

		private static int MultiplyThreshold = 32;

		public static uint[] Add(uint[] left, uint right)
		{
			uint[] array = new uint[left.Length + 1];
			long num = (long)left[0] + (long)right;
			array[0] = (uint)num;
			long num2 = num >> 32;
			for (int i = 1; i < left.Length; i++)
			{
				num = left[i] + num2;
				array[i] = (uint)num;
				num2 = num >> 32;
			}
			array[left.Length] = (uint)num2;
			return array;
		}

		public unsafe static uint[] Add(uint[] left, uint[] right)
		{
			uint[] array = new uint[left.Length + 1];
			fixed (uint* left2 = left)
			{
				fixed (uint* right2 = right)
				{
					fixed (uint* bits = &array[0])
					{
						Add(left2, left.Length, right2, right.Length, bits, array.Length);
					}
				}
			}
			return array;
		}

		private unsafe static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			int i = 0;
			long num = 0L;
			for (; i < rightLength; i++)
			{
				long num2 = left[i] + num + right[i];
				bits[i] = (uint)num2;
				num = num2 >> 32;
			}
			for (; i < leftLength; i++)
			{
				long num3 = left[i] + num;
				bits[i] = (uint)num3;
				num = num3 >> 32;
			}
			bits[i] = (uint)num;
		}

		private unsafe static void AddSelf(uint* left, int leftLength, uint* right, int rightLength)
		{
			int i = 0;
			long num = 0L;
			for (; i < rightLength; i++)
			{
				long num2 = left[i] + num + right[i];
				left[i] = (uint)num2;
				num = num2 >> 32;
			}
			while (num != 0L && i < leftLength)
			{
				long num3 = left[i] + num;
				left[i] = (uint)num3;
				num = num3 >> 32;
				i++;
			}
		}

		public static uint[] Subtract(uint[] left, uint right)
		{
			uint[] array = new uint[left.Length];
			long num = (long)left[0] - (long)right;
			array[0] = (uint)num;
			long num2 = num >> 32;
			for (int i = 1; i < left.Length; i++)
			{
				num = left[i] + num2;
				array[i] = (uint)num;
				num2 = num >> 32;
			}
			return array;
		}

		public unsafe static uint[] Subtract(uint[] left, uint[] right)
		{
			uint[] array = new uint[left.Length];
			fixed (uint* left2 = left)
			{
				fixed (uint* right2 = right)
				{
					fixed (uint* bits = array)
					{
						Subtract(left2, left.Length, right2, right.Length, bits, array.Length);
					}
				}
			}
			return array;
		}

		private unsafe static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			int i = 0;
			long num = 0L;
			for (; i < rightLength; i++)
			{
				long num2 = left[i] + num - right[i];
				bits[i] = (uint)num2;
				num = num2 >> 32;
			}
			for (; i < leftLength; i++)
			{
				long num3 = left[i] + num;
				bits[i] = (uint)num3;
				num = num3 >> 32;
			}
		}

		public static int Compare(uint[] left, uint[] right)
		{
			if (left.Length < right.Length)
			{
				return -1;
			}
			if (left.Length > right.Length)
			{
				return 1;
			}
			for (int num = left.Length - 1; num >= 0; num--)
			{
				if (left[num] < right[num])
				{
					return -1;
				}
				if (left[num] > right[num])
				{
					return 1;
				}
			}
			return 0;
		}

		public static uint[] Divide(uint[] left, uint right)
		{
			uint[] array = new uint[left.Length];
			ulong num = 0uL;
			for (int num2 = left.Length - 1; num2 >= 0; num2--)
			{
				ulong num3 = (num << 32) | left[num2];
				ulong num4 = num3 / right;
				array[num2] = (uint)num4;
				num = num3 - num4 * right;
			}
			return array;
		}

		public static uint Remainder(uint[] left, uint right)
		{
			ulong num = 0uL;
			for (int num2 = left.Length - 1; num2 >= 0; num2--)
			{
				num = ((num << 32) | left[num2]) % right;
			}
			return (uint)num;
		}

		public unsafe static uint[] Divide(uint[] left, uint[] right)
		{
			uint[] array = CreateCopy(left);
			uint[] array2 = new uint[left.Length - right.Length + 1];
			fixed (uint* left2 = &array[0])
			{
				fixed (uint* right2 = &right[0])
				{
					fixed (uint* bits = &array2[0])
					{
						Divide(left2, array.Length, right2, right.Length, bits, array2.Length);
					}
				}
			}
			return array2;
		}

		public unsafe static uint[] Remainder(uint[] left, uint[] right)
		{
			uint[] array = CreateCopy(left);
			fixed (uint* left2 = &array[0])
			{
				fixed (uint* right2 = &right[0])
				{
					Divide(left2, array.Length, right2, right.Length, null, 0);
				}
			}
			return array;
		}

		private unsafe static void Divide(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			uint num = right[rightLength - 1];
			uint num2 = ((rightLength > 1) ? right[rightLength - 2] : 0u);
			int num3 = LeadingZeros(num);
			int num4 = 32 - num3;
			if (num3 > 0)
			{
				uint num5 = ((rightLength > 2) ? right[rightLength - 3] : 0u);
				num = (num << num3) | (num2 >> num4);
				num2 = (num2 << num3) | (num5 >> num4);
			}
			for (int num6 = leftLength; num6 >= rightLength; num6--)
			{
				int num7 = num6 - rightLength;
				uint num8 = ((num6 < leftLength) ? left[num6] : 0u);
				ulong num9 = ((ulong)num8 << 32) | left[num6 - 1];
				uint num10 = ((num6 > 1) ? left[num6 - 2] : 0u);
				if (num3 > 0)
				{
					uint num11 = ((num6 > 2) ? left[num6 - 3] : 0u);
					num9 = (num9 << num3) | (num10 >> num4);
					num10 = (num10 << num3) | (num11 >> num4);
				}
				ulong num12 = num9 / num;
				if (num12 > uint.MaxValue)
				{
					num12 = 4294967295uL;
				}
				while (DivideGuessTooBig(num12, num9, num10, num, num2))
				{
					num12--;
				}
				if (num12 != 0 && SubtractDivisor(left + num7, leftLength - num7, right, rightLength, num12) != num8)
				{
					AddDivisor(left + num7, leftLength - num7, right, rightLength);
					num12--;
				}
				if (bitsLength != 0)
				{
					bits[num7] = (uint)num12;
				}
				if (num6 < leftLength)
				{
					left[num6] = 0u;
				}
			}
		}

		private unsafe static uint AddDivisor(uint* left, int leftLength, uint* right, int rightLength)
		{
			ulong num = 0uL;
			for (int i = 0; i < rightLength; i++)
			{
				ulong num2 = left[i] + num + right[i];
				left[i] = (uint)num2;
				num = num2 >> 32;
			}
			return (uint)num;
		}

		private unsafe static uint SubtractDivisor(uint* left, int leftLength, uint* right, int rightLength, ulong q)
		{
			ulong num = 0uL;
			for (int i = 0; i < rightLength; i++)
			{
				num += right[i] * q;
				uint num2 = (uint)num;
				num >>= 32;
				if (left[i] < num2)
				{
					num++;
				}
				left[i] -= num2;
			}
			return (uint)num;
		}

		private static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo)
		{
			ulong num = divHi * q;
			ulong num2 = divLo * q;
			num += num2 >> 32;
			num2 &= 0xFFFFFFFFu;
			if (num < valHi)
			{
				return false;
			}
			if (num > valHi)
			{
				return true;
			}
			if (num2 < valLo)
			{
				return false;
			}
			if (num2 > valLo)
			{
				return true;
			}
			return false;
		}

		private static uint[] CreateCopy(uint[] value)
		{
			uint[] array = new uint[value.Length];
			Array.Copy(value, 0, array, 0, array.Length);
			return array;
		}

		private static int LeadingZeros(uint value)
		{
			if (value == 0)
			{
				return 32;
			}
			int num = 0;
			if ((value & 0xFFFF0000u) == 0)
			{
				num += 16;
				value <<= 16;
			}
			if ((value & 0xFF000000u) == 0)
			{
				num += 8;
				value <<= 8;
			}
			if ((value & 0xF0000000u) == 0)
			{
				num += 4;
				value <<= 4;
			}
			if ((value & 0xC0000000u) == 0)
			{
				num += 2;
				value <<= 2;
			}
			if ((value & 0x80000000u) == 0)
			{
				num++;
			}
			return num;
		}

		public unsafe static uint[] Square(uint[] value)
		{
			uint[] array = new uint[value.Length + value.Length];
			fixed (uint* value2 = value)
			{
				fixed (uint* bits = array)
				{
					Square(value2, value.Length, bits, array.Length);
				}
			}
			return array;
		}

		private unsafe static void Square(uint* value, int valueLength, uint* bits, int bitsLength)
		{
			if (valueLength < SquareThreshold)
			{
				for (int i = 0; i < valueLength; i++)
				{
					ulong num = 0uL;
					for (int j = 0; j < i; j++)
					{
						ulong num2 = bits[i + j] + num;
						ulong num3 = (ulong)value[j] * (ulong)value[i];
						bits[i + j] = (uint)(num2 + (num3 << 1));
						num = num3 + (num2 >> 1) >> 31;
					}
					ulong num4 = (ulong)((long)value[i] * (long)value[i]) + num;
					bits[i + i] = (uint)num4;
					bits[i + i + 1] = (uint)(num4 >> 32);
				}
				return;
			}
			int num5 = valueLength >> 1;
			int num6 = num5 << 1;
			int num7 = num5;
			uint* ptr = value + num5;
			int num8 = valueLength - num5;
			int num9 = num6;
			uint* ptr2 = bits + num6;
			int num10 = bitsLength - num6;
			Square(value, num7, bits, num9);
			Square(ptr, num8, ptr2, num10);
			int num11 = num8 + 1;
			int num12 = num11 + num11;
			if (num12 < AllocationThreshold)
			{
				uint* ptr3 = stackalloc uint[num11];
				uint* ptr4 = stackalloc uint[num12];
				Add(ptr, num8, value, num7, ptr3, num11);
				Square(ptr3, num11, ptr4, num12);
				SubtractCore(ptr2, num10, bits, num9, ptr4, num12);
				AddSelf(bits + num5, bitsLength - num5, ptr4, num12);
				return;
			}
			fixed (uint* ptr5 = new uint[num11])
			{
				fixed (uint* ptr6 = new uint[num12])
				{
					Add(ptr, num8, value, num7, ptr5, num11);
					Square(ptr5, num11, ptr6, num12);
					SubtractCore(ptr2, num10, bits, num9, ptr6, num12);
					AddSelf(bits + num5, bitsLength - num5, ptr6, num12);
				}
			}
		}

		public static uint[] Multiply(uint[] left, uint right)
		{
			int i = 0;
			ulong num = 0uL;
			uint[] array = new uint[left.Length + 1];
			for (; i < left.Length; i++)
			{
				ulong num2 = (ulong)((long)left[i] * (long)right) + num;
				array[i] = (uint)num2;
				num = num2 >> 32;
			}
			array[i] = (uint)num;
			return array;
		}

		public unsafe static uint[] Multiply(uint[] left, uint[] right)
		{
			uint[] array = new uint[left.Length + right.Length];
			fixed (uint* left2 = left)
			{
				fixed (uint* right2 = right)
				{
					fixed (uint* bits = array)
					{
						Multiply(left2, left.Length, right2, right.Length, bits, array.Length);
					}
				}
			}
			return array;
		}

		private unsafe static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			if (rightLength < MultiplyThreshold)
			{
				for (int i = 0; i < rightLength; i++)
				{
					ulong num = 0uL;
					for (int j = 0; j < leftLength; j++)
					{
						ulong num2 = bits[i + j] + num + (ulong)((long)left[j] * (long)right[i]);
						bits[i + j] = (uint)num2;
						num = num2 >> 32;
					}
					bits[i + leftLength] = (uint)num;
				}
				return;
			}
			int num3 = rightLength >> 1;
			int num4 = num3 << 1;
			int num5 = num3;
			uint* left2 = left + num3;
			int num6 = leftLength - num3;
			int rightLength2 = num3;
			uint* ptr = right + num3;
			int num7 = rightLength - num3;
			int num8 = num4;
			uint* ptr2 = bits + num4;
			int num9 = bitsLength - num4;
			Multiply(left, num5, right, rightLength2, bits, num8);
			Multiply(left2, num6, ptr, num7, ptr2, num9);
			int num10 = num6 + 1;
			int num11 = num7 + 1;
			int num12 = num10 + num11;
			if (num12 < AllocationThreshold)
			{
				uint* ptr3 = stackalloc uint[num10];
				uint* ptr4 = stackalloc uint[num11];
				uint* ptr5 = stackalloc uint[num12];
				Add(left2, num6, left, num5, ptr3, num10);
				Add(ptr, num7, right, rightLength2, ptr4, num11);
				Multiply(ptr3, num10, ptr4, num11, ptr5, num12);
				SubtractCore(ptr2, num9, bits, num8, ptr5, num12);
				AddSelf(bits + num3, bitsLength - num3, ptr5, num12);
				return;
			}
			fixed (uint* ptr6 = new uint[num10])
			{
				fixed (uint* ptr7 = new uint[num11])
				{
					fixed (uint* ptr8 = new uint[num12])
					{
						Add(left2, num6, left, num5, ptr6, num10);
						Add(ptr, num7, right, rightLength2, ptr7, num11);
						Multiply(ptr6, num10, ptr7, num11, ptr8, num12);
						SubtractCore(ptr2, num9, bits, num8, ptr8, num12);
						AddSelf(bits + num3, bitsLength - num3, ptr8, num12);
					}
				}
			}
		}

		private unsafe static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength)
		{
			int i = 0;
			long num = 0L;
			for (; i < rightLength; i++)
			{
				long num2 = core[i] + num - left[i] - right[i];
				core[i] = (uint)num2;
				num = num2 >> 32;
			}
			for (; i < leftLength; i++)
			{
				long num3 = core[i] + num - left[i];
				core[i] = (uint)num3;
				num = num3 >> 32;
			}
			while (num != 0L && i < coreLength)
			{
				long num4 = core[i] + num;
				core[i] = (uint)num4;
				num = num4 >> 32;
				i++;
			}
		}
	}
}
