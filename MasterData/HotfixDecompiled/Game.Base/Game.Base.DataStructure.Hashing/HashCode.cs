namespace Game.Base.DataStructure.Hashing
{
	public struct HashCode
	{
		private static readonly uint s_seed = (uint)1997;

		private const uint Prime1 = 2654435761u;

		private const uint Prime2 = 2246822519u;

		private const uint Prime3 = 3266489917u;

		private const uint Prime4 = 668265263u;

		private const uint Prime5 = 374761393u;

		private uint _v1;

		private uint _v2;

		private uint _v3;

		private uint _v4;

		private uint _queue1;

		private uint _queue2;

		private uint _queue3;

		private uint _length;

		public static int Combine<T1>(T1 value1)
		{
			uint num = (uint)(value1?.GetHashCode() ?? (0));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.MixEmptyState() + (uint)(4)), (num))));
		}

		public static int Combine<T1, T2>(T1 value1, T2 value2)
		{
			uint num = (uint)(value1?.GetHashCode() ?? (0));
			uint num2 = (uint)(value2?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound(((uint)ExprUtility.Add(((int)Game.Base.DataStructure.Hashing.HashCode.MixEmptyState()), (8))), (num))), (num2))));
		}

		public static int Combine<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
		{
			uint num = (uint)(value1?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num2 = (uint)(value2?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num3 = (uint)(value3?.GetHashCode() ?? (0));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.MixEmptyState() + (uint)(12)), (num))), (num2))), (num3))));
		}

		public unsafe static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
		{
			uint num = (uint)(value1?.GetHashCode() ?? (0));
			uint num2 = (uint)(value2?.GetHashCode() ?? (0));
			uint num3 = (uint)(value3?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num4 = (uint)(value4?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num5 = default;
			uint num6 = default;
			uint num7 = default;
			uint num8 = default;
			Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)(&num5)), out *(uint*)((UIntPtr)(&num6)), out *(uint*)((UIntPtr)(&num7)), out *(uint*)((UIntPtr)(&num8)));
			num5 = Game.Base.DataStructure.Hashing.HashCode.Round((num5), (num));
			num6 = Game.Base.DataStructure.Hashing.HashCode.Round((num6), (num2));
			num7 = Game.Base.DataStructure.Hashing.HashCode.Round((num7), (num3));
			num8 = Game.Base.DataStructure.Hashing.HashCode.Round((num8), (num4));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.MixState((num5), (num6), (num7), (num8)) + (uint)16));
		}

		public unsafe static int Combine<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
		{
			uint num = (uint)(value1?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num2 = (uint)(value2?.GetHashCode() ?? (0));
			uint num3 = (uint)(value3?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num4 = (uint)(value4?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num5 = (uint)(value5?.GetHashCode() ?? (0));
			uint num6 = default;
			uint num7 = default;
			uint num8 = default;
			uint num9 = default;
			Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)(&num6)), out *(uint*)((UIntPtr)(&num7)), out *(uint*)((UIntPtr)(&num8)), out *(uint*)((UIntPtr)(&num9)));
			num6 = Game.Base.DataStructure.Hashing.HashCode.Round((num6), (num));
			num7 = Game.Base.DataStructure.Hashing.HashCode.Round((num7), (num2));
			num8 = Game.Base.DataStructure.Hashing.HashCode.Round((num8), (num3));
			num9 = Game.Base.DataStructure.Hashing.HashCode.Round((num9), (num4));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound(((uint)ExprUtility.Add(((int)Game.Base.DataStructure.Hashing.HashCode.MixState((num6), (num7), (num8), (num9))), (20))), (num5))));
		}

		public unsafe static int Combine<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
		{
			uint num = (uint)(value1?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num2 = (uint)(value2?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num3 = (uint)(value3?.GetHashCode() ?? (0));
			uint num4 = (uint)(value4?.GetHashCode() ?? (0));
			uint num5 = (uint)(value5?.GetHashCode() ?? (0));
			uint num6 = (uint)(value6?.GetHashCode() ?? (0));
			uint num7 = default;
			uint num8 = default;
			uint num9 = default;
			uint num10 = default;
			Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)(&num7)), out *(uint*)((UIntPtr)(&num8)), out *(uint*)((UIntPtr)(&num9)), out *(uint*)((UIntPtr)(&num10)));
			num7 = Game.Base.DataStructure.Hashing.HashCode.Round((num7), (num));
			num8 = Game.Base.DataStructure.Hashing.HashCode.Round((num8), (num2));
			num9 = Game.Base.DataStructure.Hashing.HashCode.Round((num9), (num3));
			num10 = Game.Base.DataStructure.Hashing.HashCode.Round((num10), (num4));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.MixState((num7), (num8), (num9), (num10)) + (uint)(24)), (num5))), (num6))));
		}

		public unsafe static int Combine<T1, T2, T3, T4, T5, T6, T7>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7)
		{
			uint num = (uint)(value1?.GetHashCode() ?? (0));
			uint num2 = (uint)(value2?.GetHashCode() ?? (0));
			uint num3 = (uint)(value3?.GetHashCode() ?? (0));
			uint num4 = (uint)(value4?.GetHashCode() ?? (0));
			uint num5 = (uint)(value5?.GetHashCode() ?? ExprUtility.Multiply((-1691519837), (0)));
			uint num6 = (uint)(value6?.GetHashCode() ?? (0));
			uint num7 = (uint)(value7?.GetHashCode() ?? (0));
			uint num8 = default;
			uint num9 = default;
			uint num10 = default;
			uint num11 = default;
			Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)(&num8)), out *(uint*)((UIntPtr)(&num9)), out *(uint*)((UIntPtr)(&num10)), out *(uint*)((UIntPtr)(&num11)));
			num8 = Game.Base.DataStructure.Hashing.HashCode.Round((num8), (num));
			num9 = Game.Base.DataStructure.Hashing.HashCode.Round((num9), (num2));
			num10 = Game.Base.DataStructure.Hashing.HashCode.Round((num10), (num3));
			num11 = Game.Base.DataStructure.Hashing.HashCode.Round((num11), (num4));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.QueueRound((Game.Base.DataStructure.Hashing.HashCode.MixState((num8), (num9), (num10), (num11)) + (uint)28), (num5))), (num6))), (num7))));
		}

		public unsafe static int Combine<T1, T2, T3, T4, T5, T6, T7, T8>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7, T8 value8)
		{
			uint num = (uint)(value1?.GetHashCode() ?? (0));
			uint num2 = (uint)(value2?.GetHashCode() ?? (0));
			uint num3 = (uint)(value3?.GetHashCode() ?? (0));
			uint num4 = (uint)(value4?.GetHashCode() ?? (0));
			uint num5 = (uint)(value5?.GetHashCode() ?? (0));
			uint num6 = (uint)(value6?.GetHashCode() ?? (0));
			uint num7 = (uint)(value7?.GetHashCode() ?? (0));
			uint num8 = (uint)(value8?.GetHashCode() ?? (0));
			uint num9 = default;
			uint num10 = default;
			uint num11 = default;
			uint num12 = default;
			Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)(&num9)), out *(uint*)((UIntPtr)(&num10)), out *(uint*)((UIntPtr)(&num11)), out *(uint*)((UIntPtr)(&num12)));
			num9 = Game.Base.DataStructure.Hashing.HashCode.Round((num9), (num));
			num10 = Game.Base.DataStructure.Hashing.HashCode.Round((num10), (num2));
			num11 = Game.Base.DataStructure.Hashing.HashCode.Round((num11), (num3));
			num12 = Game.Base.DataStructure.Hashing.HashCode.Round((num12), (num4));
			num9 = Game.Base.DataStructure.Hashing.HashCode.Round((num9), (num5));
			num10 = Game.Base.DataStructure.Hashing.HashCode.Round((num10), (num6));
			num11 = Game.Base.DataStructure.Hashing.HashCode.Round((num11), (num7));
			num12 = Game.Base.DataStructure.Hashing.HashCode.Round((num12), (num8));
			return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal(((uint)ExprUtility.Add(((int)Game.Base.DataStructure.Hashing.HashCode.MixState((num9), (num10), (num11), (num12))), (32))));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4)
		{
			v1 = (uint)((int)s_seed + ExprUtility.Add((-216119654), (-1424411881)) + -2048144777);
			v2 = s_seed + (uint)ExprUtility.Multiply((-1145124783), (395017287));
			v3 = s_seed;
			v4 = (uint)ExprUtility.Subtract(((int)s_seed), (-1640531535));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static uint Round(uint hash, uint input)
		{
			return BitOperations.RotateLeft((hash + (uint)((int)input * (-2048144777))), (13)) * (uint)(-1640531535);
		}

		[MethodImpl((MethodImplOptions)256)]
		private static uint QueueRound(uint hash, uint queuedValue)
		{
			return (uint)ExprUtility.Multiply(((int)BitOperations.RotateLeft(((uint)ExprUtility.Add(((int)hash), (ExprUtility.Multiply(((int)queuedValue), (-1028477379))))), (17))), (668265263));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static uint MixState(uint v1, uint v2, uint v3, uint v4)
		{
			return BitOperations.RotateLeft((v1), (1)) + BitOperations.RotateLeft((v2), (7)) + BitOperations.RotateLeft((v3), (ExprUtility.Xor((-2121671537), (-2121671549)))) + BitOperations.RotateLeft((v4), (18));
		}

		private static uint MixEmptyState()
		{
			return (uint)ExprUtility.Add(((int)s_seed), (374761393));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static uint MixFinal(uint hash)
		{
			hash ^= (uint)ExprUtility.ShiftRightUn(((int)hash), (0x7FE0CA88 ^ 2145438343));
			hash *= (uint)ExprUtility.Multiply((-1145124783), (395017287));
			hash ^= (uint)ExprUtility.ShiftRightUn(((int)hash), (13));
			hash = (uint)ExprUtility.Multiply(((int)hash), (-1028477379));
			hash ^= hash >> 16;
			return hash;
		}

		public unsafe void Add<T>(T value)
		{
			((Game.Base.DataStructure.Hashing.HashCode*)((nint)Unsafe.AsPointer(ref this)))->Add((value?.GetHashCode() ?? (0)));
		}

		public unsafe void Add<T>(T value, IEqualityComparer<T>? comparer)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((183425435));
			}
			((Game.Base.DataStructure.Hashing.HashCode*)((nint)Unsafe.AsPointer(ref this)))->Add(((value == null) ? (0) : (comparer?.GetHashCode(value) ?? value.GetHashCode())));
		}

		private unsafe void Add(int value)
		{
			int num = 8;
			uint num4 = default;
			uint num2 = default;
			uint num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num4 == (uint)(1)) ? 7 : 5);
					break;
				case 5:
					num = ((num4 == (uint)2) ? 4 : 1);
					break;
				case 4:
					_queue3 = num2;
					return;
				case 1:
					if (num3 == (uint)3)
					{
						num = 0;
						break;
					}
					goto IL_00c6;
				case 0:
					Game.Base.DataStructure.Hashing.HashCode.Initialize(out *(uint*)((UIntPtr)Unsafe.AsPointer(ref _v1)), out *(uint*)((UIntPtr)Unsafe.AsPointer(ref _v2)), out *(uint*)((UIntPtr)Unsafe.AsPointer(ref _v3)), out *(uint*)((UIntPtr)Unsafe.AsPointer(ref _v4)));
					goto IL_00c6;
				case 2:
					_queue1 = num2;
					return;
				default:
				{
					num2 = (uint)value;
					uint length = _length;
					_length = (uint)ExprUtility.Add(((int)length), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num3 = length;
					num4 = num3 % (uint)ExprUtility.Add((2018297415), (-2018297411));
					num = ((num4 != 0) ? 6 : 2);
					break;
				}
				case 7:
					_queue2 = num2;
					return;
				case 3:
					{
						_v1 = Game.Base.DataStructure.Hashing.HashCode.Round((_v1), (_queue1));
						_v2 = Game.Base.DataStructure.Hashing.HashCode.Round((_v2), (_queue2));
						_v3 = Game.Base.DataStructure.Hashing.HashCode.Round((_v3), (_queue3));
						_v4 = Game.Base.DataStructure.Hashing.HashCode.Round((_v4), (num2));
						return;
					}
					IL_00c6:
					num = 3;
					break;
				}
			}
		}

		public int ToHashCode()
		{
			int num = 2;
			uint num3 = default;
			uint num2 = default;
			int num5 = default;
			uint length = default;
			while (true)
			{
				uint num4;
				switch (num)
				{
				case 0:
					num2 = Game.Base.DataStructure.Hashing.HashCode.QueueRound((num2), (_queue1));
					if (num3 > (uint)(1))
					{
						num = 3;
						break;
					}
					goto IL_014c;
				case 5:
					num2 = (uint)num5;
					num2 += (uint)((int)length * ExprUtility.Add((2018297415), (-2018297411)));
					if (num3 > (uint)(0))
					{
						num = 0;
						break;
					}
					goto IL_014c;
				case 4:
					num2 = Game.Base.DataStructure.Hashing.HashCode.QueueRound((num2), (_queue3));
					goto IL_014c;
				case 1:
					num4 = Game.Base.DataStructure.Hashing.HashCode.MixState((_v1), (_v2), (_v3), (_v4));
					goto IL_0157;
				case 3:
					num2 = Game.Base.DataStructure.Hashing.HashCode.QueueRound((num2), (_queue2));
					if (num3 > (uint)2)
					{
						num = 4;
						break;
					}
					goto IL_014c;
				default:
					length = _length;
					num3 = (uint)ExprUtility.RemUn(((int)length), (4));
					if (length >= (uint)(4))
					{
						num = 1;
						break;
					}
					num4 = Game.Base.DataStructure.Hashing.HashCode.MixEmptyState();
					goto IL_0157;
				case 6:
					{
						return (int)Game.Base.DataStructure.Hashing.HashCode.MixFinal((num2));
					}
					IL_014c:
					num = 6;
					break;
					IL_0157:
					num5 = (int)num4;
					num = 5;
					break;
				}
			}
		}

		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new NotSupportedException("HashCode_HashCodeNotSupported");
		}

		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object? obj)
		{
			throw new NotSupportedException("HashCode_HashCodeNotSupported");
		}
	}
}
