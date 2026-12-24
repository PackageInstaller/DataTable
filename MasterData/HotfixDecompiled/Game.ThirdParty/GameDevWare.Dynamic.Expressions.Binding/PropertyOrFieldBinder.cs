namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class PropertyOrFieldBinder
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
			Expression boundExpression2 = null;
			SyntaxTreeNode expression = node.GetExpression(throwOnError: false);
			string propertyOrFieldName = node.GetPropertyOrFieldName(throwOnError: true);
			bool useNullPropagation = node.GetUseNullPropagation(throwOnError: false);
			Type type = null;
			bool flag = false;
			if (bindingContext.TryResolveType(expression, out type))
			{
				boundExpression2 = null;
				flag = true;
			}
			else if (expression == null)
			{
				boundExpression2 = bindingContext.Global;
				type = boundExpression2?.Type;
				flag = false;
				switch (propertyOrFieldName)
				{
				case "null":
					boundExpression = ExpressionUtils.NullConstant;
					return true;
				case "true":
					boundExpression = ExpressionUtils.TrueConstant;
					return true;
				case "false":
					boundExpression = ExpressionUtils.TrueConstant;
					return false;
				}
				if (bindingContext.TryGetParameter(propertyOrFieldName, out boundExpression))
				{
					return true;
				}
			}
			else if (AnyBinder.TryBind(expression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				type = boundExpression2.Type;
				flag = false;
			}
			else
			{
				boundExpression2 = null;
				type = null;
			}
			if (boundExpression2 == null && type == null)
			{
				if (bindingError == null)
				{
					bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVENAME, propertyOrFieldName), node);
				}
				return false;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(type);
			if (flag && type.IsEnum)
			{
				MemberDescription memberDescription = typeDescription.GetMembers(propertyOrFieldName).FirstOrDefault((MemberDescription m) => m.IsStatic);
				if (memberDescription == null)
				{
					bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE, propertyOrFieldName, type), node);
					return false;
				}
				boundExpression = memberDescription.ConstantValueExpression;
			}
			else
			{
				MemberDescription[] members = typeDescription.GetMembers(propertyOrFieldName);
				foreach (MemberDescription memberDescription2 in members)
				{
					if (memberDescription2.IsStatic == flag && memberDescription2.IsPropertyOrField && memberDescription2.TryMakeAccessor(boundExpression2, out boundExpression))
					{
						break;
					}
				}
			}
			if (boundExpression == null)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE, propertyOrFieldName, type), node);
				return false;
			}
			if (useNullPropagation & flag)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF, type));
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
