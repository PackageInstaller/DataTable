namespace Obfuz
{
	public static class ObfuscationInstincts
	{
		public static string FullNameOf<T>()
		{
			return typeof(T).FullName;
		}

		public static string NameOf<T>()
		{
			return typeof(T).Name;
		}

		public static void RegisterReflectionType<T>()
		{
			ObfuscationTypeMapper.RegisterType<T>(typeof(T).FullName);
		}
	}
}
