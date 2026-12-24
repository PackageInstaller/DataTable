namespace GameDevWare.Dynamic.Expressions
{
	public class Binder
	{
		public static ITypeResolver DefaultTypeResolver;

		private readonly ReadOnlyCollection<ParameterExpression> parameters;

		private readonly TypeDescription resultType;

		private readonly Type lambdaType;

		private readonly ITypeResolver typeResolver;

		public ReadOnlyCollection<ParameterExpression> Parameters => parameters;

		public Type ResultType => resultType;

		public Binder(Type lambdaType, ITypeResolver typeResolver = null)
		{
			if (lambdaType == null)
			{
				throw new ArgumentNullException("lambdaType");
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(lambdaType);
			if (!typeDescription.IsDelegate || typeDescription.HasGenericParameters)
			{
				throw new ArgumentException(string.Format(Resources.EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED, lambdaType), "lambdaType");
			}
			MemberDescription memberDescription = typeDescription.GetMembers("Invoke").FirstOrDefault((MemberDescription m) => !m.IsStatic && m.IsMethod);
			if (memberDescription == null)
			{
				throw new MissingMethodException(lambdaType.ToString(), "Invoke");
			}
			ParameterExpression[] array = new ParameterExpression[memberDescription.GetParametersCount()];
			for (int num = 0; num < memberDescription.GetParametersCount(); num++)
			{
				array[num] = Expression.Parameter(memberDescription.GetParameterType(num), memberDescription.GetParameterName(num));
			}
			this.lambdaType = lambdaType;
			parameters = new ReadOnlyCollection<ParameterExpression>(array);
			resultType = TypeDescription.GetTypeDescription(memberDescription.ResultType);
			this.typeResolver = typeResolver ?? new KnownTypeResolver(GetTypes(resultType, parameters), DefaultTypeResolver);
		}

		public Binder(IList<ParameterExpression> parameters, Type resultType, ITypeResolver typeResolver = null)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (resultType == null)
			{
				throw new ArgumentNullException("resultType");
			}
			if (resultType.IsGenericParameter)
			{
				throw new ArgumentException("A value can't be generic parameter type.", "resultType");
			}
			if (parameters.Count > 4)
			{
				throw new ArgumentOutOfRangeException("parameters");
			}
			if (parameters.Any((ParameterExpression p) => p?.Type.IsGenericParameter ?? true))
			{
				throw new ArgumentException("Collection can't contain nulls or generic parameter types.", "parameters");
			}
			if (!(parameters is ReadOnlyCollection<ParameterExpression>))
			{
				parameters = new ReadOnlyCollection<ParameterExpression>(parameters);
			}
			Type[] array = new Type[parameters.Count + 1];
			for (int num = 0; num < parameters.Count; num++)
			{
				array[num] = parameters[num].Type;
			}
			array[array.Length - 1] = resultType;
			lambdaType = Expression.GetFuncType(array);
			this.parameters = (ReadOnlyCollection<ParameterExpression>)parameters;
			this.resultType = TypeDescription.GetTypeDescription(resultType);
			this.typeResolver = typeResolver ?? new KnownTypeResolver(GetTypes(resultType, parameters), DefaultTypeResolver);
		}

		public LambdaExpression Bind(SyntaxTreeNode node, Expression global = null)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			BindingContext bindingContext = null;
			if (node.GetExpressionType(throwOnError: true) == "Lambda" && !resultType.IsDelegate)
			{
				string[] array = LambdaBinder.ExtractArgumentNames(node);
				if (array.Length != parameters.Count)
				{
					throw new ExpressionParserException(Resources.EXCEPTION_BIND_UNABLEREMAPPARAMETERSCOUNTMISMATCH, node);
				}
				ParameterExpression[] array2 = new ParameterExpression[array.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = Expression.Parameter(parameters[i].Type, array[i]);
				}
				bindingContext = new BindingContext(typeResolver, new ReadOnlyCollection<ParameterExpression>(array2), resultType, global);
				node = node.GetExpression(throwOnError: true);
			}
			else
			{
				bindingContext = new BindingContext(typeResolver, parameters, resultType, global);
			}
			Expression boundExpression = null;
			Exception bindingError = null;
			if (!AnyBinder.TryBind(node, bindingContext, resultType, out boundExpression, out bindingError))
			{
				throw bindingError;
			}
			bindingContext.CompleteNullPropagation(ref boundExpression);
			if (boundExpression.Type != resultType)
			{
				boundExpression = Expression.ConvertChecked(boundExpression, resultType);
			}
			return Expression.Lambda(lambdaType, boundExpression, bindingContext.Parameters);
		}

		private static Type[] GetTypes(Type resultType, IList<ParameterExpression> parameters)
		{
			if (resultType == null)
			{
				throw new ArgumentNullException("resultType");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			Type[] array = new Type[parameters.Count + 1];
			for (int i = 0; i < parameters.Count; i++)
			{
				array[i] = parameters[i].Type;
			}
			array[array.Length - 1] = resultType;
			return array;
		}

		public override string ToString()
		{
			return string.Format("Binder: {0}, ({1}) -> {2}", lambdaType, string.Join(", ", parameters.Select((ParameterExpression p) => p.Name).ToArray()), resultType);
		}
	}
}
