namespace VGame.AutoTest
{
	public static class EventTypeRegistry
	{
		private static readonly Dictionary<string, Type> s_typeCache = new Dictionary<string, Type>(512);

		private static bool s_initialized;

		public static void Initialize()
		{
			if (s_initialized)
			{
				return;
			}
			s_typeCache.Clear();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (IsSystemAssembly(assembly.GetName().Name))
				{
					continue;
				}
				try
				{
					Type[] types = assembly.GetTypes();
					foreach (Type type in types)
					{
						if (type.IsValueType && !type.IsPrimitive && !type.IsEnum && IsLikelyEventType(type))
						{
							if (!s_typeCache.ContainsKey(type.Name))
							{
								s_typeCache[type.Name] = type;
							}
							if (type.FullName != null)
							{
								s_typeCache[type.FullName] = type;
							}
						}
					}
				}
				catch (ReflectionTypeLoadException)
				{
				}
			}
			s_initialized = true;
			AutoTestLog.Info($"EventTypeRegistry: {s_typeCache.Count} types cached.");
		}

		public static Type GetType(string typeName)
		{
			if (!s_initialized)
			{
				Initialize();
			}
			if (s_typeCache.TryGetValue(typeName, out var value))
			{
				return value;
			}
			value = Type.GetType(typeName);
			if (value != null)
			{
				s_typeCache[typeName] = value;
				return value;
			}
			s_typeCache[typeName] = null;
			AutoTestLog.Warn("EventTypeRegistry: '" + typeName + "' not found.");
			return null;
		}

		public static void RegisterType(string name, Type type)
		{
			s_typeCache[name] = type;
		}

		public static void Reset()
		{
			s_initialized = false;
			s_typeCache.Clear();
		}

		private static bool IsSystemAssembly(string name)
		{
			if (!name.StartsWith("System") && !name.StartsWith("Unity.") && !name.StartsWith("UnityEngine.") && !name.StartsWith("UnityEditor.") && !name.StartsWith("mscorlib") && !name.StartsWith("netstandard") && !name.StartsWith("Mono.") && !name.StartsWith("Newtonsoft"))
			{
				return name.StartsWith("nunit");
			}
			return true;
		}

		private static bool IsLikelyEventType(Type type)
		{
			if (type.Name.StartsWith("Evt_"))
			{
				return true;
			}
			if (type.Namespace != null && type.Namespace.Contains("Event"))
			{
				return true;
			}
			return false;
		}
	}
}
