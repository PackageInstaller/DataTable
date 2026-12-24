namespace VGame.AutoTest
{
	public static class EventInjector
	{
		private static readonly Dictionary<Type, MethodInfo> s_publishMethodCache = new Dictionary<Type, MethodInfo>();

		private static readonly Dictionary<string, Type> s_typeCache = new Dictionary<string, Type>();

		private static MethodInfo s_basePublishMethod;

		private static object s_eventSystemInstance;

		private static Func<object> s_getSceneFunc;

		private static readonly object[] s_invokeArgs = new object[2];

		public static int s_handlerExceptionCount;

		private static readonly List<string> s_handlerExceptionMessages = new List<string>(8);

		private static bool s_initAttempted;

		private static bool s_initSucceeded;

		public static void DrainHandlerExceptions(List<string> destination)
		{
			if (destination != null && s_handlerExceptionMessages.Count != 0)
			{
				destination.AddRange(s_handlerExceptionMessages);
				s_handlerExceptionMessages.Clear();
			}
		}

		public static void ResetSessionState()
		{
			s_handlerExceptionCount = 0;
			s_handlerExceptionMessages.Clear();
		}

		public static bool Initialize()
		{
			if (s_initAttempted)
			{
				return s_initSucceeded;
			}
			s_initAttempted = true;
			Type type = FindTypeCached("ET.EventSystem");
			if (type == null)
			{
				AutoTestLog.Warn("EventInjector: ET.EventSystem type not found. Non-UGUI events will be skipped.");
				return false;
			}
			s_eventSystemInstance = TryGetSingletonInstance(type);
			if (s_eventSystemInstance == null)
			{
				AutoTestLog.Warn("EventInjector: ET.EventSystem.Instance is null. Non-UGUI events will be skipped.");
				return false;
			}
			Type type2 = type;
			while (type2 != null && s_basePublishMethod == null)
			{
				MethodInfo[] methods = type2.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.Name == "Publish" && methodInfo.IsGenericMethodDefinition && methodInfo.GetParameters().Length == 2)
					{
						s_basePublishMethod = methodInfo;
						break;
					}
				}
				type2 = type2.BaseType;
			}
			if (s_basePublishMethod == null)
			{
				AutoTestLog.Warn("EventInjector: Cannot find Publish<T> method. Non-UGUI events will be skipped.");
				return false;
			}
			s_getSceneFunc = ResolveSceneGetter();
			s_initSucceeded = true;
			AutoTestLog.Info("EventInjector initialized.");
			return true;
		}

		private static object TryGetSingletonInstance(Type type)
		{
			Type type2 = type;
			while (type2 != null)
			{
				PropertyInfo property = type2.GetProperty("Instance", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (property != null)
				{
					try
					{
						object value = property.GetValue(null);
						if (value != null)
						{
							return value;
						}
					}
					catch
					{
					}
				}
				FieldInfo field = type2.GetField("Instance", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					try
					{
						object value2 = field.GetValue(null);
						if (value2 != null)
						{
							return value2;
						}
					}
					catch
					{
					}
				}
				type2 = type2.BaseType;
			}
			return null;
		}

		public static bool Inject(Type eventType, object eventData, string channel)
		{
			if (!s_initAttempted)
			{
				Initialize();
			}
			if (!s_initSucceeded)
			{
				return false;
			}
			try
			{
				if (!s_publishMethodCache.TryGetValue(eventType, out var value))
				{
					value = s_basePublishMethod.MakeGenericMethod(eventType);
					s_publishMethodCache[eventType] = value;
				}
				object obj = s_getSceneFunc?.Invoke();
				if (obj == null)
				{
					AutoTestLog.Warn("Cannot inject " + eventType.Name + ": no scene context.");
					return false;
				}
				s_invokeArgs[0] = obj;
				s_invokeArgs[1] = eventData;
				value.Invoke(s_eventSystemInstance, s_invokeArgs);
				return true;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex.InnerException ?? ex;
				AutoTestLog.Error("Inject " + eventType.Name + " failed: " + ex2.Message);
				s_handlerExceptionCount++;
				if (s_handlerExceptionMessages.Count < 50)
				{
					s_handlerExceptionMessages.Add("Handler threw on '" + eventType.Name + "': " + ex2.GetType().Name + ": " + ex2.Message);
				}
				return false;
			}
		}

		private static Func<object> ResolveSceneGetter()
		{
			Type type = FindTypeCached("ClientScene");
			if (type != null)
			{
				PropertyInfo prop = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
				if (prop != null)
				{
					return () => prop.GetValue(null);
				}
			}
			Type type2 = FindTypeCached("SceneHelper");
			if (type2 != null)
			{
				MethodInfo method = type2.GetMethod("GetClientScene", BindingFlags.Static | BindingFlags.Public);
				if (method != null)
				{
					return () => method.Invoke(null, null);
				}
			}
			Type type3 = FindTypeCached("ET.Root");
			if (type3 != null)
			{
				PropertyInfo rootProp = type3.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
				if (rootProp != null)
				{
					return () =>
					{
						object value = rootProp.GetValue(null);
						return value?.GetType().GetProperty("Scene", BindingFlags.Instance | BindingFlags.Public)?.GetValue(value);
					};
				}
			}
			return null;
		}

		private static Type FindTypeCached(string typeName)
		{
			if (s_typeCache.TryGetValue(typeName, out var value))
			{
				return value;
			}
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType(typeName);
				if (type != null)
				{
					break;
				}
			}
			s_typeCache[typeName] = type;
			return type;
		}

		public static void Reset()
		{
			s_publishMethodCache.Clear();
			s_basePublishMethod = null;
			s_eventSystemInstance = null;
			s_getSceneFunc = null;
			s_initAttempted = false;
			s_initSucceeded = false;
		}
	}
}
