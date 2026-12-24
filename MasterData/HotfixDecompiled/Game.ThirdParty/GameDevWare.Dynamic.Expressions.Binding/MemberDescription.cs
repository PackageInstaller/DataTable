namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal sealed class MemberDescription : IEquatable<MemberDescription>, IEquatable<MemberInfo>, IComparable<MemberDescription>
	{
		public const float QUALITY_EXACT_MATCH = 1f;

		public const float QUALITY_INCOMPATIBLE = 0f;

		private readonly int hashCode;

		private readonly MemberInfo member;

		private readonly ParameterInfo[] parameters;

		private readonly Dictionary<string, ParameterInfo> parametersByName;

		private readonly ParameterInfo returnParameter;

		private readonly Dictionary<TypeTuple, MemberDescription> methodInstantiations;

		private readonly MemberDescription genericDefinition;

		public readonly string Name;

		public readonly Type ResultType;

		public readonly TypeDescription DeclaringType;

		public readonly bool IsMethod;

		public readonly bool IsConstructor;

		public readonly bool IsPropertyOrField;

		public readonly bool IsStatic;

		public readonly bool IsImplicitOperator;

		public readonly Type[] GenericArguments;

		public readonly int GenericArgumentsCount;

		public readonly Expression ConstantValueExpression;

		public MemberDescription(TypeDescription declaringType, PropertyInfo property)
		{
			if (declaringType == null)
			{
				throw new ArgumentNullException("declaringType");
			}
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			member = property;
			hashCode = property.GetHashCode();
			Name = property.Name;
			DeclaringType = declaringType;
			ResultType = property.PropertyType;
			IsStatic = (property.GetGetMethod(nonPublic: true) ?? property.GetSetMethod(nonPublic: true)).IsStatic;
			IsPropertyOrField = true;
			object obj = (((property.Attributes & PropertyAttributes.HasDefault) != 0) ? property.GetConstantValue() : null);
			ConstantValueExpression = ((obj != null) ? Expression.Constant(obj) : null);
			MethodInfo getMethod = property.GetGetMethod(nonPublic: false);
			if (!(getMethod == null))
			{
				member = getMethod;
				hashCode = getMethod.GetHashCode();
				parameters = getMethod.GetParameters();
				parametersByName = parameters.ToDictionary(GetParameterName, StringComparer.Ordinal);
				returnParameter = getMethod.ReturnParameter;
			}
		}

		public MemberDescription(TypeDescription declaringType, FieldInfo field)
		{
			if (declaringType == null)
			{
				throw new ArgumentNullException("declaringType");
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			member = field;
			hashCode = field.GetHashCode();
			Name = field.Name;
			DeclaringType = declaringType;
			ResultType = field.FieldType;
			object obj = (((field.Attributes & (FieldAttributes.Literal | FieldAttributes.HasDefault)) != 0) ? field.GetRawConstantValue() : null);
			if (declaringType.IsEnum && obj != null)
			{
				ConstantValueExpression = Expression.Constant(Enum.ToObject(declaringType, obj), declaringType);
			}
			else
			{
				ConstantValueExpression = ((obj != null) ? Expression.Constant(obj) : null);
			}
			IsStatic = field.IsStatic;
			IsPropertyOrField = true;
		}

		public MemberDescription(TypeDescription declaringType, MethodInfo method, MemberDescription genericMethodDefinition = null)
		{
			if (declaringType == null)
			{
				throw new ArgumentNullException("declaringType");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			Name = (method.IsGenericMethod ? NameUtils.RemoveGenericSuffix(method.Name) : method.Name);
			DeclaringType = declaringType;
			ResultType = method.ReturnType;
			member = method;
			parameters = method.GetParameters();
			parametersByName = parameters.ToDictionary(GetParameterName, StringComparer.Ordinal);
			returnParameter = method.ReturnParameter;
			hashCode = method.GetHashCode();
			if (method.IsGenericMethod)
			{
				GenericArguments = method.GetGenericArguments();
				GenericArgumentsCount = GenericArguments.Length;
				if (method.IsGenericMethodDefinition)
				{
					methodInstantiations = new Dictionary<TypeTuple, MemberDescription>();
					genericDefinition = this;
				}
				else
				{
					if (genericMethodDefinition == null)
					{
						throw new ArgumentNullException("genericMethodDefinition");
					}
					methodInstantiations = genericMethodDefinition.methodInstantiations;
					genericDefinition = genericMethodDefinition;
				}
			}
			IsMethod = true;
			IsStatic = method.IsStatic;
			IsImplicitOperator = method.IsSpecialName && Name == "op_Implicit";
		}

		public MemberDescription(TypeDescription declaringType, ConstructorInfo constructor)
		{
			if (declaringType == null)
			{
				throw new ArgumentNullException("declaringType");
			}
			if (constructor == null)
			{
				throw new ArgumentNullException("constructor");
			}
			Name = constructor.Name;
			DeclaringType = declaringType;
			ResultType = declaringType;
			member = constructor;
			parameters = constructor.GetParameters();
			parametersByName = parameters.ToDictionary(GetParameterName, StringComparer.Ordinal);
			returnParameter = null;
			hashCode = constructor.GetHashCode();
			GenericArgumentsCount = (constructor.IsGenericMethod ? constructor.GetGenericArguments().Length : 0);
			IsConstructor = true;
			IsStatic = constructor.IsStatic;
		}

		public ParameterInfo GetParameter(int parameterIndex)
		{
			if (parameterIndex < -1 || parameterIndex >= GetParametersCount())
			{
				throw new ArgumentOutOfRangeException("parameterIndex");
			}
			if (parameterIndex == -1)
			{
				return returnParameter;
			}
			return parameters[parameterIndex];
		}

		public Type GetParameterType(int parameterIndex)
		{
			if (parameterIndex < -1 || parameterIndex >= GetParametersCount())
			{
				throw new ArgumentOutOfRangeException("parameterIndex");
			}
			if (parameterIndex == -1)
			{
				if (returnParameter == null)
				{
					return null;
				}
				return returnParameter.ParameterType;
			}
			return parameters[parameterIndex].ParameterType;
		}

		public string GetParameterName(int parameterIndex)
		{
			if (parameterIndex < -1 || parameterIndex >= GetParametersCount())
			{
				throw new ArgumentOutOfRangeException("parameterIndex");
			}
			if (parameterIndex == -1)
			{
				if (returnParameter == null)
				{
					return null;
				}
				return GetParameterName(returnParameter);
			}
			return GetParameterName(parameters[parameterIndex]);
		}

		public int GetParametersCount()
		{
			if (parameters == null)
			{
				return 0;
			}
			return parameters.Length;
		}

		public MemberDescription MakeGenericMethod(Type[] genericArguments)
		{
			if (genericArguments == null)
			{
				throw new ArgumentNullException("genericArguments");
			}
			if (!IsMethod)
			{
				throw new InvalidOperationException($"Can't instantiate not method '{member}'.");
			}
			if (GenericArgumentsCount <= 0)
			{
				throw new InvalidOperationException($"Can't instantiate non-generic method '{member}'.");
			}
			TypeTuple key = new TypeTuple(genericArguments);
			MemberDescription value = null;
			lock (methodInstantiations)
			{
				if (methodInstantiations.TryGetValue(key, out value))
				{
					return value;
				}
			}
			MethodInfo method = ((MethodInfo)genericDefinition).MakeGenericMethod(genericArguments);
			value = new MemberDescription(DeclaringType, method, genericDefinition);
			lock (methodInstantiations)
			{
				methodInstantiations[key] = value;
				return value;
			}
		}

		public bool TryMakeAccessor(Expression target, out Expression expression)
		{
			if (!IsStatic && target == null)
			{
				throw new ArgumentNullException("target");
			}
			FieldInfo fieldInfo = member as FieldInfo;
			MethodInfo methodInfo = member as MethodInfo;
			if (fieldInfo != null)
			{
				expression = Expression.Field(target, fieldInfo);
			}
			else if (methodInfo != null && parameters.Length == 0)
			{
				expression = Expression.Property(target, methodInfo);
			}
			else
			{
				expression = null;
			}
			return expression != null;
		}

		public bool TryMakeConversion(Expression valueExpression, out Expression expression, bool checkedConversion)
		{
			if (valueExpression == null)
			{
				throw new ArgumentNullException("valueExpression");
			}
			expression = null;
			MethodInfo methodInfo = member as MethodInfo;
			if (methodInfo == null)
			{
				return false;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(valueExpression.Type);
			TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(methodInfo.ReturnType);
			bool isNullable = typeDescription.IsNullable;
			if (!typeDescription2.CanBeNull)
			{
				typeDescription2 = (isNullable ? typeDescription2.GetNullableType() : typeDescription2);
			}
			expression = (checkedConversion ? Expression.ConvertChecked(valueExpression, typeDescription2, methodInfo) : Expression.Convert(valueExpression, typeDescription2, methodInfo));
			return true;
		}

		public bool TryMakeCall(Expression target, ArgumentsTree argumentsTree, BindingContext bindingContext, out Expression expression, out float expressionQuality)
		{
			if (argumentsTree == null)
			{
				throw new ArgumentNullException("argumentsTree");
			}
			if (bindingContext == null)
			{
				throw new ArgumentNullException("bindingContext");
			}
			if (!IsStatic && !IsConstructor && target == null)
			{
				throw new ArgumentNullException("target");
			}
			expression = null;
			expressionQuality = 0f;
			if (!(member is MethodBase))
			{
				return false;
			}
			if (argumentsTree.Count > parameters.Length)
			{
				return false;
			}
			int num = parameters.Length - parameters.Count((ParameterInfo p) => p.IsOptional);
			if (argumentsTree.Count < num)
			{
				return false;
			}
			float num2 = 0f;
			Expression[] array = null;
			foreach (string key in argumentsTree.Keys)
			{
				ParameterInfo value = null;
				int num3 = 0;
				if (HasDigitsOnly(key))
				{
					num3 = int.Parse(key, Constants.DefaultFormatProvider);
					if (num3 >= parameters.Length)
					{
						return false;
					}
					value = parameters[num3];
					if (argumentsTree.ContainsKey(value.Name))
					{
						return false;
					}
				}
				else
				{
					if (!parametersByName.TryGetValue(key, out value))
					{
						return false;
					}
					num3 = value.Position;
				}
				TypeDescription typeDescription = TypeDescription.GetTypeDescription(value.ParameterType);
				Expression boundExpression = null;
				Exception bindingError = null;
				if (!AnyBinder.TryBindInNewScope(argumentsTree[key], bindingContext, typeDescription, out boundExpression, out bindingError))
				{
					return false;
				}
				float quality = 0f;
				if (!ExpressionUtils.TryMorphType(ref boundExpression, typeDescription, out quality) || quality <= 0f)
				{
					return false;
				}
				num2 += quality;
				if (array == null)
				{
					array = new Expression[parameters.Length];
				}
				array[num3] = boundExpression;
			}
			if (parameters.Length != 0)
			{
				if (array == null)
				{
					array = new Expression[parameters.Length];
				}
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					if (array[num4] == null)
					{
						ParameterInfo parameterInfo = parameters[num4];
						if (!parameterInfo.IsOptional)
						{
							return false;
						}
						TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(parameterInfo.ParameterType);
						array[num4] = typeDescription2.DefaultExpression;
						num2++;
					}
				}
				expressionQuality = num2 / (float)parameters.Length;
			}
			else
			{
				expressionQuality = 1f;
			}
			if (member is MethodInfo)
			{
				if (IsStatic)
				{
					expression = Expression.Call((MethodInfo)member, array);
				}
				else
				{
					expression = Expression.Call(target, (MethodInfo)member, array);
				}
				return true;
			}
			if (member is ConstructorInfo)
			{
				expression = Expression.New((ConstructorInfo)member, array);
				return true;
			}
			expressionQuality = 0f;
			return false;
		}

		private static bool HasDigitsOnly(string argName)
		{
			for (int i = 0; i < argName.Length; i++)
			{
				if (!char.IsDigit(argName[i]))
				{
					return false;
				}
			}
			return true;
		}

		private static string GetParameterName(ParameterInfo parameter)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			string text = parameter.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = parameter.Member.Name + "_" + parameter.Position;
			}
			return text;
		}

		public override bool Equals(object obj)
		{
			if (obj is MemberDescription)
			{
				return Equals(obj as MemberDescription);
			}
			if (obj is MemberInfo)
			{
				return Equals(obj as MemberInfo);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public bool Equals(MemberInfo other)
		{
			if (other == null)
			{
				return false;
			}
			return member.Equals(other);
		}

		public bool Equals(MemberDescription other)
		{
			if (other == null)
			{
				return false;
			}
			return member.Equals(other.member);
		}

		public int CompareTo(MemberDescription other)
		{
			if (other == null)
			{
				return 1;
			}
			int num = other.GetParametersCount().CompareTo(GetParametersCount());
			if (num == 0)
			{
				return string.CompareOrdinal(Name, other.Name);
			}
			return num;
		}

		public static implicit operator MemberInfo(MemberDescription memberDescription)
		{
			if (memberDescription == null)
			{
				return null;
			}
			return memberDescription.member;
		}

		public static implicit operator MethodInfo(MemberDescription memberDescription)
		{
			if (memberDescription == null)
			{
				return null;
			}
			return (MethodInfo)memberDescription.member;
		}

		public static bool operator ==(MemberDescription member1, MemberDescription member2)
		{
			if ((object)member1 == member2)
			{
				return true;
			}
			if ((object)member1 == null || (object)member2 == null)
			{
				return false;
			}
			return member1.Equals(member2);
		}

		public static bool operator !=(MemberDescription type1, MemberDescription type2)
		{
			return !(type1 == type2);
		}

		public override string ToString()
		{
			return member.ToString();
		}
	}
}
