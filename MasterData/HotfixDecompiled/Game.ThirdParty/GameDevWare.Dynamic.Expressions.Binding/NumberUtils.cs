namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class NumberUtils
	{
		private static readonly int[] SignedIntegerTypes;

		private static readonly int[] UnsignedIntegerTypes;

		private static readonly int[] NumberTypes;

		static NumberUtils()
		{
			SignedIntegerTypes = new int[4] { 5, 7, 9, 11 };
			UnsignedIntegerTypes = new int[4] { 6, 8, 10, 12 };
			NumberTypes = new int[11]
			{
				5, 7, 9, 11, 6, 8, 10, 12, 13, 14,
				15
			};
			Array.Sort(NumberTypes);
			Array.Sort(SignedIntegerTypes);
			Array.Sort(UnsignedIntegerTypes);
		}

		public static bool IsNumber(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return IsNumber(Type.GetTypeCode(type));
		}

		public static bool IsNumber(TypeCode type)
		{
			return Array.BinarySearch(NumberTypes, (int)type) >= 0;
		}

		public static bool IsSignedInteger(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return IsSignedInteger(Type.GetTypeCode(type));
		}

		public static bool IsSignedInteger(TypeCode type)
		{
			return Array.BinarySearch(SignedIntegerTypes, (int)type) >= 0;
		}

		public static bool IsUnsignedInteger(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return IsUnsignedInteger(Type.GetTypeCode(type));
		}

		public static bool IsUnsignedInteger(TypeCode type)
		{
			return Array.BinarySearch(UnsignedIntegerTypes, (int)type) >= 0;
		}
	}
}
