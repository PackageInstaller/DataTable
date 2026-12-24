namespace Obfuz
{
	public static class ObfuscationTypeMapper
	{
		private static readonly Dictionary<Type, string> _type2OriginalFullName = new Dictionary<Type, string>();

		private static readonly Dictionary<Assembly, Dictionary<string, Type>> _originalFullName2Types = new Dictionary<Assembly, Dictionary<string, Type>>();

		public static void RegisterType<T>(string originalFullName)
		{
			RegisterType(typeof(T), originalFullName);
		}

		public static void RegisterType(Type type, string originalFullName)
		{
			if (_type2OriginalFullName.ContainsKey(type))
			{
				throw new ArgumentException("Type '" + type.FullName + "' is already registered with original name '" + _type2OriginalFullName[type] + "'.");
			}
			_type2OriginalFullName.Add(type, originalFullName);
			Assembly assembly = type.Assembly;
			if (!_originalFullName2Types.TryGetValue(assembly, out var value))
			{
				value = new Dictionary<string, Type>();
				_originalFullName2Types[assembly] = value;
			}
			if (value.ContainsKey(originalFullName))
			{
				throw new ArgumentException("Original full name '" + originalFullName + "' is already registered with type '" + value[originalFullName].FullName + "'.");
			}
			value.Add(originalFullName, type);
		}

		public static string GetOriginalTypeFullName(Type type)
		{
			if (!_type2OriginalFullName.TryGetValue(type, out var value))
			{
				throw new KeyNotFoundException("Type '" + type.FullName + "' not found in the obfuscation mapping.");
			}
			return value;
		}

		public static string GetOriginalTypeFullNameOrCurrent(Type type)
		{
			if (_type2OriginalFullName.TryGetValue(type, out var value))
			{
				return value;
			}
			return type.FullName;
		}

		public static Type GetTypeByOriginalFullName(Assembly assembly, string originalFullName)
		{
			if (_originalFullName2Types.TryGetValue(assembly, out var value) && value.TryGetValue(originalFullName, out var value2))
			{
				return value2;
			}
			return null;
		}

		public static void Clear()
		{
			_type2OriginalFullName.Clear();
			_originalFullName2Types.Clear();
		}
	}
}
