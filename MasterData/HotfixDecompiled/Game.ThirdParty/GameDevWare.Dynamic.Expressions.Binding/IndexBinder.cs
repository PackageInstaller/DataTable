namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class IndexBinder
	{
		public static bool TryBind(SyntaxTreeNode node, BindingContext bindingContext, TypeDescription expectedType, out Expression boundExpression, out Exception bindingError)
		{
			boundExpression = null;
			bindingError = null;
			bool useNullPropagation = node.GetUseNullPropagation(throwOnError: false);
			ArgumentsTree arguments = node.GetArguments(throwOnError: true);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			Expression boundExpression2 = null;
			if (!AnyBinder.TryBind(expression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				return false;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(boundExpression2.Type);
			if (boundExpression2.Type.IsArray)
			{
				TypeDescription int32Type = TypeDescription.Int32Type;
				Expression[] array = new Expression[arguments.Count];
				for (int i = 0; i < array.Length; i++)
				{
					SyntaxTreeNode value = null;
					if (!arguments.TryGetValue(i, out value))
					{
						bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGMETHODPARAMETER, i), node);
						return false;
					}
					if (!AnyBinder.TryBindInNewScope(value, bindingContext, int32Type, out array[i], out bindingError))
					{
						return false;
					}
				}
				try
				{
					if (array.Length == 1)
					{
						boundExpression = Expression.ArrayIndex(boundExpression2, array[0]);
					}
					else
					{
						boundExpression = Expression.ArrayIndex(boundExpression2, array);
					}
				}
				catch (Exception ex)
				{
					bindingError = new ExpressionParserException(ex.Message, ex, node);
					return false;
				}
			}
			else
			{
				float num = 0f;
				MemberDescription[] indexers = typeDescription.Indexers;
				foreach (MemberDescription obj in indexers)
				{
					float expressionQuality = 0f;
					Expression expression2 = null;
					if (obj.TryMakeCall(boundExpression2, arguments, bindingContext, out expression2, out expressionQuality) && !(expressionQuality <= num))
					{
						boundExpression = expression2;
						num = expressionQuality;
					}
				}
			}
			if (boundExpression == null)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOBINDINDEXER, boundExpression2.Type), node);
				return false;
			}
			if (useNullPropagation && typeDescription.CanBeNull)
			{
				bindingContext.RegisterNullPropagationTarger(boundExpression2);
			}
			return true;
		}
	}
}
