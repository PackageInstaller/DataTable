namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public static class fsGlobalConfig
	{
		[ThreadStatic]
		public static bool SerializeDefaultValues;

		public static bool IsCaseSensitive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static Type[] IgnoreSerializeAttributes;

		public static Type[] SerializeAttributes;

		public static string CustomDateTimeFormatString;

		public static bool Serialize64BitIntegerAsString;

		public static bool SerializeEnumsAsInteger;

		public static Func<FieldInfo, Type, bool> CustomFliter;

		[ThreadStatic]
		public static bool CacheFieldInfo;

		[ThreadStatic]
		public static bool ReleaseMode;

		[ThreadStatic]
		public static bool LubanMode;

		static fsGlobalConfig()
		{
			Type[] array = new Type[2];
			array[0] = typeof(NonSerializedAttribute);
			array[1] = typeof(fsIgnoreAttribute);
			IgnoreSerializeAttributes = array;
			Type[] array2 = new Type[2];
			array2[0] = typeof(SerializeField);
			array2[1] = typeof(fsSerializeAsAttribute);
			SerializeAttributes = array2;
			CustomDateTimeFormatString = null;
			Serialize64BitIntegerAsString = (byte)(0) != 0;
			SerializeEnumsAsInteger = (byte)(1) != 0;
			CustomFliter = null;
		}
	}
}
