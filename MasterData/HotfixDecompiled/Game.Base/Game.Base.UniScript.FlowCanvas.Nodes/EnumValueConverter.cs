namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	internal static class EnumValueConverter<T> where T : struct, Enum
	{
		private static readonly TypeCode UnderlyingTypeCode = Type.GetTypeCode(Enum.GetUnderlyingType(typeof(T)));

		[MethodImpl((MethodImplOptions)256)]
		public static int ToInt32(ref T value)
		{
			TypeCode underlyingTypeCode = UnderlyingTypeCode;
			return (underlyingTypeCode - ExprUtility.Add((2018297415), (-2018297411))) switch
			{
				TypeCode.Object => Unsafe.As<T, sbyte>(ref value), 
				TypeCode.DBNull => Unsafe.As<T, byte>(ref value), 
				TypeCode.Boolean => Unsafe.As<T, short>(ref value), 
				TypeCode.Char => Unsafe.As<T, ushort>(ref value), 
				TypeCode.SByte => Unsafe.As<T, int>(ref value), 
				TypeCode.Byte => (int)Unsafe.As<T, uint>(ref value), 
				TypeCode.Int16 => (int)Unsafe.As<T, long>(ref value), 
				TypeCode.UInt16 => (int)Unsafe.As<T, ulong>(ref value), 
				TypeCode.Empty => Unsafe.As<T, char>(ref value), 
				_ => 0, 
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T FromInt32(int value)
		{
			TypeCode underlyingTypeCode = UnderlyingTypeCode;
			switch (underlyingTypeCode - (4))
			{
			case TypeCode.Object:
			{
				sbyte source8 = (sbyte)value;
				return Unsafe.As<sbyte, T>(ref source8);
			}
			case TypeCode.DBNull:
			{
				byte source7 = (byte)value;
				return Unsafe.As<byte, T>(ref source7);
			}
			case TypeCode.Boolean:
			{
				short source6 = (short)value;
				return Unsafe.As<short, T>(ref source6);
			}
			case TypeCode.Char:
			{
				ushort source5 = (ushort)value;
				return Unsafe.As<ushort, T>(ref source5);
			}
			case TypeCode.SByte:
				return Unsafe.As<int, T>(ref value);
			case TypeCode.Byte:
			{
				uint source4 = (uint)value;
				return Unsafe.As<uint, T>(ref source4);
			}
			case TypeCode.Int16:
			{
				long source3 = value;
				return Unsafe.As<long, T>(ref source3);
			}
			case TypeCode.UInt16:
			{
				ulong source2 = (ulong)value;
				return Unsafe.As<ulong, T>(ref source2);
			}
			case TypeCode.Empty:
			{
				char source = (char)value;
				return Unsafe.As<char, T>(ref source);
			}
			default:
				return default;
			}
		}
	}
}
