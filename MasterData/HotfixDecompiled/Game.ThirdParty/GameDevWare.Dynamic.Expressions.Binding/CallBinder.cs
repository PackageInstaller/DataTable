namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class CallBinder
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
			Expression target = null;
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			object methodName = node.GetMethodName(throwOnError: true);
			bool useNullPropagation = node.GetUseNullPropagation(throwOnError: false);
			TypeReference methodReference = null;
			if (!BindingContext.TryGetMethodReference(methodName, out methodReference))
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVENAME, methodName), node);
				return false;
			}
			Type type = null;
			if (!TryBindTarget(node, bindingContext, out target, out type, out bindingError))
			{
				return false;
			}
			bool flag = target == null;
			float num = 0f;
			bool flag2 = methodReference.TypeArguments.Count > 0;
			Type[] array = null;
			if (flag2)
			{
				array = new Type[methodReference.TypeArguments.Count];
				for (int i = 0; i < array.Length; i++)
				{
					TypeReference typeReference = methodReference.TypeArguments[i];
					if (!bindingContext.TryResolveType(typeReference, out array[i]))
					{
						bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVETYPE, typeReference), node);
						return false;
					}
				}
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(type);
			MemberDescription[] members = typeDescription.GetMembers(methodReference.Name);
			foreach (MemberDescription memberDescription in members)
			{
				if (!memberDescription.IsMethod)
				{
					continue;
				}
				MemberDescription memberDescription2 = memberDescription;
				MethodInfo methodInfo = memberDescription;
				if (methodInfo == null || methodInfo.IsStatic != flag || methodInfo.IsGenericMethod != flag2 || (flag2 && memberDescription.GenericArgumentsCount != methodReference.TypeArguments.Count))
				{
					continue;
				}
				if (flag2)
				{
					try
					{
						memberDescription2 = memberDescription2.MakeGenericMethod(array);
						methodInfo = memberDescription2;
					}
					catch (ArgumentException ex)
					{
						bindingError = ex;
						continue;
					}
				}
				float expressionQuality = 0f;
				Expression expression = null;
				if (memberDescription2.TryMakeCall(target, arguments, bindingContext, out expression, out expressionQuality) && !float.IsNaN(expressionQuality) && !(expressionQuality <= num))
				{
					boundExpression = expression;
					num = expressionQuality;
					if (Math.Abs(expressionQuality - 1f) < float.Epsilon)
					{
						break;
					}
				}
			}
			if (bindingError != null)
			{
				return false;
			}
			if (boundExpression == null)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOBINDCALL, methodReference.Name, type, arguments.Count), node);
				return false;
			}
			if (useNullPropagation && target == null)
			{
				bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF, type));
				return false;
			}
			if (useNullPropagation && typeDescription.CanBeNull)
			{
				bindingContext.RegisterNullPropagationTarger(target);
			}
			return true;
		}

		private static bool TryBindTarget(SyntaxTreeNode node, BindingContext bindingContext, out Expression target, out Type type, out Exception bindingError)
		{
			type = null;
			target = null;
			bindingError = null;
			object value = null;
			if (node.TryGetValue("expression", out value))
			{
				if (value is Expression)
				{
					target = (Expression)value;
					type = target.Type;
					return true;
				}
				if (value is Type)
				{
					target = null;
					type = (Type)value;
					return true;
				}
			}
			SyntaxTreeNode expression = node.GetExpression(throwOnError: false);
			if (expression == null)
			{
				if (bindingContext.Global == null)
				{
					object methodName = node.GetMethodName(throwOnError: false);
					bindingError = new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_UNABLETORESOLVENAME, methodName ?? "<unknown>"), node);
					return false;
				}
				target = bindingContext.Global;
				type = target.Type;
			}
			else if (bindingContext.TryResolveType(expression, out type))
			{
				target = null;
			}
			else
			{
				if (!TryBind(expression, bindingContext, null, out target, out bindingError))
				{
					return false;
				}
				type = target.Type;
			}
			return true;
		}
	}
}
