namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal sealed class BindingContext
	{
		private readonly Expression global;

		private readonly ReadOnlyCollection<ParameterExpression> parameters;

		private List<Expression> nullPropagationTargets;

		private readonly Type resultType;

		private readonly ITypeResolver typeResolver;

		public ReadOnlyCollection<ParameterExpression> Parameters => parameters;

		public Type ResultType => resultType;

		public Expression Global => global;

		public BindingContext(ITypeResolver typeResolver, ReadOnlyCollection<ParameterExpression> parameters, Type resultType, Expression global)
		{
			if (typeResolver == null)
			{
				throw new ArgumentNullException("typeResolver");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (resultType == null)
			{
				throw new ArgumentNullException("resultType");
			}
			this.typeResolver = typeResolver;
			this.parameters = parameters;
			this.resultType = resultType;
			this.global = global;
		}

		public bool TryResolveType(object typeName, out Type type)
		{
			type = null;
			if (typeName == null)
			{
				return false;
			}
			TypeReference typeReference = null;
			if (!TryGetTypeReference(typeName, out typeReference) || !typeResolver.TryGetType(typeReference, out type))
			{
				return false;
			}
			return type != null;
		}

		public bool TryGetParameter(string parameterName, out Expression parameter)
		{
			if (parameterName == null)
			{
				throw new ArgumentNullException("parameterName");
			}
			for (int i = 0; i < parameters.Count; i++)
			{
				parameter = parameters[i];
				if (string.Equals(((ParameterExpression)parameter).Name, parameterName, StringComparison.Ordinal))
				{
					return true;
				}
			}
			parameter = null;
			return false;
		}

		public static bool TryGetTypeReference(object value, out TypeReference typeReference)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			typeReference = null;
			if (value is TypeReference)
			{
				typeReference = (TypeReference)value;
				return true;
			}
			if (value is SyntaxTreeNode)
			{
				List<SyntaxTreeNode> list = new List<SyntaxTreeNode>(10);
				for (SyntaxTreeNode syntaxTreeNode = (SyntaxTreeNode)value; syntaxTreeNode != null; syntaxTreeNode = syntaxTreeNode.GetExpression(throwOnError: false))
				{
					if (syntaxTreeNode.GetExpressionType(throwOnError: true) != "PropertyOrField")
					{
						return false;
					}
					list.Add(syntaxTreeNode);
				}
				List<string> list2 = null;
				List<TypeReference> list3 = null;
				for (int i = 0; i < list.Count; i++)
				{
					SyntaxTreeNode syntaxTreeNode2 = list[list.Count - 1 - i];
					ArgumentsTree arguments = syntaxTreeNode2.GetArguments(throwOnError: false);
					string text = syntaxTreeNode2.GetPropertyOrFieldName(throwOnError: true);
					if (list2 == null)
					{
						list2 = new List<string>();
					}
					int num = 0;
					if (arguments.Count > 0)
					{
						if (list3 == null)
						{
							list3 = new List<TypeReference>(10);
						}
						for (int j = 0; j < arguments.Count; j++)
						{
							SyntaxTreeNode value2 = null;
							TypeReference typeReference2 = null;
							string indexAsString = Constants.GetIndexAsString(j);
							if (!arguments.TryGetValue(indexAsString, out value2) || value2 == null)
							{
								throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGORWRONGARGUMENT, indexAsString), syntaxTreeNode2);
							}
							if (value2.GetExpressionType(throwOnError: true) == "PropertyOrField" && value2.GetPropertyOrFieldName(throwOnError: true) == string.Empty)
							{
								typeReference2 = TypeReference.Empty;
							}
							else if (!TryGetTypeReference(value2, out typeReference2))
							{
								throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGORWRONGARGUMENT, indexAsString), syntaxTreeNode2);
							}
							list3.Add(typeReference2);
							num++;
						}
						text = text + "`" + Constants.GetIndexAsString(num);
					}
					list2.Add(text);
				}
				List<string> typeName = list2;
				IList<TypeReference> list4 = list3;
				typeReference = new TypeReference(typeName, list4 ?? TypeReference.EmptyTypeArguments);
				return true;
			}
			typeReference = new TypeReference(new string[1] { Convert.ToString(value, Constants.DefaultFormatProvider) }, TypeReference.EmptyTypeArguments);
			return true;
		}

		public static bool TryGetMethodReference(object value, out TypeReference methodReference)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			methodReference = null;
			if (value is TypeReference)
			{
				methodReference = (TypeReference)value;
				return true;
			}
			if (value is SyntaxTreeNode)
			{
				List<TypeReference> list = null;
				SyntaxTreeNode syntaxTreeNode = (SyntaxTreeNode)value;
				ArgumentsTree arguments = syntaxTreeNode.GetArguments(throwOnError: false);
				string propertyOrFieldName = syntaxTreeNode.GetPropertyOrFieldName(throwOnError: true);
				if (arguments.Count > 0)
				{
					list = new List<TypeReference>(10);
					for (int i = 0; i < arguments.Count; i++)
					{
						SyntaxTreeNode value2 = null;
						TypeReference typeReference = null;
						string indexAsString = Constants.GetIndexAsString(i);
						if (!arguments.TryGetValue(indexAsString, out value2) || value2 == null)
						{
							throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGORWRONGARGUMENT, indexAsString), syntaxTreeNode);
						}
						if ((value2.GetExpressionType(throwOnError: true) == "PropertyOrField" && value2.GetPropertyOrFieldName(throwOnError: true) == string.Empty) || !TryGetTypeReference(value2, out typeReference))
						{
							throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGORWRONGARGUMENT, indexAsString), syntaxTreeNode);
						}
						list.Add(typeReference);
					}
				}
				string[] typeName = new string[1] { propertyOrFieldName };
				IList<TypeReference> list2 = list;
				methodReference = new TypeReference(typeName, list2 ?? TypeReference.EmptyTypeArguments);
				return true;
			}
			methodReference = new TypeReference(new string[1] { Convert.ToString(value, Constants.DefaultFormatProvider) }, TypeReference.EmptyTypeArguments);
			return true;
		}

		public BindingContext CreateNestedContext()
		{
			return new BindingContext(typeResolver, parameters, resultType, global);
		}

		public BindingContext CreateNestedContext(ReadOnlyCollection<ParameterExpression> newParameters, Type resultType)
		{
			if (newParameters == null)
			{
				throw new ArgumentNullException("newParameters");
			}
			if (resultType == null)
			{
				throw new ArgumentNullException("resultType");
			}
			return new BindingContext(typeResolver, newParameters, resultType, global);
		}

		public void RegisterNullPropagationTarger(Expression target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (nullPropagationTargets == null)
			{
				nullPropagationTargets = new List<Expression>();
			}
			nullPropagationTargets.Add(target);
		}

		public void CompleteNullPropagation(ref Expression expression)
		{
			if (expression != null && nullPropagationTargets != null && nullPropagationTargets.Count != 0)
			{
				expression = ExpressionUtils.MakeNullPropagationExpression(nullPropagationTargets, expression);
			}
		}
	}
}
