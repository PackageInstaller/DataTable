namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class NewBinder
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
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			object typeName = node.GetTypeName(throwOnError: true);
			Type type = null;
			if (!bindingContext.TryResolveType(typeName, out type))
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVETYPE, typeName), node);
				return false;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(type);
			SyntaxTreeNode syntaxTreeNode = null;
			if (typeDescription.IsDelegate && arguments.Count == 1 && (syntaxTreeNode = arguments.Values.Single()).GetExpressionType(throwOnError: true) == "Lambda")
			{
				return LambdaBinder.TryBind(syntaxTreeNode, bindingContext, typeDescription, out boundExpression, out bindingError);
			}
			float num = 0f;
			MemberDescription[] constructors = typeDescription.Constructors;
			foreach (MemberDescription obj in constructors)
			{
				float expressionQuality = 0f;
				Expression expression = null;
				if (obj.TryMakeCall(null, arguments, bindingContext, out expression, out expressionQuality) && !float.IsNaN(expressionQuality) && !(expressionQuality <= num))
				{
					boundExpression = expression;
					num = expressionQuality;
					if (Math.Abs(expressionQuality - 1f) < float.Epsilon)
					{
						break;
					}
				}
			}
			if (boundExpression == null)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOBINDCONSTRUCTOR, type), node);
				return false;
			}
			return true;
		}
	}
}
