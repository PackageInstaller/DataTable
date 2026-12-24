namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class InvokeBinder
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
			if (TryBindMethodCall(node, bindingContext, expectedType, out boundExpression, out bindingError))
			{
				return true;
			}
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			Expression boundExpression2 = null;
			if (!AnyBinder.TryBind(expression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				return false;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(boundExpression2.Type);
			if (!typeDescription.IsDelegate)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOINVOKENONDELEG, boundExpression2.Type), node);
				return false;
			}
			MemberDescription memberDescription = typeDescription.GetMembers("Invoke").FirstOrDefault((MemberDescription m) => m.IsMethod && !m.IsStatic);
			if (memberDescription == null)
			{
				throw new MissingMethodException(boundExpression2.Type.FullName, "Invoke");
			}
			float expressionQuality = 0f;
			if (!memberDescription.TryMakeCall(boundExpression2, arguments, bindingContext, out boundExpression, out expressionQuality))
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOBINDDELEG, boundExpression2.Type, memberDescription), node);
				return false;
			}
			return true;
		}

		public static bool TryBindMethodCall(SyntaxTreeNode node, BindingContext bindingContext, TypeDescription expectedType, out Expression boundExpression, out Exception bindingError)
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
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			if (expression.GetExpressionType(throwOnError: true) != "PropertyOrField")
			{
				return false;
			}
			SyntaxTreeNode expression2 = expression.GetExpression(throwOnError: false);
			Expression boundExpression2 = null;
			Type type = null;
			TypeReference typeReference = null;
			bool flag = false;
			if (expression2 == null && bindingContext.Global != null)
			{
				boundExpression2 = bindingContext.Global;
				type = boundExpression2.Type;
				flag = false;
			}
			else
			{
				if (expression2 == null)
				{
					string propertyOrFieldName = expression.GetPropertyOrFieldName(throwOnError: false);
					bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVENAME, propertyOrFieldName ?? "<unknown>"), node);
					return false;
				}
				if (BindingContext.TryGetTypeReference(expression2, out typeReference) && bindingContext.TryResolveType(typeReference, out type))
				{
					flag = true;
				}
				else
				{
					if (!AnyBinder.TryBind(expression2, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
					{
						if (typeReference != null && bindingError == null)
						{
							bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVETYPE, typeReference), node);
						}
						return false;
					}
					flag = false;
					type = boundExpression2.Type;
				}
			}
			TypeReference methodReference = null;
			if (type == null || !BindingContext.TryGetMethodReference(expression, out methodReference))
			{
				return false;
			}
			MemberDescription[] members = TypeDescription.GetTypeDescription(type).GetMembers(methodReference.Name);
			foreach (MemberDescription memberDescription in members)
			{
				if (memberDescription.IsMethod && memberDescription.IsStatic == flag)
				{
					return CallBinder.TryBind(new SyntaxTreeNode(new Dictionary<string, object>
					{
						{
							"expression",
							((object)boundExpression2) ?? ((object)type)
						},
						{
							"arguments",
							node.GetValueOrDefault<object>("arguments")
						},
						{ "method", methodReference },
						{
							"useNullPropagation",
							expression.GetValueOrDefault<object>("useNullPropagation")
						},
						{
							"$lineNum",
							expression.GetValueOrDefault<object>("$lineNum")
						},
						{
							"$columnNum",
							expression.GetValueOrDefault<object>("$columnNum")
						},
						{
							"$tokenLength",
							expression.GetValueOrDefault<object>("$tokenLength")
						}
					}), bindingContext, expectedType, out boundExpression, out bindingError);
				}
			}
			return false;
		}
	}
}
