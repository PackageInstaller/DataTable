namespace Animancer
{
	public static class AnimancerReflection
	{
		public const BindingFlags AnyAccessBindings = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		public const BindingFlags InstanceBindings = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		public const BindingFlags StaticBindings = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		private static FieldInfo _DelegatesField;

		private static bool _GotDelegatesField;

		private static readonly Dictionary<Type, string> TypeNames = new Dictionary<Type, string>
		{
			{
				typeof(object),
				"object"
			},
			{
				typeof(void),
				"void"
			},
			{
				typeof(bool),
				"bool"
			},
			{
				typeof(byte),
				"byte"
			},
			{
				typeof(sbyte),
				"sbyte"
			},
			{
				typeof(char),
				"char"
			},
			{
				typeof(string),
				"string"
			},
			{
				typeof(short),
				"short"
			},
			{
				typeof(int),
				"int"
			},
			{
				typeof(long),
				"long"
			},
			{
				typeof(ushort),
				"ushort"
			},
			{
				typeof(uint),
				"uint"
			},
			{
				typeof(ulong),
				"ulong"
			},
			{
				typeof(float),
				"float"
			},
			{
				typeof(double),
				"double"
			},
			{
				typeof(decimal),
				"decimal"
			}
		};

		private static readonly Dictionary<Type, string> FullTypeNames = new Dictionary<Type, string>(TypeNames);

		public static object CreateDefaultInstance(Type type)
		{
			if (type == null || type.IsAbstract)
			{
				return null;
			}
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
			if (constructor != null)
			{
				return constructor.Invoke(null);
			}
			return FormatterServices.GetUninitializedObject(type);
		}

		public static T CreateDefaultInstance<T>()
		{
			return (T)CreateDefaultInstance(typeof(T));
		}

		public static TAttribute GetAttribute<TAttribute>(this ICustomAttributeProvider member, bool inherit = false) where TAttribute : class
		{
			Type typeFromHandle = typeof(TAttribute);
			if (!member.IsDefined(typeFromHandle, inherit))
			{
				return null;
			}
			return (TAttribute)member.GetCustomAttributes(typeFromHandle, inherit)[0];
		}

		[Obfuscation(Exclude = true)]
		public static object TryInvoke(object obj, string methodName, BindingFlags bindings = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy, Type[] parameterTypes = null, object[] parameters = null)
		{
			if (obj == null)
			{
				return null;
			}
			if (parameterTypes == null)
			{
				parameterTypes = Type.EmptyTypes;
			}
			return obj.GetType().GetMethod(methodName, bindings, null, parameterTypes, null)?.Invoke(obj, parameters);
		}

		public static string ToStringDetailed<T>(this T method, bool includeType = false) where T : Delegate
		{
			StringBuilder text = StringBuilderPool.Instance.Acquire();
			text.AppendDelegate(method, includeType);
			return text.ReleaseToString();
		}

		public static StringBuilder AppendDelegate<T>(this StringBuilder text, T method, bool includeType = false) where T : Delegate
		{
			Type type = ((method != null) ? method.GetType() : typeof(T));
			if (method == null)
			{
				if (!includeType)
				{
					return text.Append("Null");
				}
				return text.Append("Null(").Append(type.GetNameCS()).Append(')');
			}
			if (includeType)
			{
				text.Append(type.GetNameCS()).Append('(');
			}
			if (method.Target != null)
			{
				text.Append("Method: ");
			}
			text.Append(method.Method.DeclaringType.GetNameCS()).Append('.').Append(method.Method.Name);
			if (method.Target != null)
			{
				text.Append(", Target: '").Append(method.Target).Append("'");
			}
			if (includeType)
			{
				text.Append(')');
			}
			return text;
		}

		public static string GetFullName(MethodInfo method)
		{
			return method.DeclaringType.Name + "." + method.Name;
		}

		public static bool TryGetInvocationListNonAlloc(MulticastDelegate multicast, out Delegate[] delegates)
		{
			if ((object)multicast == null)
			{
				delegates = null;
				return false;
			}
			if (!_GotDelegatesField)
			{
				_GotDelegatesField = true;
				_DelegatesField = typeof(MulticastDelegate).GetField("delegates", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (_DelegatesField != null && _DelegatesField.FieldType != typeof(Delegate[]))
				{
					_DelegatesField = null;
				}
				if (_DelegatesField == null)
				{
					UnityEngine.Debug.LogError("Unable to find MulticastDelegate.delegates field.");
				}
			}
			if (_DelegatesField == null)
			{
				delegates = null;
				return false;
			}
			delegates = (Delegate[])_DelegatesField.GetValue(multicast);
			return true;
		}

		public static Delegate[] GetInvocationList(MulticastDelegate multicast)
		{
			if (!TryGetInvocationListNonAlloc(multicast, out var delegates) || delegates == null)
			{
				return multicast?.GetInvocationList();
			}
			return delegates;
		}

		public static string GetNameCS(this Type type, bool fullName = true)
		{
			if (type == null)
			{
				return "null";
			}
			Dictionary<Type, string> dictionary = (fullName ? FullTypeNames : TypeNames);
			if (dictionary.TryGetValue(type, out var value))
			{
				return value;
			}
			StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire();
			if (type.IsArray)
			{
				stringBuilder.Append(type.GetElementType().GetNameCS(fullName));
				stringBuilder.Append('[');
				int arrayRank = type.GetArrayRank();
				while (arrayRank-- > 1)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(']');
			}
			else if (type.IsPointer)
			{
				stringBuilder.Append(type.GetElementType().GetNameCS(fullName));
				stringBuilder.Append('*');
			}
			else if (type.IsGenericParameter)
			{
				stringBuilder.Append(type.Name);
			}
			else
			{
				Type underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType != null)
				{
					stringBuilder.Append(underlyingType.GetNameCS(fullName));
					stringBuilder.Append('?');
				}
				else
				{
					if (fullName && type.Namespace != null)
					{
						stringBuilder.Append(type.Namespace);
						stringBuilder.Append('.');
					}
					int skipGenericArguments = 0;
					if (type.DeclaringType != null)
					{
						int num = 1;
						Type declaringType = type.DeclaringType;
						while (declaringType.DeclaringType != null)
						{
							declaringType = declaringType.DeclaringType;
							num++;
						}
						while (num-- > 0)
						{
							declaringType = type;
							for (int num2 = num; num2 >= 0; num2--)
							{
								declaringType = declaringType.DeclaringType;
							}
							skipGenericArguments = AppendNameAndGenericArguments(stringBuilder, declaringType, fullName, skipGenericArguments);
							stringBuilder.Append('.');
						}
					}
					AppendNameAndGenericArguments(stringBuilder, type, fullName, skipGenericArguments);
				}
			}
			value = stringBuilder.ReleaseToString();
			dictionary.Add(type, value);
			return value;
		}

		public static int AppendNameAndGenericArguments(StringBuilder text, Type type, bool fullName = true, int skipGenericArguments = 0)
		{
			string name = type.Name;
			text.Append(name);
			if (type.IsGenericType)
			{
				int num = name.IndexOf('`');
				if (num >= 0)
				{
					text.Length -= name.Length - num;
					Type[] genericArguments = type.GetGenericArguments();
					if (skipGenericArguments < genericArguments.Length)
					{
						text.Append('<');
						Type type2 = genericArguments[skipGenericArguments];
						skipGenericArguments++;
						if (type2.IsGenericParameter)
						{
							while (skipGenericArguments < genericArguments.Length)
							{
								text.Append(',');
								skipGenericArguments++;
							}
						}
						else
						{
							text.Append(type2.GetNameCS(fullName));
							while (skipGenericArguments < genericArguments.Length)
							{
								text.Append(", ");
								text.Append(genericArguments[skipGenericArguments].GetNameCS(fullName));
								skipGenericArguments++;
							}
						}
						text.Append('>');
					}
				}
			}
			return skipGenericArguments;
		}
	}
}
