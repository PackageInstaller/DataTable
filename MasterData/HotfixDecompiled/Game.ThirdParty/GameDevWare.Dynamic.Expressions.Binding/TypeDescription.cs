namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal sealed class TypeDescription : IComparable<TypeDescription>, IComparable, IEquatable<TypeDescription>, IEquatable<Type>
	{
		private static readonly TypeCache Types;

		public static readonly MemberDescription[] EmptyMembers;

		public static readonly TypeDescription[] EmptyTypes;

		public static readonly TypeDescription ObjectType;

		public static readonly TypeDescription Int32Type;

		private readonly Type type;

		private readonly int hashCode;

		private TypeDescription nullableType;

		public readonly Dictionary<string, MemberDescription[]> MembersByName;

		public readonly MemberDescription[] ImplicitConvertTo;

		public readonly MemberDescription[] ImplicitConvertFrom;

		public readonly MemberDescription[] ExplicitConvertTo;

		public readonly MemberDescription[] ExplicitConvertFrom;

		public readonly MemberDescription[] Conversions;

		public readonly MemberDescription[] Addition;

		public readonly MemberDescription[] Division;

		public readonly MemberDescription[] Equality;

		public readonly MemberDescription[] GreaterThan;

		public readonly MemberDescription[] GreaterThanOrEqual;

		public readonly MemberDescription[] Inequality;

		public readonly MemberDescription[] LessThan;

		public readonly MemberDescription[] LessThanOrEqual;

		public readonly MemberDescription[] Modulus;

		public readonly MemberDescription[] Multiply;

		public readonly MemberDescription[] Subtraction;

		public readonly MemberDescription[] UnaryNegation;

		public readonly MemberDescription[] UnaryPlus;

		public readonly MemberDescription[] BitwiseAnd;

		public readonly MemberDescription[] BitwiseOr;

		public readonly MemberDescription[] Indexers;

		public readonly MemberDescription[] Constructors;

		public readonly string Name;

		public readonly TypeCode TypeCode;

		public readonly Expression DefaultExpression;

		public readonly bool IsNullable;

		public readonly bool CanBeNull;

		public readonly bool IsEnum;

		public readonly bool IsNumber;

		public readonly bool IsDelegate;

		public readonly bool HasGenericParameters;

		public readonly TypeDescription BaseType;

		public readonly TypeDescription UnderlyingType;

		public readonly TypeDescription[] BaseTypes;

		public readonly TypeDescription[] Interfaces;

		public readonly TypeDescription[] GenericArguments;

		static TypeDescription()
		{
			Types = new TypeCache();
			EmptyMembers = new MemberDescription[0];
			EmptyTypes = new TypeDescription[0];
			ObjectType = GetTypeDescription(typeof(object));
			Int32Type = GetTypeDescription(typeof(int));
			Array.ConvertAll(new Type[15]
			{
				typeof(char?),
				typeof(string),
				typeof(float?),
				typeof(double?),
				typeof(decimal?),
				typeof(byte?),
				typeof(sbyte?),
				typeof(short?),
				typeof(ushort?),
				typeof(int?),
				typeof(uint?),
				typeof(long?),
				typeof(ulong?),
				typeof(Enum),
				typeof(MulticastDelegate)
			}, (Type t) => GetTypeDescription(t));
		}

		public TypeDescription(Type type, TypeCache cache)
		{
			TypeDescription declaringType = this;
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (cache == null)
			{
				throw new ArgumentNullException("cache");
			}
			this.type = type;
			hashCode = type.GetHashCode();
			Name = NameUtils.RemoveGenericSuffix(NameUtils.WriteName(type)).ToString();
			cache.Add(type, this);
			Type type2 = null;
			if (type.IsEnum)
			{
				type2 = Enum.GetUnderlyingType(type);
			}
			else if (type.IsValueType)
			{
				type2 = Nullable.GetUnderlyingType(type);
			}
			BaseType = ((type.BaseType != null) ? cache.GetOrCreateTypeDescription(type.BaseType) : null);
			UnderlyingType = ((type2 != null) ? cache.GetOrCreateTypeDescription(type2) : null);
			BaseTypes = GetBaseTypes(this, 0);
			Interfaces = Array.ConvertAll(type.GetInterfaces(), (Type t) => cache.GetOrCreateTypeDescription(t));
			GenericArguments = (type.IsGenericType ? Array.ConvertAll(type.GetGenericArguments(), (Type t) => cache.GetOrCreateTypeDescription(t)) : EmptyTypes);
			IsNullable = Nullable.GetUnderlyingType(type) != null;
			IsNumber = NumberUtils.IsNumber(type);
			CanBeNull = IsNullable || !type.IsValueType;
			IsEnum = type.IsEnum;
			IsDelegate = typeof(Delegate).IsAssignableFrom(type) && type != typeof(Delegate) && type != typeof(MulticastDelegate);
			HasGenericParameters = type.ContainsGenericParameters;
			DefaultExpression = Expression.Constant((type.IsValueType && !IsNullable) ? Activator.CreateInstance(type) : null, type);
			TypeCode = Type.GetTypeCode(type);
			MembersByName = GetMembersByName(ref Indexers);
			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
			MemberDescription[] methodsDescriptions = new MemberDescription[methods.Length];
			ImplicitConvertTo = GetOperators(methods, methodsDescriptions, "op_Implicit", 0);
			ImplicitConvertFrom = GetOperators(methods, methodsDescriptions, "op_Implicit", -1);
			ExplicitConvertTo = GetOperators(methods, methodsDescriptions, "op_Explicit", 0);
			ExplicitConvertFrom = GetOperators(methods, methodsDescriptions, "op_Explicit", -1);
			Addition = GetOperators(methods, methodsDescriptions, "op_Addition");
			Division = GetOperators(methods, methodsDescriptions, "op_Division");
			Equality = GetOperators(methods, methodsDescriptions, "op_Equality");
			GreaterThan = GetOperators(methods, methodsDescriptions, "op_GreaterThan");
			GreaterThanOrEqual = GetOperators(methods, methodsDescriptions, "op_GreaterThanOrEqual");
			Inequality = GetOperators(methods, methodsDescriptions, "op_Inequality");
			LessThan = GetOperators(methods, methodsDescriptions, "op_LessThan");
			LessThanOrEqual = GetOperators(methods, methodsDescriptions, "op_LessThanOrEqual");
			Modulus = GetOperators(methods, methodsDescriptions, "op_Modulus");
			Multiply = GetOperators(methods, methodsDescriptions, "op_Multiply");
			Subtraction = GetOperators(methods, methodsDescriptions, "op_Subtraction");
			UnaryNegation = GetOperators(methods, methodsDescriptions, "op_UnaryNegation");
			UnaryPlus = GetOperators(methods, methodsDescriptions, "op_UnaryPlus");
			BitwiseAnd = GetOperators(methods, methodsDescriptions, "op_BitwiseAnd");
			BitwiseOr = GetOperators(methods, methodsDescriptions, "op_BitwiseOr");
			Conversions = Combine<MemberDescription>(ImplicitConvertTo, ImplicitConvertFrom, ExplicitConvertTo, ExplicitConvertFrom);
			Constructors = Array.ConvertAll(type.GetConstructors(BindingFlags.Instance | BindingFlags.Public), (ConstructorInfo ctr) => new MemberDescription(declaringType, ctr));
			Array.Sort(Conversions);
			Array.Sort(Constructors);
			if (IsNullable && UnderlyingType != null)
			{
				UnderlyingType.nullableType = this;
			}
		}

		private MemberDescription[] GetOperators(MethodInfo[] methods, MemberDescription[] methodsDescriptions, string operatorName, int? compareParameterIndex = null)
		{
			if (methods == null)
			{
				throw new ArgumentNullException("methods");
			}
			if (methodsDescriptions == null)
			{
				throw new ArgumentNullException("methodsDescriptions");
			}
			if (operatorName == null)
			{
				throw new ArgumentNullException("operatorName");
			}
			List<MemberDescription> list = null;
			for (int i = 0; i < methods.Length; i++)
			{
				MethodInfo methodInfo = methods[i];
				if (methodInfo.Name != operatorName)
				{
					continue;
				}
				if (methodsDescriptions[i] == null)
				{
					methodsDescriptions[i] = new MemberDescription(this, methodInfo);
				}
				MemberDescription memberDescription = methodsDescriptions[i];
				if (!compareParameterIndex.HasValue || !(memberDescription.GetParameterType(compareParameterIndex.Value) != type))
				{
					if (list == null)
					{
						list = new List<MemberDescription>();
					}
					list.Add(new MemberDescription(this, methodInfo));
				}
			}
			if (list == null)
			{
				return EmptyMembers;
			}
			return list.ToArray();
		}

		private Dictionary<string, MemberDescription[]> GetMembersByName(ref MemberDescription[] indexers)
		{
			List<MemberInfo> declaredMembers = GetDeclaredMembers(type);
			Dictionary<string, HashSet<MemberDescription>> dictionary = new Dictionary<string, HashSet<MemberDescription>>(((BaseType != null) ? BaseType.MembersByName.Count : 0) + declaredMembers.Count);
			foreach (MemberInfo item2 in declaredMembers)
			{
				MemberDescription memberDescription = null;
				MethodInfo methodInfo = item2 as MethodInfo;
				FieldInfo fieldInfo = item2 as FieldInfo;
				PropertyInfo propertyInfo = item2 as PropertyInfo;
				if (propertyInfo != null)
				{
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						memberDescription = new MemberDescription(this, propertyInfo);
					}
					else if (indexers == null)
					{
						indexers = new MemberDescription[1]
						{
							new MemberDescription(this, propertyInfo)
						};
					}
					else
					{
						Add(ref indexers, new MemberDescription(this, propertyInfo));
					}
				}
				else if (fieldInfo != null)
				{
					memberDescription = new MemberDescription(this, fieldInfo);
				}
				else if (methodInfo != null && !methodInfo.IsSpecialName)
				{
					memberDescription = new MemberDescription(this, methodInfo);
				}
				if (!(memberDescription == null))
				{
					HashSet<MemberDescription> value = null;
					if (!dictionary.TryGetValue(memberDescription.Name, out value))
					{
						value = (dictionary[memberDescription.Name] = new HashSet<MemberDescription>());
					}
					value.Add(memberDescription);
				}
			}
			if (BaseType != null)
			{
				foreach (KeyValuePair<string, MemberDescription[]> item3 in BaseType.MembersByName)
				{
					string key = item3.Key;
					MemberDescription[] value2 = item3.Value;
					HashSet<MemberDescription> value3 = null;
					if (!dictionary.TryGetValue(key, out value3))
					{
						value3 = (dictionary[key] = new HashSet<MemberDescription>());
					}
					MemberDescription[] array = value2;
					foreach (MemberDescription item in array)
					{
						value3.Add(item);
					}
				}
			}
			Dictionary<string, MemberDescription[]> dictionary2 = new Dictionary<string, MemberDescription[]>(dictionary.Count, StringComparer.Ordinal);
			foreach (KeyValuePair<string, HashSet<MemberDescription>> item4 in dictionary)
			{
				MemberDescription[] array2 = item4.Value.ToArray();
				Array.Sort(array2);
				dictionary2.Add(item4.Key, array2);
			}
			return dictionary2;
		}

		private static List<MemberInfo> GetDeclaredMembers(Type type)
		{
			List<MemberInfo> list = new List<MemberInfo>(type.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public));
			if (type.IsInterface)
			{
				Type[] interfaces = type.GetInterfaces();
				foreach (Type type2 in interfaces)
				{
					list.AddRange(type2.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public));
				}
			}
			return list;
		}

		private static TypeDescription[] GetBaseTypes(TypeDescription type, int depth)
		{
			TypeDescription[] array = null;
			array = ((!(type.BaseType != null)) ? new TypeDescription[depth + 1] : GetBaseTypes(type.BaseType, depth + 1));
			array[depth] = type;
			return array;
		}

		private static void Add<T>(ref T[] array, T element) where T : class
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			Array.Resize(ref array, array.Length + 1);
			array[array.Length - 1] = element;
		}

		private static T[] Combine<T>(params T[][] arrays)
		{
			int num = 0;
			T[][] array = arrays;
			foreach (T[] array2 in array)
			{
				num += array2.Length;
			}
			if (arrays.Length == 0)
			{
				return arrays[0];
			}
			T[] array3 = new T[num];
			int num2 = 0;
			array = arrays;
			foreach (T[] array4 in array)
			{
				array4.CopyTo(array3, num2);
				num2 += array4.Length;
			}
			return array3;
		}

		public MemberDescription[] GetMembers(string memberName)
		{
			if (memberName == null)
			{
				throw new ArgumentNullException("memberName");
			}
			MemberDescription[] value = null;
			if (MembersByName.TryGetValue(memberName, out value))
			{
				return value;
			}
			return EmptyMembers;
		}

		public TypeDescription GetNullableType()
		{
			if (IsNullable)
			{
				return this;
			}
			if (!type.IsValueType)
			{
				throw new InvalidOperationException();
			}
			if (nullableType != null)
			{
				return nullableType;
			}
			return nullableType = GetTypeDescription(typeof(Nullable<>).MakeGenericType(type));
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as TypeDescription);
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public int CompareTo(TypeDescription other)
		{
			if (other == null)
			{
				return 1;
			}
			int num = hashCode;
			return num.CompareTo(other.hashCode);
		}

		public int CompareTo(object obj)
		{
			return CompareTo(obj as TypeDescription);
		}

		public bool Equals(TypeDescription other)
		{
			if (other == null)
			{
				return false;
			}
			if ((object)this == other)
			{
				return true;
			}
			return type == other.type;
		}

		public bool Equals(Type other)
		{
			if (other == null)
			{
				return false;
			}
			if ((object)type == other)
			{
				return true;
			}
			return type == other;
		}

		public static bool operator ==(TypeDescription type1, TypeDescription type2)
		{
			if ((object)type1 == type2)
			{
				return true;
			}
			if ((object)type1 == null || (object)type2 == null)
			{
				return false;
			}
			return type1.Equals(type2);
		}

		public static bool operator !=(TypeDescription type1, TypeDescription type2)
		{
			return !(type1 == type2);
		}

		public static bool operator ==(TypeDescription type1, Type type2)
		{
			if ((object)type1 != null && (object)type1.type == type2)
			{
				return true;
			}
			if ((object)type1 == null || (object)type2 == null)
			{
				return false;
			}
			return type1.type == type2;
		}

		public static bool operator !=(Type type1, TypeDescription type2)
		{
			return !(type2 == type1);
		}

		public static bool operator ==(Type type1, TypeDescription type2)
		{
			if ((object)type2 != null && (object)type2.type == type1)
			{
				return true;
			}
			if ((object)type1 == null || (object)type2 == null)
			{
				return false;
			}
			return type2.type == type1;
		}

		public static bool operator !=(TypeDescription type1, Type type2)
		{
			return !(type1 == type2);
		}

		public static implicit operator Type(TypeDescription typeDescription)
		{
			if (typeDescription == null)
			{
				return null;
			}
			return typeDescription.type;
		}

		public static TypeDescription GetTypeDescription(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			lock (Types)
			{
				TypeDescription typeDescription = null;
				if (Types.TryGetValue(type, out typeDescription))
				{
					return typeDescription;
				}
			}
			TypeCache typeCache = new TypeCache(Types);
			TypeDescription orCreateTypeDescription = typeCache.GetOrCreateTypeDescription(type);
			lock (Types)
			{
				Types.Merge(typeCache);
			}
			TypeConversion.UpdateConversions(typeCache.Values);
			return orCreateTypeDescription;
		}

		public override string ToString()
		{
			return type.ToString();
		}
	}
}
