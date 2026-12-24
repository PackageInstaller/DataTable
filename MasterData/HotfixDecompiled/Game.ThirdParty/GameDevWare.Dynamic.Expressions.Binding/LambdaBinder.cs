namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class LambdaBinder
	{
		public static bool TryBind(SyntaxTreeNode node, BindingContext bindingContext, TypeDescription expectedType, out Expression boundExpression, out Exception bindingError)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (bindingContext == null)
			{
				throw new ArgumentNullException("bindingContext");
			}
			if (expectedType == null)
			{
				throw new ArgumentNullException("expectedType");
			}
			boundExpression = null;
			bindingError = null;
			if (expectedType.HasGenericParameters || !expectedType.IsDelegate)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED, (expectedType != null) ? expectedType.ToString() : "<null>"));
				return false;
			}
			string expressionType = node.GetExpressionType(throwOnError: true);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			MemberDescription memberDescription = expectedType.GetMembers("Invoke").FirstOrDefault((MemberDescription m) => m.IsMethod && !m.IsStatic);
			if (memberDescription == null)
			{
				bindingError = new MissingMethodException(expectedType.ToString(), "Invoke");
				return false;
			}
			if (memberDescription.GetParametersCount() != arguments.Count)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_INVALIDLAMBDAARGUMENTS, expectedType));
				return false;
			}
			string[] array = new string[arguments.Count];
			for (int num = 0; num < array.Length; num++)
			{
				SyntaxTreeNode value = null;
				if (!arguments.TryGetValue(num, out value) || value == null || value.GetExpressionType(throwOnError: true) != "PropertyOrField")
				{
					bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expression", expressionType), node);
					return false;
				}
				array[num] = value.GetPropertyOrFieldName(throwOnError: true);
			}
			ParameterExpression[] array2 = new ParameterExpression[arguments.Count];
			for (int num2 = 0; num2 < arguments.Count; num2++)
			{
				array2[num2] = Expression.Parameter(memberDescription.GetParameter(num2).ParameterType, array[num2]);
			}
			ReadOnlyCollection<ParameterExpression> parameters = bindingContext.Parameters;
			List<ParameterExpression> list = new List<ParameterExpression>(array2.Length + parameters.Count);
			list.AddRange(array2);
			foreach (ParameterExpression item in parameters)
			{
				if (Array.IndexOf(array, item.Name) < 0)
				{
					list.Add(item);
				}
			}
			BindingContext bindingContext2 = bindingContext.CreateNestedContext(list.AsReadOnly(), memberDescription.ResultType);
			Expression boundExpression2 = null;
			if (!AnyBinder.TryBindInNewScope(expression, bindingContext2, TypeDescription.GetTypeDescription(memberDescription.ResultType), out boundExpression2, out bindingError))
			{
				return false;
			}
			boundExpression = Expression.Lambda(expectedType, boundExpression2, array2);
			return true;
		}

		public static string[] ExtractArgumentNames(SyntaxTreeNode node)
		{
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			string[] array = new string[arguments.Count];
			for (int i = 0; i < array.Length; i++)
			{
				SyntaxTreeNode value = null;
				if (!arguments.TryGetValue(i, out value) || value == null || value.GetExpressionType(throwOnError: true) != "PropertyOrField")
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expression", "Lambda"), node);
				}
				array[i] = value.GetPropertyOrFieldName(throwOnError: true);
			}
			return array;
		}
	}
}
