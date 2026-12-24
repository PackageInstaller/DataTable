namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class ConditionBinder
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
			bindingError = null;
			boundExpression = null;
			SyntaxTreeNode testExpression = node.GetTestExpression(throwOnError: true);
			SyntaxTreeNode ifTrueExpression = node.GetIfTrueExpression(throwOnError: true);
			SyntaxTreeNode ifFalseExpression = node.GetIfFalseExpression(throwOnError: true);
			Expression boundExpression2 = null;
			Expression boundExpression3 = null;
			Expression boundExpression4 = null;
			if (!AnyBinder.TryBindInNewScope(testExpression, bindingContext, TypeDescription.GetTypeDescription(typeof(bool)), out boundExpression2, out bindingError))
			{
				return false;
			}
			if (!AnyBinder.TryBindInNewScope(ifTrueExpression, bindingContext, TypeDescription.ObjectType, out boundExpression3, out bindingError))
			{
				return false;
			}
			if (!AnyBinder.TryBindInNewScope(ifFalseExpression, bindingContext, TypeDescription.ObjectType, out boundExpression4, out bindingError))
			{
				return false;
			}
			if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression3, ref boundExpression4, ExpressionType.Conditional, out boundExpression))
			{
				if (boundExpression3.Type != boundExpression4.Type)
				{
					ExpressionUtils.TryMorphType(ref boundExpression3, boundExpression4.Type, out var _);
				}
				boundExpression = Expression.Condition(boundExpression2, boundExpression3, boundExpression4);
			}
			return true;
		}
	}
}
