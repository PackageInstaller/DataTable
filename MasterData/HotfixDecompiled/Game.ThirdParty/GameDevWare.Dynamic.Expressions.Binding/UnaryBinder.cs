namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class UnaryBinder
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
			Expression boundExpression2 = null;
			if (!AnyBinder.TryBindInNewScope(expression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				return false;
			}
			switch (expressionType)
			{
			case "Negate":
				if (!ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.Negate, out boundExpression))
				{
					if (boundExpression2.Type == typeof(double) || boundExpression2.Type == typeof(float))
					{
						boundExpression = Expression.Multiply(boundExpression2, (boundExpression2.Type == typeof(float)) ? ExpressionUtils.NegativeSingle : ExpressionUtils.NegativeDouble);
					}
					else
					{
						boundExpression = Expression.Negate(boundExpression2);
					}
				}
				break;
			case "NegateChecked":
				if (!ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.NegateChecked, out boundExpression))
				{
					if (boundExpression2.Type == typeof(double) || boundExpression2.Type == typeof(float))
					{
						boundExpression = Expression.Multiply(boundExpression2, (boundExpression2.Type == typeof(float)) ? ExpressionUtils.NegativeSingle : ExpressionUtils.NegativeDouble);
					}
					else
					{
						boundExpression = Expression.NegateChecked(boundExpression2);
					}
				}
				break;
			case "Complement":
			case "Not":
				if (!ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.Not, out boundExpression))
				{
					boundExpression = Expression.Not(boundExpression2);
				}
				break;
			case "UnaryPlus":
				if (!ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.UnaryPlus, out boundExpression))
				{
					boundExpression = Expression.UnaryPlus(boundExpression2);
				}
				break;
			default:
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expressionType), node);
				return false;
			}
			return true;
		}
	}
}
