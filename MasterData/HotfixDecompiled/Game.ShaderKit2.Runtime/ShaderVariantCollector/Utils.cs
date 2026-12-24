namespace ShaderVariantCollector
{
	public static class Utils
	{
		private static DateTime _epoch;

		private static long _epochTicks;

		private static Stopwatch _globalTimer;

		private static long _startupTicksMS;

		public static readonly object[] boxedEmpty;

		static Utils()
		{
			_epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			_epochTicks = _epoch.Ticks;
			_globalTimer = new Stopwatch();
			_startupTicksMS = NowUnixTimeMS();
			boxedEmpty = new object[0];
			_startupTicksMS = NowUnixTimeMS();
			_globalTimer.Start();
		}

		public static long NowUnixTimeMS()
		{
			if (WrappersManagerImpl.IsPatched(118))
			{
				return WrappersManagerImpl.GetPatch(118).__Gen_Wrap_54();
			}
			return (DateTime.UtcNow.Ticks - _epochTicks) / 10000;
		}

		public static int GetSystemTicksMS()
		{
			if (WrappersManagerImpl.IsPatched(119))
			{
				return WrappersManagerImpl.GetPatch(119).__Gen_Wrap_16();
			}
			return (int)_globalTimer.ElapsedMilliseconds;
		}

		public static Type FindTypeInAssembly(string typeName, Assembly assembly = null)
		{
			if (WrappersManagerImpl.IsPatched(120))
			{
				return WrappersManagerImpl.GetPatch(120).__Gen_Wrap_55(typeName, assembly);
			}
			Type type = null;
			if (assembly == null)
			{
				type = Type.GetType(typeName, throwOnError: false);
			}
			if (type == null && assembly != null)
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type2 in types)
				{
					if (type2.FullName == typeName)
					{
						type = type2;
						break;
					}
				}
			}
			if (type == null)
			{
				UnityEngine.Debug.LogWarningFormat("FindType( \"{0}\", \"{1}\" ) failed!", typeName, (assembly != null) ? assembly.FullName : "--");
			}
			return type;
		}

		public static Type FindType(string typeName, string assemblyName = null)
		{
			if (WrappersManagerImpl.IsPatched(121))
			{
				return WrappersManagerImpl.GetPatch(121).__Gen_Wrap_55(typeName, assemblyName);
			}
			Type type = null;
			try
			{
				if (string.IsNullOrEmpty(assemblyName))
				{
					type = Type.GetType(typeName, throwOnError: false);
				}
				if (type == null)
				{
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					foreach (Assembly assembly in assemblies)
					{
						if (!string.IsNullOrEmpty(assemblyName) && !(assembly.GetName().Name == assemblyName))
						{
							continue;
						}
						Type[] types = assembly.GetTypes();
						foreach (Type type2 in types)
						{
							if (type2.FullName == typeName)
							{
								type = type2;
								goto end_IL_00a4;
							}
						}
						continue;
						end_IL_00a4:
						break;
					}
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				Exception[] loaderExceptions = ex.LoaderExceptions;
				for (int k = 0; k < loaderExceptions.Length; k++)
				{
					UnityEngine.Debug.LogError(loaderExceptions[k].Message);
				}
			}
			if (type == null)
			{
				UnityEngine.Debug.LogWarningFormat("FindType( \"{0}\", \"{1}\" ) failed!", typeName, assemblyName ?? string.Empty);
			}
			return type;
		}

		[IDTag(0)]
		public static object RflxGetValue(string typeName, string memberName, string assemblyName = null)
		{
			if (WrappersManagerImpl.IsPatched(122))
			{
				return WrappersManagerImpl.GetPatch(122).__Gen_Wrap_56(typeName, memberName, assemblyName);
			}
			object obj = null;
			Type type = FindType(typeName, assemblyName);
			if (type != null)
			{
				MemberInfo[] members = type.GetMembers(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				int i = 0;
				for (int num = members.Length; i < num; i++)
				{
					if (obj != null)
					{
						break;
					}
					MemberInfo memberInfo = members[i];
					if ((memberInfo.MemberType != MemberTypes.Field && memberInfo.MemberType != MemberTypes.Property) || !(memberInfo.Name == memberName))
					{
						continue;
					}
					PropertyInfo propertyInfo = memberInfo as PropertyInfo;
					if (propertyInfo != null)
					{
						obj = propertyInfo.GetValue(null, null);
						continue;
					}
					FieldInfo fieldInfo = memberInfo as FieldInfo;
					if (fieldInfo != null)
					{
						obj = fieldInfo.GetValue(null);
					}
				}
			}
			if (obj == null)
			{
				UnityEngine.Debug.LogErrorFormat("RflxGetValue( \"{0}\", \"{1}\", \"{2}\" ) failed!", typeName, memberName, assemblyName ?? string.Empty);
			}
			return obj;
		}

		[IDTag(0)]
		public static bool RflxSetValue(string typeName, string memberName, object value, string assemblyName = null)
		{
			if (WrappersManagerImpl.IsPatched(123))
			{
				return WrappersManagerImpl.GetPatch(123).__Gen_Wrap_57(typeName, memberName, value, assemblyName);
			}
			Type type = FindType(typeName, assemblyName);
			if (type != null)
			{
				MemberInfo[] members = type.GetMembers(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MemberInfo memberInfo in members)
				{
					if ((memberInfo.MemberType != MemberTypes.Field && memberInfo.MemberType != MemberTypes.Property) || !(memberInfo.Name == memberName))
					{
						continue;
					}
					PropertyInfo propertyInfo = memberInfo as PropertyInfo;
					if (propertyInfo != null)
					{
						propertyInfo.SetValue(null, value, null);
						return true;
					}
					FieldInfo fieldInfo = memberInfo as FieldInfo;
					if (fieldInfo != null)
					{
						if (!fieldInfo.IsLiteral && !fieldInfo.IsInitOnly)
						{
							fieldInfo.SetValue(null, value);
							return true;
						}
						return false;
					}
				}
			}
			UnityEngine.Debug.LogErrorFormat("RflxSetValue( \"{0}\", \"{1}\", {2}, \"{3}\" ) failed!", typeName, memberName, (value != null) ? value : "null", assemblyName ?? string.Empty);
			return false;
		}

		[IDTag(1)]
		public static object RflxGetValue(Type type, string memberName, object owner = null)
		{
			if (WrappersManagerImpl.IsPatched(124))
			{
				return WrappersManagerImpl.GetPatch(124).__Gen_Wrap_56(type, memberName, owner);
			}
			object obj = null;
			if (type != null || owner != null)
			{
				BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
				if (type == null)
				{
					type = owner.GetType();
					bindingFlags |= BindingFlags.Instance;
				}
				else
				{
					owner = null;
					bindingFlags |= BindingFlags.Static;
				}
				MemberInfo[] members = type.GetMembers(bindingFlags);
				int i = 0;
				for (int num = members.Length; i < num; i++)
				{
					if (obj != null)
					{
						break;
					}
					MemberInfo memberInfo = members[i];
					if ((memberInfo.MemberType != MemberTypes.Field && memberInfo.MemberType != MemberTypes.Property) || !(memberInfo.Name == memberName))
					{
						continue;
					}
					PropertyInfo propertyInfo = memberInfo as PropertyInfo;
					if (propertyInfo != null)
					{
						obj = propertyInfo.GetValue(owner, null);
						continue;
					}
					FieldInfo fieldInfo = memberInfo as FieldInfo;
					if (fieldInfo != null)
					{
						obj = fieldInfo.GetValue(owner);
					}
				}
			}
			if (obj == null)
			{
				UnityEngine.Debug.LogErrorFormat("RflxGetValue( \"{0}\", \"{1}\", \"{2}\" ) failed!", (type != null) ? type.FullName : "null", memberName, owner ?? "null");
			}
			return obj;
		}

		[IDTag(1)]
		public static bool RflxSetValue(Type type, string memberName, object value, object owner = null)
		{
			if (WrappersManagerImpl.IsPatched(125))
			{
				return WrappersManagerImpl.GetPatch(125).__Gen_Wrap_57(type, memberName, value, owner);
			}
			if (type != null || owner != null)
			{
				BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
				if (type == null)
				{
					type = owner.GetType();
					bindingFlags |= BindingFlags.Instance;
				}
				else
				{
					owner = null;
					bindingFlags |= BindingFlags.Static;
				}
				MemberInfo[] members = type.GetMembers(bindingFlags);
				foreach (MemberInfo memberInfo in members)
				{
					if ((memberInfo.MemberType == MemberTypes.Field || memberInfo.MemberType == MemberTypes.Property) && memberInfo.Name == memberName)
					{
						PropertyInfo propertyInfo = memberInfo as PropertyInfo;
						if (propertyInfo != null)
						{
							propertyInfo.SetValue(owner, value, null);
							return true;
						}
						FieldInfo fieldInfo = memberInfo as FieldInfo;
						if (fieldInfo != null && !fieldInfo.IsLiteral && !fieldInfo.IsInitOnly)
						{
							fieldInfo.SetValue(owner, value);
							return true;
						}
					}
				}
			}
			UnityEngine.Debug.LogErrorFormat("RflxSetValue( \"{0}\", \"{1}\", {2} ) failed!", (type != null) ? type.FullName : "null", memberName, value ?? "null", owner ?? "null");
			return false;
		}

		[IDTag(0)]
		public static object RflxStaticCall(string typeName, string funcName, object[] parameters = null, string assemblyName = null)
		{
			if (WrappersManagerImpl.IsPatched(126))
			{
				return WrappersManagerImpl.GetPatch(126).__Gen_Wrap_58(typeName, funcName, parameters, assemblyName);
			}
			Type type = FindType(typeName, assemblyName);
			if (type != null)
			{
				MethodInfo method = type.GetMethod(funcName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					return method.Invoke(null, parameters ?? boxedEmpty);
				}
			}
			UnityEngine.Debug.LogErrorFormat("RflxStaticCall( \"{0}\", \"{1}\", {2}, \"{3}\" ) failed!", typeName, funcName, parameters ?? boxedEmpty, assemblyName ?? string.Empty);
			return null;
		}

		[IDTag(1)]
		public static object RflxStaticCall(Type type, string funcName, object[] parameters = null)
		{
			if (WrappersManagerImpl.IsPatched(127))
			{
				return WrappersManagerImpl.GetPatch(127).__Gen_Wrap_56(type, funcName, parameters);
			}
			if (type != null)
			{
				MethodInfo method = type.GetMethod(funcName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					return method.Invoke(null, parameters ?? boxedEmpty);
				}
			}
			UnityEngine.Debug.LogErrorFormat("RflxStaticCall( \"{0}\", \"{1}\", {2} ) failed!", (type != null) ? type.FullName : "null", funcName, parameters ?? boxedEmpty);
			return null;
		}

		public static object RflxCall(object owner, string funcName, object[] parameters = null)
		{
			if (WrappersManagerImpl.IsPatched(128))
			{
				return WrappersManagerImpl.GetPatch(128).__Gen_Wrap_56(owner, funcName, parameters);
			}
			if (owner != null)
			{
				MethodInfo method = owner.GetType().GetMethod(funcName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					return method.Invoke(owner, parameters ?? boxedEmpty);
				}
				UnityEngine.Debug.LogErrorFormat("RflxCall( \"{0}\", \"{1}\", {2} ) failed!", owner.GetType().FullName, funcName, parameters ?? boxedEmpty);
			}
			return null;
		}

		public static void Swap<T>(ref T a, ref T b)
		{
			T val = b;
			b = a;
			a = val;
		}

		public static bool Swap<T>(IList<T> list, int a, int b)
		{
			if (a != b && a < list.Count && b < list.Count && a >= 0 && b >= 0)
			{
				T value = list[b];
				list[b] = list[a];
				list[a] = value;
				return true;
			}
			return false;
		}
	}
}
