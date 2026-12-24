namespace Exceptionless.Extensions
{
	internal static class TypeExtensions
	{
		public static PropertyInfo[] GetPublicProperties(this Type type)
		{
			if (type.GetTypeInfo().IsInterface)
			{
				List<PropertyInfo> propertyInfos = new List<PropertyInfo>();
				List<Type> list = new List<Type>();
				Queue<Type> queue = new Queue<Type>();
				list.Add(type);
				queue.Enqueue(type);
				while (queue.Count > 0)
				{
					Type type2 = queue.Dequeue();
					Type[] interfaces = type2.GetInterfaces();
					foreach (Type item in interfaces)
					{
						if (!list.Contains(item))
						{
							list.Add(item);
							queue.Enqueue(item);
						}
					}
					IEnumerable<PropertyInfo> collection = from x in type2.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy)
						where !propertyInfos.Contains(x)
						select x;
					propertyInfos.InsertRange(0, collection);
				}
				return propertyInfos.ToArray();
			}
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy).ToArray();
		}

		public static object GetDefaultValue(this Type type)
		{
			if (type == null || type.IsNullable())
			{
				return null;
			}
			if (type == typeof(string))
			{
				return null;
			}
			if (type == typeof(bool))
			{
				return false;
			}
			if (type == typeof(byte))
			{
				return (byte)0;
			}
			if (type == typeof(char))
			{
				return '\0';
			}
			if (type == typeof(decimal))
			{
				return 0m;
			}
			if (type == typeof(double))
			{
				return 0.0;
			}
			if (type == typeof(float))
			{
				return 0f;
			}
			if (type == typeof(int))
			{
				return 0;
			}
			if (type == typeof(long))
			{
				return 0L;
			}
			if (type == typeof(sbyte))
			{
				return (sbyte)0;
			}
			if (type == typeof(uint))
			{
				return 0u;
			}
			if (type == typeof(ulong))
			{
				return 0uL;
			}
			if (type == typeof(ushort))
			{
				return (ushort)0;
			}
			TypeInfo typeInfo = type.GetTypeInfo();
			if (typeInfo.IsClass || typeInfo.IsInterface)
			{
				return null;
			}
			return Activator.CreateInstance(type);
		}

		public static bool IsNullable(this Type type)
		{
			TypeInfo typeInfo = type.GetTypeInfo();
			if (typeInfo.IsValueType)
			{
				return false;
			}
			if (typeInfo.IsGenericType)
			{
				return type.GetGenericTypeDefinition() == typeof(Nullable<>);
			}
			return false;
		}

		public static bool IsPrimitiveType(this Type type)
		{
			if (type.GetTypeInfo().IsPrimitive)
			{
				return true;
			}
			if (type == typeof(decimal) || type == typeof(string) || type == typeof(Guid) || type == typeof(TimeSpan) || type == typeof(Uri))
			{
				return true;
			}
			if (type.GetTypeInfo().IsEnum)
			{
				return true;
			}
			if (type.IsNullable())
			{
				return Nullable.GetUnderlyingType(type).IsPrimitiveType();
			}
			return false;
		}

		public static bool IsNumeric(this Type type)
		{
			if (type.IsArray)
			{
				return false;
			}
			if (!(type == typeof(sbyte)) && !(type == typeof(short)) && !(type == typeof(ushort)) && !(type == typeof(int)) && !(type == typeof(byte)) && !(type == typeof(uint)) && !(type == typeof(long)) && !(type == typeof(ulong)) && !(type == typeof(float)) && !(type == typeof(double)))
			{
				return type == typeof(decimal);
			}
			return true;
		}

		public static string GetTypeDisplayName(this Type type)
		{
			return TypeNameHelper.GetTypeDisplayName(type, fullName: true, includeGenericParameterNames: true);
		}
	}
}
