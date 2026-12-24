namespace VGame.Framework
{
	public class ReflectUtil
	{
		private static List<Type> s_userTypes;

		public static bool IsFrameworkOrEngineAssembly(Assembly asm)
		{
			if (WrappersManagerImpl.IsPatched(81))
			{
				return WrappersManagerImpl.GetPatch(81).__Gen_Wrap_22(asm);
			}
			if (asm == null)
			{
				return true;
			}
			string name = asm.GetName().Name;
			if (string.IsNullOrEmpty(name))
			{
				return true;
			}
			if (name == "mscorlib" || name == "netstandard")
			{
				return true;
			}
			if (name.StartsWith("System", StringComparison.Ordinal))
			{
				return true;
			}
			if (name.StartsWith("Microsoft", StringComparison.Ordinal))
			{
				return true;
			}
			if (name.StartsWith("Mono.", StringComparison.Ordinal) || name == "Mono")
			{
				return true;
			}
			if (name.StartsWith("Unity", StringComparison.Ordinal))
			{
				return true;
			}
			return false;
		}

		public static Type[] GetLoadableTypes(Assembly asm)
		{
			if (WrappersManagerImpl.IsPatched(82))
			{
				return WrappersManagerImpl.GetPatch(82).__Gen_Wrap_44(asm);
			}
			if (asm == null || asm.IsDynamic)
			{
				return Type.EmptyTypes;
			}
			try
			{
				return asm.GetTypes();
			}
			catch
			{
				return Type.EmptyTypes;
			}
		}

		public static List<Type> GetUserTypes()
		{
			if (WrappersManagerImpl.IsPatched(83))
			{
				return WrappersManagerImpl.GetPatch(83).__Gen_Wrap_45();
			}
			if (s_userTypes != null)
			{
				return s_userTypes;
			}
			List<Type> list = new List<Type>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly asm in assemblies)
			{
				if (!IsFrameworkOrEngineAssembly(asm))
				{
					list.AddRange(GetLoadableTypes(asm));
				}
			}
			s_userTypes = list;
			return list;
		}

		public static Type GetType(string typeName)
		{
			if (WrappersManagerImpl.IsPatched(84))
			{
				return WrappersManagerImpl.GetPatch(84).__Gen_Wrap_46(typeName);
			}
			Type type = Type.GetType(typeName);
			if (type != null)
			{
				return type;
			}
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType(typeName);
				if (type != null)
				{
					return type;
				}
			}
			return null;
		}

		public static T ChangeType<T>(object obj)
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle.IsPrimitive)
			{
				return (T)Convert.ChangeType(obj, typeFromHandle);
			}
			return (T)obj;
		}

		public static object ChangeType(object value, Type type)
		{
			if (WrappersManagerImpl.IsPatched(85))
			{
				return WrappersManagerImpl.GetPatch(85).__Gen_Wrap_42(value, type);
			}
			if (value == null)
			{
				return null;
			}
			if (type == value.GetType())
			{
				return value;
			}
			if (type.IsEnum)
			{
				if (value is string)
				{
					return Enum.Parse(type, value as string);
				}
				return Enum.ToObject(type, value);
			}
			if (!type.IsInterface && type.IsGenericType)
			{
				Type type2 = type.GetGenericArguments()[0];
				object obj = ChangeType(value, type2);
				return Activator.CreateInstance(type, obj);
			}
			if (value is string && type == typeof(Guid))
			{
				return new Guid(value as string);
			}
			if (value is string && type == typeof(System.Version))
			{
				return new System.Version(value as string);
			}
			if (!(value is IConvertible))
			{
				return value;
			}
			return Convert.ChangeType(value, type);
		}

		public static bool AreTypeArgumentsValid(Type genericTypeDefinition, Type typeArgument)
		{
			if (WrappersManagerImpl.IsPatched(86))
			{
				return WrappersManagerImpl.GetPatch(86).__Gen_Wrap_14(genericTypeDefinition, typeArgument);
			}
			if (!genericTypeDefinition.IsGenericTypeDefinition)
			{
				throw new ArgumentException("The provided type must be a generic type definition.");
			}
			Type[] genericArguments = genericTypeDefinition.GetGenericArguments();
			if (genericArguments.Length == 0)
			{
				return false;
			}
			Type type = genericArguments[0];
			GenericParameterAttributes genericParameterAttributes = type.GenericParameterAttributes;
			if (genericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint) && typeArgument.IsValueType)
			{
				return false;
			}
			if (genericParameterAttributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint) && !typeArgument.IsValueType)
			{
				return false;
			}
			if (genericParameterAttributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) && !typeArgument.IsValueType && typeArgument.GetConstructor(Type.EmptyTypes) == null)
			{
				return false;
			}
			Type[] genericParameterConstraints = type.GetGenericParameterConstraints();
			foreach (Type type2 in genericParameterConstraints)
			{
				if (type2.IsGenericType && type2.ContainsGenericParameters)
				{
					if (!type2.GetGenericTypeDefinition().MakeGenericType(typeArgument).IsAssignableFrom(typeArgument))
					{
						return false;
					}
				}
				else if (!type2.IsAssignableFrom(typeArgument))
				{
					return false;
				}
			}
			return true;
		}

		public static T GetMember<T>(Type type, object instance, string memberName)
		{
			FieldInfo fieldInfo = null;
			PropertyInfo propertyInfo = null;
			if (GetMemberInfo(type, memberName, out fieldInfo, out propertyInfo))
			{
				object obj = null;
				if (fieldInfo != null)
				{
					obj = (T)fieldInfo.GetValue(instance);
				}
				else if (propertyInfo != null)
				{
					obj = (T)propertyInfo.GetValue(instance, null);
				}
				return (T)obj;
			}
			throw new Exception(type.FullName + "can not find member: " + memberName);
		}

		public static T GetMember<T>(object instance, string memberName)
		{
			return GetMember<T>(instance.GetType(), instance, memberName);
		}

		[IDTag(0)]
		public static object GetMember(Type type, object instance, string memberName)
		{
			if (WrappersManagerImpl.IsPatched(87))
			{
				return WrappersManagerImpl.GetPatch(87).__Gen_Wrap_48(type, instance, memberName);
			}
			FieldInfo fieldInfo = null;
			PropertyInfo propertyInfo = null;
			if (GetMemberInfo(type, memberName, out fieldInfo, out propertyInfo))
			{
				object result = null;
				if (fieldInfo != null)
				{
					result = fieldInfo.GetValue(instance);
				}
				else if (propertyInfo != null)
				{
					result = propertyInfo.GetValue(instance, null);
				}
				return result;
			}
			throw new Exception(type.FullName + "can not find member: " + memberName);
		}

		[IDTag(1)]
		public static object GetMember(object instance, string memberName)
		{
			if (WrappersManagerImpl.IsPatched(89))
			{
				return WrappersManagerImpl.GetPatch(89).__Gen_Wrap_42(instance, memberName);
			}
			return GetMember(instance.GetType(), instance, memberName);
		}

		[IDTag(0)]
		public static void SetMember(Type type, object target, string memberName, object value)
		{
			if (WrappersManagerImpl.IsPatched(90))
			{
				WrappersManagerImpl.GetPatch(90).__Gen_Wrap_49(type, target, memberName, value);
				return;
			}
			FieldInfo fieldInfo = null;
			PropertyInfo propertyInfo = null;
			if (GetMemberInfo(type, memberName, out fieldInfo, out propertyInfo))
			{
				if (fieldInfo != null)
				{
					fieldInfo.SetValue(target, value);
				}
				else if (propertyInfo != null)
				{
					propertyInfo.SetValue(target, value, null);
				}
				return;
			}
			throw new Exception(type.FullName + "can not find member: " + memberName);
		}

		[IDTag(1)]
		public static void SetMember(object instance, string memberName, object value)
		{
			if (WrappersManagerImpl.IsPatched(91))
			{
				WrappersManagerImpl.GetPatch(91).__Gen_Wrap_33(instance, memberName, value);
			}
			else
			{
				SetMember(instance.GetType(), instance, memberName, value);
			}
		}

		public static T Invoke<T>(Type type, object target, string methodName, params object[] parameters)
		{
			MethodInfo methodInfo = null;
			if (GetMethodInfo(type, methodName, out methodInfo))
			{
				return (T)methodInfo.Invoke(target, parameters);
			}
			throw new Exception(type.FullName + "can not find method: " + methodName);
		}

		public static T Invoke<T>(object instance, string methodName, params object[] parameters)
		{
			return Invoke<T>(instance.GetType(), instance, methodName, parameters);
		}

		public static T Invoke<T>(Type type, object instance, string methodName, Type[] paramTypes, object[] parameters)
		{
			MethodInfo methodInfo = null;
			if (GetMethodInfo(type, methodName, paramTypes, out methodInfo))
			{
				return (T)methodInfo.Invoke(instance, parameters);
			}
			throw new Exception(type.FullName + "can not find method: " + methodName);
		}

		public static T Invoke<T>(object instance, string methodName, Type[] paramTypes, object[] parameters)
		{
			return Invoke<T>(instance.GetType(), instance, methodName, paramTypes, parameters);
		}

		[IDTag(0)]
		public static object Invoke(Type type, object instance, string methodName, params object[] parameters)
		{
			if (WrappersManagerImpl.IsPatched(92))
			{
				return WrappersManagerImpl.GetPatch(92).__Gen_Wrap_51(type, instance, methodName, parameters);
			}
			MethodInfo methodInfo = null;
			if (GetMethodInfo(type, methodName, out methodInfo))
			{
				return methodInfo.Invoke(instance, parameters);
			}
			throw new Exception(type.FullName + "can not find method: " + methodName);
		}

		[IDTag(1)]
		public static object Invoke(object instance, string methodName, params object[] parameters)
		{
			if (WrappersManagerImpl.IsPatched(94))
			{
				return WrappersManagerImpl.GetPatch(94).__Gen_Wrap_48(instance, methodName, parameters);
			}
			return Invoke(instance.GetType(), instance, methodName, parameters);
		}

		[IDTag(2)]
		public static object Invoke(Type type, object instance, string methodName, Type[] paramTypes, object[] parameters)
		{
			if (WrappersManagerImpl.IsPatched(95))
			{
				return WrappersManagerImpl.GetPatch(95).__Gen_Wrap_53(type, instance, methodName, paramTypes, parameters);
			}
			MethodInfo methodInfo = null;
			if (GetMethodInfo(type, methodName, paramTypes, out methodInfo))
			{
				return methodInfo.Invoke(instance, parameters);
			}
			throw new Exception(type.FullName + "can not find method: " + methodName);
		}

		[IDTag(3)]
		public static object Invoke(object instance, string methodName, Type[] paramTypes, object[] parameters)
		{
			if (WrappersManagerImpl.IsPatched(97))
			{
				return WrappersManagerImpl.GetPatch(97).__Gen_Wrap_51(instance, methodName, paramTypes, parameters);
			}
			return Invoke(instance.GetType(), instance, methodName, paramTypes, parameters);
		}

		private static bool GetMemberInfo(Type type, string memberName, out FieldInfo fieldInfo, out PropertyInfo propertyInfo)
		{
			if (WrappersManagerImpl.IsPatched(88))
			{
				return WrappersManagerImpl.GetPatch(88).__Gen_Wrap_47(type, memberName, out fieldInfo, out propertyInfo);
			}
			fieldInfo = null;
			propertyInfo = null;
			fieldInfo = type.GetField(memberName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (fieldInfo != null)
			{
				return true;
			}
			propertyInfo = type.GetProperty(memberName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (propertyInfo != null)
			{
				return true;
			}
			if (type.BaseType != null)
			{
				return GetMemberInfo(type.BaseType, memberName, out fieldInfo, out propertyInfo);
			}
			return false;
		}

		[IDTag(1)]
		private static bool GetMethodInfo(Type type, string methodName, Type[] types, out MethodInfo methodInfo)
		{
			if (WrappersManagerImpl.IsPatched(96))
			{
				return WrappersManagerImpl.GetPatch(96).__Gen_Wrap_52(type, methodName, types, out methodInfo);
			}
			methodInfo = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, types, null);
			if (methodInfo != null)
			{
				return true;
			}
			if (type.BaseType != null)
			{
				return GetMethodInfo(type.BaseType, methodName, types, out methodInfo);
			}
			return false;
		}

		[IDTag(0)]
		private static bool GetMethodInfo(Type type, string methodName, out MethodInfo methodInfo)
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				return WrappersManagerImpl.GetPatch(93).__Gen_Wrap_50(type, methodName, out methodInfo);
			}
			methodInfo = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (methodInfo != null)
			{
				return true;
			}
			if (type.BaseType != null)
			{
				return GetMethodInfo(type.BaseType, methodName, out methodInfo);
			}
			return false;
		}

		public static FieldInfo GetFieldInfo(Type type, string fieldName)
		{
			if (WrappersManagerImpl.IsPatched(98))
			{
				return WrappersManagerImpl.GetPatch(98).__Gen_Wrap_54(type, fieldName);
			}
			FieldInfo fieldInfo = null;
			while (type != null)
			{
				fieldInfo = type.GetField(fieldName);
				if (fieldInfo != null)
				{
					return fieldInfo;
				}
				type = type.BaseType;
			}
			return fieldInfo;
		}

		[IDTag(0)]
		public static object GetFieldValue(object instance, string fieldName)
		{
			if (WrappersManagerImpl.IsPatched(99))
			{
				return WrappersManagerImpl.GetPatch(99).__Gen_Wrap_42(instance, fieldName);
			}
			FieldInfo fieldInfo = GetFieldInfo(instance.GetType(), fieldName);
			if (fieldInfo != null)
			{
				return fieldInfo.GetValue(instance);
			}
			return null;
		}

		[IDTag(1)]
		public static object GetFieldValue(Type type, object instance, string fieldName)
		{
			if (WrappersManagerImpl.IsPatched(100))
			{
				return WrappersManagerImpl.GetPatch(100).__Gen_Wrap_48(type, instance, fieldName);
			}
			FieldInfo fieldInfo = GetFieldInfo(type, fieldName);
			if (fieldInfo != null)
			{
				return fieldInfo.GetValue(instance);
			}
			return null;
		}

		[IDTag(0)]
		public static void SetFieldValue(object instance, string fieldName, object value)
		{
			if (WrappersManagerImpl.IsPatched(101))
			{
				WrappersManagerImpl.GetPatch(101).__Gen_Wrap_33(instance, fieldName, value);
				return;
			}
			FieldInfo fieldInfo = GetFieldInfo(instance.GetType(), fieldName);
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(instance, value);
			}
		}

		[IDTag(1)]
		public static void SetFieldValue(Type type, object instance, string fieldName, object value)
		{
			if (WrappersManagerImpl.IsPatched(102))
			{
				WrappersManagerImpl.GetPatch(102).__Gen_Wrap_49(type, instance, fieldName, value);
				return;
			}
			FieldInfo fieldInfo = GetFieldInfo(type, fieldName);
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(instance, value);
			}
		}

		public static PropertyInfo GetPropertyInfo(Type type, string propertyName)
		{
			if (WrappersManagerImpl.IsPatched(103))
			{
				return WrappersManagerImpl.GetPatch(103).__Gen_Wrap_55(type, propertyName);
			}
			PropertyInfo propertyInfo = null;
			while (type != null)
			{
				propertyInfo = type.GetProperty(propertyName);
				if (propertyInfo != null)
				{
					return propertyInfo;
				}
				type = type.BaseType;
			}
			return propertyInfo;
		}

		[IDTag(0)]
		public static object GetPropertyValue(object instance, string fieldName)
		{
			if (WrappersManagerImpl.IsPatched(104))
			{
				return WrappersManagerImpl.GetPatch(104).__Gen_Wrap_42(instance, fieldName);
			}
			PropertyInfo propertyInfo = GetPropertyInfo(instance.GetType(), fieldName);
			if (propertyInfo != null)
			{
				return propertyInfo.GetValue(instance, null);
			}
			return null;
		}

		[IDTag(1)]
		public static object GetPropertyValue(Type type, object instance, string fieldName)
		{
			if (WrappersManagerImpl.IsPatched(105))
			{
				return WrappersManagerImpl.GetPatch(105).__Gen_Wrap_48(type, instance, fieldName);
			}
			PropertyInfo propertyInfo = GetPropertyInfo(type, fieldName);
			if (propertyInfo != null)
			{
				return propertyInfo.GetValue(instance, null);
			}
			return null;
		}

		public static void SetPropertyValue(Type type, object instance, string fieldName, object value)
		{
			if (WrappersManagerImpl.IsPatched(106))
			{
				WrappersManagerImpl.GetPatch(106).__Gen_Wrap_49(type, instance, fieldName, value);
				return;
			}
			PropertyInfo propertyInfo = GetPropertyInfo(type, fieldName);
			if (propertyInfo != null)
			{
				propertyInfo.SetValue(instance, value, null);
			}
		}

		public static T[] CreateArray<T>(int len)
		{
			T[] array = Array.CreateInstance(typeof(T), len) as T[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (T)Activator.CreateInstance(typeof(T));
			}
			return array;
		}

		public static Array CreateArray(Type type, int len)
		{
			if (WrappersManagerImpl.IsPatched(107))
			{
				return WrappersManagerImpl.GetPatch(107).__Gen_Wrap_56(type, len);
			}
			Array array = Array.CreateInstance(type, len);
			for (int i = 0; i < array.Length; i++)
			{
				array.SetValue(Activator.CreateInstance(type), i);
			}
			return array;
		}

		public static object CreateList(Type itemType)
		{
			if (WrappersManagerImpl.IsPatched(108))
			{
				return WrappersManagerImpl.GetPatch(108).__Gen_Wrap_57(itemType);
			}
			return Activator.CreateInstance(typeof(List<>).MakeGenericType(itemType));
		}
	}
}
