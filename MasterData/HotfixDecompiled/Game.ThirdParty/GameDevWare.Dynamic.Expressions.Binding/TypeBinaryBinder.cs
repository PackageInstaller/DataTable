namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class TypeBinaryBinder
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
			string expressionType = node.GetExpressionType(throwOnError: true);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			object typeName = node.GetTypeName(throwOnError: true);
			Type type = null;
			if (!bindingContext.TryResolveType(typeName, out type))
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVETYPE, typeName), node);
				return false;
			}
			Expression boundExpression2 = null;
			if (!AnyBinder.TryBindInNewScope(expression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				return false;
			}
			switch (expressionType)
			{
			case "TypeIs":
				boundExpression = Expression.TypeIs(boundExpression2, type);
				break;
			case "TypeAs":
				boundExpression = Expression.TypeAs(boundExpression2, type);
				break;
			case "Convert":
				boundExpression = Expression.Convert(boundExpression2, type);
				break;
			case "ConvertChecked":
				boundExpression = Expression.ConvertChecked(boundExpression2, type);
				break;
			default:
				boundExpression = null;
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expressionType), node);
				return false;
			}
			return true;
		}
	}
}
