namespace ShaderVariantCollector
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct EnumInt32<T> where T : struct, IConvertible
	{
		private static EnumHelper.EnumValues s_cache;

		static EnumInt32()
		{
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle.IsEnum)
				{
					Marshal.SizeOf(Enum.GetUnderlyingType(typeFromHandle));
					int num = Marshal.SizeOf(typeof(int));
				}
			}
			catch
			{
			}
		}

		private static void _EnsureLUTs()
		{
			if (s_cache == null)
			{
				s_cache = EnumHelper.GetCache(typeof(T));
			}
		}

		public static EnumValue[] GetDefines()
		{
			_EnsureLUTs();
			return s_cache._values;
		}
	}
}
