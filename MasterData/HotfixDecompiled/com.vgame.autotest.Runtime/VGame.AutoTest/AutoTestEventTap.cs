namespace VGame.AutoTest
{
	public static class AutoTestEventTap
	{
		private static FieldInfo s_hookField;

		private static bool s_hookResolveAttempted;

		private static Action<Type, object, string> s_listener;

		private static readonly HashSet<object> s_owners = new HashSet<object>();

		private const string HookTypeName = "AutoTestEventHook";

		private const string HookFieldName = "OnEventPublished";

		public static bool IsAvailable => ResolveHookField() != null;

		public static bool IsSubscribed => s_listener != null;

		public static event Action<string, string> OnEvent;

		public static event Action<Type, object, string> OnEventDetailed;

		public static void Acquire(object owner)
		{
			if (owner != null)
			{
				s_owners.Add(owner);
				Subscribe();
			}
		}

		public static void Release(object owner)
		{
			if (owner != null)
			{
				s_owners.Remove(owner);
				if (s_owners.Count == 0)
				{
					Unsubscribe();
				}
			}
		}

		private static void Subscribe()
		{
			if (s_listener != null)
			{
				return;
			}
			FieldInfo fieldInfo = ResolveHookField();
			if (fieldInfo == null)
			{
				return;
			}
			try
			{
				s_listener = OnHostEventPublished;
				Action<Type, object, string> a = (Action<Type, object, string>)fieldInfo.GetValue(null);
				a = (Action<Type, object, string>)Delegate.Combine(a, s_listener);
				fieldInfo.SetValue(null, a);
			}
			catch (Exception ex)
			{
				s_listener = null;
				AutoTestLog.Warn("EventTap: failed to subscribe: " + ex.Message);
			}
		}

		private static void Unsubscribe()
		{
			if (s_hookField == null || s_listener == null)
			{
				s_listener = null;
				return;
			}
			try
			{
				Action<Type, object, string> source = (Action<Type, object, string>)s_hookField.GetValue(null);
				source = (Action<Type, object, string>)Delegate.Remove(source, s_listener);
				s_hookField.SetValue(null, source);
			}
			catch
			{
			}
			s_listener = null;
		}

		private static void OnHostEventPublished(Type eventType, object evt, string channel)
		{
			try
			{
				if (!(eventType == null))
				{
					OnEvent?.Invoke(eventType.Name, channel);
					OnEventDetailed?.Invoke(eventType, evt, channel);
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("EventTap: observer threw: " + ex.Message);
			}
		}

		private static FieldInfo ResolveHookField()
		{
			if (s_hookField != null)
			{
				return s_hookField;
			}
			if (s_hookResolveAttempted)
			{
				return null;
			}
			s_hookResolveAttempted = true;
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType("AutoTestEventHook");
				if (type != null)
				{
					break;
				}
			}
			if (type == null)
			{
				type = FindTypeByShortName("AutoTestEventHook");
			}
			if (type == null)
			{
				return null;
			}
			s_hookField = type.GetField("OnEventPublished", BindingFlags.Static | BindingFlags.Public);
			return s_hookField;
		}

		private static Type FindTypeByShortName(string shortName)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					types = ex.Types;
				}
				catch
				{
					continue;
				}
				if (types == null)
				{
					continue;
				}
				Type[] array = types;
				foreach (Type type in array)
				{
					if (type != null && type.Name == shortName)
					{
						return type;
					}
				}
			}
			return null;
		}
	}
}
