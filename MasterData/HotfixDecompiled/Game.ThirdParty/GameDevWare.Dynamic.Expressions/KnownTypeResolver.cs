namespace GameDevWare.Dynamic.Expressions
{
	public class KnownTypeResolver : ITypeResolver
	{
		public static readonly KnownTypeResolver Default;

		private static readonly HashSet<Type> BuildInTypes;

		private static readonly string ArrayName;

		private static readonly string ArrayFullName;

		private readonly Dictionary<string, List<Type>> knownTypesByFullName;

		private readonly Dictionary<string, List<Type>> knownTypesByName;

		private readonly HashSet<Type> knownTypes;

		private readonly ITypeResolver otherTypeResolver;

		static KnownTypeResolver()
		{
			BuildInTypes = new HashSet<Type>
			{
				typeof(object),
				typeof(bool),
				typeof(char),
				typeof(sbyte),
				typeof(byte),
				typeof(short),
				typeof(ushort),
				typeof(int),
				typeof(uint),
				typeof(long),
				typeof(ulong),
				typeof(float),
				typeof(double),
				typeof(decimal),
				typeof(DateTime),
				typeof(TimeSpan),
				typeof(string),
				typeof(Math),
				typeof(Array),
				typeof(Nullable<>),
				typeof(Func<>),
				typeof(Func<, >),
				typeof(Func<, , >),
				typeof(Func<, , , >),
				typeof(Func<, , , , >)
			};
			Default = new KnownTypeResolver();
			ArrayName = typeof(Array).Name + "`1";
			ArrayFullName = typeof(Array).FullName + "`1";
		}

		public KnownTypeResolver(params Type[] knownTypes)
			: this((IEnumerable<Type>)knownTypes)
		{
		}

		public KnownTypeResolver(IEnumerable<Type> knownTypes)
			: this(knownTypes, null, TypeDiscoveryOptions.All)
		{
		}

		public KnownTypeResolver(IEnumerable<Type> knownTypes, ITypeResolver otherTypeResolver)
			: this(knownTypes, otherTypeResolver, TypeDiscoveryOptions.All)
		{
		}

		public KnownTypeResolver(IEnumerable<Type> knownTypes, ITypeResolver otherTypeResolver, TypeDiscoveryOptions options)
		{
			if (knownTypes == null)
			{
				knownTypes = Type.EmptyTypes;
			}
			knownTypesByFullName = new Dictionary<string, List<Type>>(StringComparer.Ordinal);
			knownTypesByName = new Dictionary<string, List<Type>>(StringComparer.Ordinal);
			this.knownTypes = GetKnownTypes(knownTypes, null, options);
			foreach (Type knownType in this.knownTypes)
			{
				string[] typeNames = NameUtils.GetTypeNames(knownType);
				foreach (string key in typeNames)
				{
					List<Type> value = null;
					if (!knownTypesByName.TryGetValue(key, out value))
					{
						knownTypesByName.Add(key, value = new List<Type>());
					}
					value.Add(knownType);
				}
				typeNames = NameUtils.GetTypeFullNames(knownType);
				foreach (string key2 in typeNames)
				{
					List<Type> value2 = null;
					if (!knownTypesByFullName.TryGetValue(key2, out value2))
					{
						knownTypesByFullName.Add(key2, value2 = new List<Type>());
					}
					value2.Add(knownType);
				}
			}
			this.otherTypeResolver = otherTypeResolver;
		}

		public bool TryGetType(TypeReference typeReference, out Type foundType)
		{
			foundType = null;
			int num = 0;
			bool flag = typeReference.TypeArguments.Count > 0;
			List<Type> value = null;
			if (knownTypesByFullName.TryGetValue(typeReference.FullName, out value))
			{
				foreach (Type item in value)
				{
					if (flag == item.IsGenericType && (!flag || item.GetGenericArguments().Length == typeReference.TypeArguments.Count))
					{
						if (foundType != item)
						{
							num++;
						}
						foundType = item;
					}
				}
			}
			if (knownTypesByName.TryGetValue(typeReference.FullName, out value))
			{
				foreach (Type item2 in value)
				{
					if (flag == item2.IsGenericType && (!flag || item2.GetGenericArguments().Length == typeReference.TypeArguments.Count))
					{
						if (foundType != item2)
						{
							num++;
						}
						foundType = item2;
					}
				}
			}
			if (foundType == null && (string.Equals(typeReference.FullName, ArrayFullName, StringComparison.Ordinal) || string.Equals(typeReference.Name, ArrayName, StringComparison.Ordinal)))
			{
				foundType = typeof(Array);
				num = 1;
			}
			if (foundType == null && otherTypeResolver != null)
			{
				otherTypeResolver.TryGetType(typeReference, out foundType);
				num = ((foundType != null) ? 1 : 0);
			}
			if (num != 1)
			{
				foundType = null;
				return false;
			}
			if (foundType == typeof(Array))
			{
				if (typeReference.TypeArguments.Count == 1)
				{
					Type foundType2 = null;
					if (!TryGetType(typeReference.TypeArguments[0], out foundType2))
					{
						return false;
					}
					foundType = foundType2.MakeArrayType();
					return true;
				}
				if (typeReference.TypeArguments.Count == 0)
				{
					return true;
				}
				foundType = null;
			}
			else if (foundType != null && typeReference.TypeArguments.Count > 0)
			{
				Type[] array = null;
				if (foundType.IsGenericType && (array = foundType.GetGenericArguments()).Length == typeReference.TypeArguments.Count)
				{
					Type[] array2 = new Type[array.Length];
					bool flag2 = true;
					bool flag3 = true;
					for (int i = 0; i < array2.Length; i++)
					{
						TypeReference typeReference2 = typeReference.TypeArguments[i];
						if (typeReference2 == TypeReference.Empty)
						{
							array2[i] = array[i];
						}
						else if (TryGetType(typeReference2, out array2[i]))
						{
							flag3 = false;
						}
						else
						{
							flag2 = false;
						}
					}
					if (!foundType.IsGenericTypeDefinition)
					{
						foundType = foundType.GetGenericTypeDefinition() ?? foundType;
					}
					if (flag2)
					{
						foundType = (flag3 ? foundType : foundType.MakeGenericType(array2));
						return true;
					}
				}
				foundType = null;
			}
			return foundType != null;
		}

		public bool IsKnownType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!knownTypes.Contains(type))
			{
				if (otherTypeResolver != null)
				{
					return otherTypeResolver.IsKnownType(type);
				}
				return false;
			}
			return true;
		}

		private static HashSet<Type> GetKnownTypes(IEnumerable<Type> types, HashSet<Type> collection, TypeDiscoveryOptions options)
		{
			HashSet<Type> hashSet = collection ?? new HashSet<Type>(BuildInTypes);
			foreach (Type type2 in types)
			{
				Type[] types2 = Type.EmptyTypes;
				Type type = type2;
				if (type.HasElementType)
				{
					type = type.GetElementType() ?? type;
				}
				if (type.IsGenericType)
				{
					types2 = type.GetGenericArguments();
					type = type.GetGenericTypeDefinition() ?? type;
				}
				if (type.IsGenericParameter)
				{
					continue;
				}
				bool flag = !hashSet.Add(type);
				if (type.IsGenericType && (options & TypeDiscoveryOptions.GenericArguments) != 0)
				{
					GetKnownTypes(types2, hashSet, options);
				}
				if (flag)
				{
					continue;
				}
				if ((options & TypeDiscoveryOptions.Interfaces) != 0)
				{
					GetKnownTypes(type.GetInterfaces(), hashSet, options);
				}
				if ((options & TypeDiscoveryOptions.KnownTypes) != 0)
				{
					GetKnownTypes(from ExpressionKnownTypeAttribute a in type.GetCustomAttributes(typeof(ExpressionKnownTypeAttribute), inherit: true)
						select a.Type, hashSet, options);
				}
				if ((options & TypeDiscoveryOptions.DeclaringTypes) == 0)
				{
					continue;
				}
				List<Type> list = null;
				Type declaringType = type.DeclaringType;
				while (declaringType != null)
				{
					if (list == null)
					{
						list = new List<Type>(10);
					}
					list.Add(declaringType);
					declaringType = declaringType.DeclaringType;
				}
				if (list != null)
				{
					GetKnownTypes(list, hashSet, options);
				}
			}
			return hashSet;
		}

		public override string ToString()
		{
			return GetType().Name + ": " + string.Join(", ", knownTypesByName.Keys.ToArray()) + ((otherTypeResolver != null) ? (" -> " + otherTypeResolver) : string.Empty);
		}
	}
}
