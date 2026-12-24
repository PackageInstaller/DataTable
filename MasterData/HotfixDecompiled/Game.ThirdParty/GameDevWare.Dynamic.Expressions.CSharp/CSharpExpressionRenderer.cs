namespace GameDevWare.Dynamic.Expressions.CSharp
{
	public static class CSharpExpressionRenderer
	{
		public static string Render(this SyntaxTreeNode node, bool checkedScope = true)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			StringBuilder stringBuilder = new StringBuilder();
			Render(node, stringBuilder, wrapped: true, checkedScope);
			return stringBuilder.ToString();
		}

		public static string Render(this Expression expression, bool checkedScope = true)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			StringBuilder stringBuilder = new StringBuilder();
			Render(expression, stringBuilder, wrapped: true, checkedScope);
			return stringBuilder.ToString();
		}

		private static void Render(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object value = null;
			if (!node.TryGetValue("expressionType", out value) || !(value is string))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expressionType"));
			}
			try
			{
				string text = (string)value;
				switch (text)
				{
				case "Invoke":
				case "Index":
					RenderInvokeOrIndex(node, builder, checkedScope);
					break;
				case "Enclose":
				case "UncheckedScope":
				case "CheckedScope":
				case "Group":
					RenderGroup(node, builder, checkedScope);
					break;
				case "Constant":
					RenderConstant(node, builder);
					break;
				case "PropertyOrField":
					RenderPropertyOrField(node, builder, checkedScope);
					break;
				case "TypeOf":
					RenderTypeOf(node, builder);
					break;
				case "Default":
					RenderDefault(node, builder);
					break;
				case "NewArrayBounds":
				case "New":
					RenderNew(node, builder, checkedScope);
					break;
				case "UnaryPlus":
				case "Negate":
				case "NegateChecked":
				case "Not":
				case "Complement":
					RenderUnary(node, builder, wrapped, checkedScope);
					break;
				case "Divide":
				case "Multiply":
				case "MultiplyChecked":
				case "Modulo":
				case "Add":
				case "AddChecked":
				case "Subtract":
				case "SubtractChecked":
				case "LeftShift":
				case "RightShift":
				case "GreaterThan":
				case "GreaterThanOrEqual":
				case "LessThan":
				case "LessThanOrEqual":
				case "Equal":
				case "NotEqual":
				case "And":
				case "Or":
				case "ExclusiveOr":
				case "AndAlso":
				case "OrElse":
				case "Coalesce":
					RenderBinary(node, builder, wrapped, checkedScope);
					break;
				case "Condition":
					RenderCondition(node, builder, wrapped, checkedScope);
					break;
				case "Convert":
				case "ConvertChecked":
				case "TypeIs":
				case "TypeAs":
					RenderTypeBinary(node, builder, wrapped, checkedScope);
					break;
				case "Lambda":
					RenderLambda(node, builder, wrapped, checkedScope);
					break;
				default:
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, text));
				}
			}
			catch (InvalidOperationException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_RENDERFAILED, value, ex3.Message), ex3);
			}
		}

		private static void RenderTypeBinary(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			string expressionType = node.GetExpressionType(throwOnError: true);
			object typeName = node.GetTypeName(throwOnError: true);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			Convert.ToString(typeName, Constants.DefaultFormatProvider);
			bool flag = expressionType == "ConvertChecked" || (!(expressionType == "Convert") && checkedScope);
			bool flag2 = false;
			if (flag && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag2 = true;
			}
			else if (!flag & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag2 = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag2 = true;
			}
			switch (expressionType)
			{
			case "ConvertChecked":
			case "Convert":
				builder.Append("(");
				RenderTypeName(typeName, builder);
				builder.Append(")");
				Render(expression, builder, wrapped: false, flag);
				break;
			case "TypeIs":
				Render(expression, builder, wrapped: false, checkedScope);
				builder.Append(" is ");
				RenderTypeName(typeName, builder);
				break;
			case "TypeAs":
				Render(expression, builder, wrapped: false, checkedScope);
				builder.Append(" as ");
				RenderTypeName(typeName, builder);
				break;
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expressionType));
			}
			if (flag2)
			{
				builder.Append(")");
			}
		}

		private static void RenderCondition(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object value = null;
			if (!node.TryGetValue("test", out value) || !(value is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "test", node.GetTypeName(throwOnError: true)));
			}
			object value2 = null;
			if (!node.TryGetValue("ifTrue", out value2) || !(value2 is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "ifTrue", node.GetTypeName(throwOnError: true)));
			}
			object value3 = null;
			if (!node.TryGetValue("ifFalse", out value3) || !(value3 is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "ifFalse", node.GetTypeName(throwOnError: true)));
			}
			SyntaxTreeNode node2 = (SyntaxTreeNode)value;
			SyntaxTreeNode node3 = (SyntaxTreeNode)value2;
			SyntaxTreeNode node4 = (SyntaxTreeNode)value3;
			if (!wrapped)
			{
				builder.Append("(");
			}
			Render(node2, builder, wrapped: true, checkedScope);
			builder.Append(" ? ");
			Render(node3, builder, wrapped: true, checkedScope);
			builder.Append(" : ");
			Render(node4, builder, wrapped: true, checkedScope);
			if (!wrapped)
			{
				builder.Append(")");
			}
		}

		private static void RenderBinary(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			string expressionType = node.GetExpressionType(throwOnError: true);
			object value = null;
			if (!node.TryGetValue("left", out value) || !(value is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "left", expressionType));
			}
			object value2 = null;
			if (!node.TryGetValue("right", out value2) || !(value2 is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "right", expressionType));
			}
			SyntaxTreeNode node2 = (SyntaxTreeNode)value;
			SyntaxTreeNode node3 = (SyntaxTreeNode)value2;
			int num;
			switch (expressionType)
			{
			default:
				num = (checkedScope ? 1 : 0);
				break;
			case "Multiply":
			case "Add":
			case "Subtract":
				num = 0;
				break;
			case "MultiplyChecked":
			case "AddChecked":
			case "SubtractChecked":
				num = 1;
				break;
			}
			bool flag = (byte)num != 0;
			bool flag2 = false;
			if (flag && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag2 = true;
			}
			else if (!flag & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag2 = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag2 = true;
			}
			Render(node2, builder, wrapped: false, flag);
			switch (expressionType)
			{
			case "Divide":
				builder.Append(" / ");
				break;
			case "MultiplyChecked":
			case "Multiply":
				builder.Append(" * ");
				break;
			case "Modulo":
				builder.Append(" % ");
				break;
			case "AddChecked":
			case "Add":
				builder.Append(" + ");
				break;
			case "SubtractChecked":
			case "Subtract":
				builder.Append(" - ");
				break;
			case "LeftShift":
				builder.Append(" << ");
				break;
			case "RightShift":
				builder.Append(" >> ");
				break;
			case "GreaterThan":
				builder.Append(" > ");
				break;
			case "GreaterThanOrEqual":
				builder.Append(" >= ");
				break;
			case "LessThan":
				builder.Append(" < ");
				break;
			case "LessThanOrEqual":
				builder.Append(" <= ");
				break;
			case "Equal":
				builder.Append(" == ");
				break;
			case "NotEqual":
				builder.Append(" != ");
				break;
			case "And":
				builder.Append(" & ");
				break;
			case "Or":
				builder.Append(" | ");
				break;
			case "ExclusiveOr":
				builder.Append(" ^ ");
				break;
			case "Power":
				builder.Append(" ** ");
				break;
			case "AndAlso":
				builder.Append(" && ");
				break;
			case "OrElse":
				builder.Append(" || ");
				break;
			case "Coalesce":
				builder.Append(" ?? ");
				break;
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expressionType));
			}
			Render(node3, builder, wrapped: false, flag);
			if (flag2)
			{
				builder.Append(")");
			}
		}

		private static void RenderUnary(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object value = null;
			if (!node.TryGetValue("expressionType", out value) || !(value is string))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expressionType"));
			}
			string text = (string)value;
			object value2 = null;
			if (!node.TryGetValue("expression", out value2) || !(value2 is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expression", text));
			}
			SyntaxTreeNode node2 = (SyntaxTreeNode)value2;
			bool flag = text == "NegateChecked" || (!(text == "Negate") && checkedScope);
			bool flag2 = false;
			if (flag && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag2 = true;
			}
			else if (!flag & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag2 = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag2 = true;
			}
			switch (text)
			{
			case "UnaryPlus":
				builder.Append("+");
				break;
			case "NegateChecked":
			case "Negate":
				builder.Append("-");
				break;
			case "Not":
				builder.Append("!");
				break;
			case "Complement":
				builder.Append("~");
				break;
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, text));
			}
			Render(node2, builder, wrapped: false, flag);
			if (flag2)
			{
				builder.Append(")");
			}
		}

		private static void RenderNew(SyntaxTreeNode node, StringBuilder builder, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			string expressionType = node.GetExpressionType(throwOnError: true);
			object typeName = node.GetTypeName(throwOnError: true);
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			builder.Append("new ");
			RenderTypeName(typeName, builder);
			if (expressionType == "NewArrayBounds")
			{
				builder.Append("[");
			}
			else
			{
				builder.Append("(");
			}
			RenderArguments(arguments, builder, checkedScope);
			if (expressionType == "NewArrayBounds")
			{
				builder.Append("]");
			}
			else
			{
				builder.Append(")");
			}
		}

		private static void RenderDefault(SyntaxTreeNode node, StringBuilder builder)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object typeName = node.GetTypeName(throwOnError: true);
			builder.Append("default(");
			RenderTypeName(typeName, builder);
			builder.Append(")");
		}

		private static void RenderTypeOf(SyntaxTreeNode node, StringBuilder builder)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object typeName = node.GetTypeName(throwOnError: true);
			builder.Append("typeof(");
			RenderTypeName(typeName, builder);
			builder.Append(")");
		}

		private static void RenderPropertyOrField(SyntaxTreeNode node, StringBuilder builder, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			SyntaxTreeNode expression = node.GetExpression(throwOnError: false);
			string propertyOrFieldName = node.GetPropertyOrFieldName(throwOnError: true);
			bool useNullPropagation = node.GetUseNullPropagation(throwOnError: false);
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			if (expression != null)
			{
				Render(expression, builder, wrapped: false, checkedScope);
				if (useNullPropagation)
				{
					builder.Append("?.");
				}
				else
				{
					builder.Append(".");
				}
			}
			builder.Append(propertyOrFieldName);
			if (arguments == null || arguments.Count <= 0)
			{
				return;
			}
			builder.Append("<");
			for (int i = 0; i < arguments.Count; i++)
			{
				if (i != 0)
				{
					builder.Append(",");
				}
				SyntaxTreeNode value = null;
				if (arguments.TryGetValue(i, out value))
				{
					Render(value, builder, wrapped: true, checkedScope);
				}
			}
			builder.Append(">");
		}

		private static void RenderConstant(SyntaxTreeNode node, StringBuilder builder)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object value = null;
			object value2 = null;
			if (!node.TryGetValue("type", out value) || !(value is string))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "type", node.GetExpressionType(throwOnError: true)));
			}
			if (!node.TryGetValue("value", out value2))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "value", node.GetExpressionType(throwOnError: true)));
			}
			if (value2 == null)
			{
				builder.Append("null");
				return;
			}
			string text = Convert.ToString(value, Constants.DefaultFormatProvider);
			string text2 = Convert.ToString(value2, Constants.DefaultFormatProvider);
			switch (text)
			{
			case "System.Char":
			case "Char":
			case "char":
				RenderTextLiteral(text2, builder, isChar: true);
				break;
			case "System.String":
			case "String":
			case "string":
				RenderTextLiteral(text2, builder, isChar: false);
				break;
			case "UInt16":
			case "System.UInt16":
			case "ushort":
			case "UInt32":
			case "System.UInt32":
			case "uint":
				builder.Append(text2);
				builder.Append("u");
				break;
			case "UInt64":
			case "System.UInt64":
			case "ulong":
				builder.Append(text2);
				builder.Append("ul");
				break;
			case "Int64":
			case "System.Int64":
			case "long":
				builder.Append(text2);
				builder.Append("l");
				break;
			case "Single":
			case "System.Single":
			case "float":
				builder.Append(text2);
				builder.Append("f");
				break;
			case "Double":
			case "System.Double":
			case "double":
				builder.Append(text2);
				if (text2.IndexOf('.') == -1)
				{
					builder.Append("d");
				}
				break;
			case "Decimal":
			case "System.Decimal":
			case "decimal":
				builder.Append(text2);
				builder.Append("m");
				break;
			case "Boolean":
			case "System.Boolean":
			case "bool":
				builder.Append(text2.ToLowerInvariant());
				break;
			default:
				builder.Append(text2);
				break;
			}
		}

		private static void RenderGroup(SyntaxTreeNode node, StringBuilder builder, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object value = null;
			if (!node.TryGetValue("expressionType", out value) || !(value is string))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expressionType"));
			}
			string text = (string)value;
			object value2 = null;
			if (!node.TryGetValue("expression", out value2) || !(value2 is SyntaxTreeNode))
			{
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expression", text));
			}
			SyntaxTreeNode node2 = (SyntaxTreeNode)value2;
			if (text == "UncheckedScope")
			{
				builder.Append("unchecked");
			}
			if (text == "CheckedScope")
			{
				builder.Append("checked");
			}
			builder.Append("(");
			Render(node2, builder, wrapped: true, checkedScope);
			builder.Append(")");
		}

		private static void RenderInvokeOrIndex(SyntaxTreeNode node, StringBuilder builder, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			string expressionType = node.GetExpressionType(throwOnError: true);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			bool useNullPropagation = node.GetUseNullPropagation(throwOnError: false);
			Render(expression, builder, wrapped: false, checkedScope);
			string value;
			if (expressionType == "Invoke")
			{
				value = "(";
			}
			else
			{
				value = (useNullPropagation ? "?[" : "[");
			}
			builder.Append(value);
			RenderArguments(arguments, builder, checkedScope);
			builder.Append((expressionType == "Invoke") ? ")" : "]");
		}

		private static void RenderLambda(SyntaxTreeNode node, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (node == null)
			{
				throw new ArgumentException("node");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			if (!wrapped)
			{
				builder.Append("(");
			}
			ArgumentsTree arguments = node.GetArguments(throwOnError: false);
			SyntaxTreeNode expression = node.GetExpression(throwOnError: true);
			if (arguments.Count != 1)
			{
				builder.Append("(");
			}
			bool flag = true;
			foreach (SyntaxTreeNode value in arguments.Values)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				Render(value, builder, wrapped: true, checkedScope);
				flag = false;
			}
			if (arguments.Count != 1)
			{
				builder.Append(")");
			}
			builder.Append(" => ");
			Render(expression, builder, wrapped: false, checkedScope);
			if (!wrapped)
			{
				builder.Append(")");
			}
		}

		private static void RenderArguments(ArgumentsTree arguments, StringBuilder builder, bool checkedScope)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			bool flag = true;
			foreach (string key in arguments.Keys)
			{
				SortedDictionary<int, SyntaxTreeNode> sortedDictionary = new SortedDictionary<int, SyntaxTreeNode>();
				SortedDictionary<string, SyntaxTreeNode> sortedDictionary2 = new SortedDictionary<string, SyntaxTreeNode>();
				int result = 0;
				if (int.TryParse(key, out result))
				{
					sortedDictionary[result] = arguments[key];
				}
				else
				{
					sortedDictionary2[key] = arguments[key];
				}
				foreach (SyntaxTreeNode value in sortedDictionary.Values)
				{
					if (!flag)
					{
						builder.Append(", ");
					}
					Render(value, builder, wrapped: true, checkedScope);
					flag = false;
				}
				foreach (KeyValuePair<string, SyntaxTreeNode> item in sortedDictionary2)
				{
					if (!flag)
					{
						builder.Append(", ");
					}
					builder.Append(item.Key).Append(": ");
					Render(item.Value, builder, wrapped: true, checkedScope);
					flag = false;
				}
			}
		}

		private static void RenderTypeName(object typeName, StringBuilder builder)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (typeName is SyntaxTreeNode)
			{
				Render((SyntaxTreeNode)typeName, builder, wrapped: true, checkedScope: true);
			}
			else
			{
				builder.Append(Convert.ToString(typeName, Constants.DefaultFormatProvider));
			}
		}

		private static void Render(Expression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			switch (expression.NodeType)
			{
			case ExpressionType.Add:
			case ExpressionType.AddChecked:
			case ExpressionType.And:
			case ExpressionType.AndAlso:
			case ExpressionType.Coalesce:
			case ExpressionType.Divide:
			case ExpressionType.Equal:
			case ExpressionType.ExclusiveOr:
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LeftShift:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
			case ExpressionType.Modulo:
			case ExpressionType.Multiply:
			case ExpressionType.MultiplyChecked:
			case ExpressionType.NotEqual:
			case ExpressionType.Or:
			case ExpressionType.OrElse:
			case ExpressionType.Power:
			case ExpressionType.RightShift:
			case ExpressionType.Subtract:
			case ExpressionType.SubtractChecked:
				RenderBinary((BinaryExpression)expression, builder, wrapped, checkedScope);
				break;
			case ExpressionType.Negate:
			case ExpressionType.UnaryPlus:
			case ExpressionType.NegateChecked:
			case ExpressionType.Not:
				RenderUnary((UnaryExpression)expression, builder, wrapped, checkedScope);
				break;
			case ExpressionType.ArrayLength:
				Render(((UnaryExpression)expression).Operand, builder, wrapped: false, checkedScope);
				builder.Append(".Length");
				break;
			case ExpressionType.ArrayIndex:
				RenderArrayIndex(expression, builder, checkedScope);
				break;
			case ExpressionType.Call:
				RenderCall((MethodCallExpression)expression, builder, checkedScope);
				break;
			case ExpressionType.Conditional:
				RenderCondition((ConditionalExpression)expression, builder, wrapped, checkedScope);
				break;
			case ExpressionType.Convert:
			case ExpressionType.ConvertChecked:
				RenderConvert((UnaryExpression)expression, builder, wrapped, checkedScope);
				break;
			case ExpressionType.Invoke:
			{
				InvocationExpression invocationExpression = (InvocationExpression)expression;
				Render(invocationExpression.Expression, builder, wrapped: false, checkedScope);
				builder.Append("(");
				RenderArguments(invocationExpression.Arguments, builder, checkedScope);
				builder.Append(")");
				break;
			}
			case ExpressionType.Constant:
				RenderConstant((ConstantExpression)expression, builder);
				break;
			case ExpressionType.Parameter:
			{
				ParameterExpression parameterExpression = (ParameterExpression)expression;
				builder.Append(parameterExpression.Name);
				break;
			}
			case ExpressionType.Quote:
				Render(((UnaryExpression)expression).Operand, builder, wrapped: true, checkedScope);
				break;
			case ExpressionType.MemberAccess:
				RenderMemberAccess((MemberExpression)expression, builder, checkedScope);
				break;
			case ExpressionType.TypeAs:
			{
				UnaryExpression unaryExpression = (UnaryExpression)expression;
				Render(unaryExpression.Operand, builder, wrapped: false, checkedScope);
				builder.Append(" as ");
				RenderType(unaryExpression.Type, builder);
				break;
			}
			case ExpressionType.TypeIs:
			{
				TypeBinaryExpression typeBinaryExpression = (TypeBinaryExpression)expression;
				Render(typeBinaryExpression.Expression, builder, wrapped: false, checkedScope);
				builder.Append(" is ");
				RenderType(typeBinaryExpression.TypeOperand, builder);
				break;
			}
			case ExpressionType.Lambda:
				RenderLambda((LambdaExpression)expression, builder, wrapped, checkedScope);
				break;
			case ExpressionType.New:
				RenderNew((NewExpression)expression, builder, checkedScope);
				break;
			case ExpressionType.ListInit:
				RenderListInit((ListInitExpression)expression, builder, checkedScope);
				break;
			case ExpressionType.MemberInit:
				RenderMemberInit((MemberInitExpression)expression, builder, checkedScope);
				break;
			case ExpressionType.NewArrayInit:
			case ExpressionType.NewArrayBounds:
				RenderNewArray((NewArrayExpression)expression, builder, checkedScope);
				break;
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expression.Type));
			}
		}

		private static void RenderCondition(ConditionalExpression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (!wrapped)
			{
				builder.Append("(");
			}
			Render(expression.Test, builder, wrapped: true, checkedScope);
			builder.Append(" ? ");
			Render(expression.IfTrue, builder, wrapped: true, checkedScope);
			builder.Append(" : ");
			Render(expression.IfFalse, builder, wrapped: true, checkedScope);
			if (!wrapped)
			{
				builder.Append(")");
			}
		}

		private static void RenderConvert(UnaryExpression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (!expression.Type.IsInterface && expression.Type.IsAssignableFrom(expression.Operand.Type))
			{
				Render(expression.Operand, builder, wrapped: true, checkedScope);
				return;
			}
			bool flag = false;
			bool flag2 = expression.NodeType == ExpressionType.ConvertChecked;
			if (flag2 && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag = true;
			}
			else if (!flag2 & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag = true;
			}
			builder.Append("(");
			RenderType(expression.Type, builder);
			builder.Append(")");
			Render(expression.Operand, builder, wrapped: false, checkedScope);
			if (flag)
			{
				builder.Append(")");
			}
		}

		private static void RenderNewArray(NewArrayExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			if (expression.NodeType == ExpressionType.NewArrayBounds)
			{
				builder.Append("new ");
				RenderType(expression.Type.GetElementType(), builder);
				builder.Append("[");
				bool flag = true;
				foreach (Expression expression2 in expression.Expressions)
				{
					if (!flag)
					{
						builder.Append(", ");
					}
					Render(expression2, builder, wrapped: false, checkedScope);
					flag = false;
				}
				builder.Append("]");
				return;
			}
			builder.Append("new ");
			RenderType(expression.Type.GetElementType(), builder);
			builder.Append("[] { ");
			bool flag2 = true;
			foreach (Expression expression3 in expression.Expressions)
			{
				if (!flag2)
				{
					builder.Append(", ");
				}
				Render(expression3, builder, wrapped: false, checkedScope);
				flag2 = false;
			}
			builder.Append(" }");
		}

		private static void RenderMemberInit(MemberInitExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			RenderNew(expression.NewExpression, builder, checkedScope);
			if (expression.Bindings.Count <= 0)
			{
				return;
			}
			builder.Append(" { ");
			bool flag = true;
			foreach (MemberBinding binding in expression.Bindings)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				RenderMemberBinding(binding, builder, checkedScope);
				flag = false;
			}
			builder.Append(" }");
		}

		private static void RenderListInit(ListInitExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			RenderNew(expression.NewExpression, builder, checkedScope);
			if (expression.Initializers.Count <= 0)
			{
				return;
			}
			builder.Append(" { ");
			bool flag = true;
			foreach (ElementInit initializer in expression.Initializers)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				RenderListInitializer(initializer, builder, checkedScope);
				flag = false;
			}
			builder.Append(" }");
		}

		private static void RenderLambda(LambdaExpression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			builder.Append("new ");
			RenderType(expression.Type, builder);
			builder.Append(" (");
			if (expression.Parameters.Count != 1)
			{
				builder.Append("(");
			}
			bool flag = true;
			foreach (ParameterExpression parameter in expression.Parameters)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				builder.Append(parameter.Name);
				flag = false;
			}
			if (expression.Parameters.Count != 1)
			{
				builder.Append(")");
			}
			builder.Append(" => ");
			Render(expression.Body, builder, wrapped: false, checkedScope);
			builder.Append(")");
		}

		private static void RenderNew(NewExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			ReadOnlyCollection<Expression> readOnlyCollection = expression.Arguments;
			if (expression.Members != null && expression.Members.Count > 0)
			{
				readOnlyCollection = readOnlyCollection.Take(expression.Constructor.GetParameters().Length).ToList().AsReadOnly();
			}
			builder.Append("new ");
			RenderType(expression.Constructor.DeclaringType, builder);
			builder.Append("(");
			RenderArguments(readOnlyCollection, builder, checkedScope);
			builder.Append(")");
			if (expression.Members == null || expression.Members.Count <= 0)
			{
				return;
			}
			bool flag = true;
			int num = readOnlyCollection.Count;
			builder.Append(" { ");
			foreach (MemberInfo member in expression.Members)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				builder.Append(member.Name).Append(" = ");
				Render(expression.Arguments[num], builder, wrapped: true, checkedScope);
				flag = false;
				num++;
			}
			builder.Append(" }");
		}

		private static void RenderMemberAccess(MemberExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			PropertyInfo propertyInfo = expression.Member as PropertyInfo;
			FieldInfo fieldInfo = expression.Member as FieldInfo;
			Type declaringType = expression.Member.DeclaringType;
			bool flag = (fieldInfo != null && fieldInfo.IsStatic) || (propertyInfo != null && propertyInfo.GetGetMethod(nonPublic: true) != null && propertyInfo.GetGetMethod(nonPublic: true).IsStatic);
			if (expression.Expression != null)
			{
				Render(expression.Expression, builder, wrapped: false, checkedScope);
				builder.Append(".");
			}
			else if (flag && declaringType != null)
			{
				RenderType(declaringType, builder);
				builder.Append(".");
			}
			builder.Append(expression.Member.Name);
		}

		private static void RenderCall(MethodCallExpression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			bool flag = expression.NodeType == ExpressionType.ArrayIndex;
			if (expression.Method.IsStatic)
			{
				Type declaringType = expression.Method.DeclaringType;
				if (declaringType != null)
				{
					RenderType(declaringType, builder);
				}
			}
			else
			{
				Render(expression.Object, builder, wrapped: false, checkedScope);
			}
			if (flag)
			{
				builder.Append("[");
				RenderArguments(expression.Arguments, builder, checkedScope);
				builder.Append("]");
				return;
			}
			MethodInfo method = expression.Method;
			builder.Append(".");
			builder.Append(method.Name);
			if (method.IsGenericMethod)
			{
				builder.Append("<");
				Type[] genericArguments = method.GetGenericArguments();
				for (int i = 0; i < genericArguments.Length; i++)
				{
					RenderType(genericArguments[i], builder);
					builder.Append(',');
				}
				builder.Length--;
				builder.Append(">");
			}
			builder.Append("(");
			RenderArguments(expression.Arguments, builder, checkedScope);
			builder.Append(")");
		}

		private static void RenderArrayIndex(Expression expression, StringBuilder builder, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			BinaryExpression binaryExpression = expression as BinaryExpression;
			MethodCallExpression methodCallExpression = expression as MethodCallExpression;
			if (binaryExpression != null)
			{
				Render(binaryExpression.Left, builder, wrapped: false, checkedScope);
				builder.Append("[");
				Render(binaryExpression.Right, builder, wrapped: false, checkedScope);
				builder.Append("]");
				return;
			}
			if (methodCallExpression != null)
			{
				if (methodCallExpression.Method.IsStatic)
				{
					Type declaringType = methodCallExpression.Method.DeclaringType;
					if (declaringType != null)
					{
						RenderType(declaringType, builder);
						builder.Append(".");
					}
				}
				else
				{
					Render(methodCallExpression.Object, builder, wrapped: false, checkedScope);
				}
				builder.Append("[");
				RenderArguments(methodCallExpression.Arguments, builder, checkedScope);
				builder.Append("]");
				return;
			}
			throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION, expression.NodeType));
		}

		private static void RenderConstant(ConstantExpression expression, StringBuilder builder)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			if (expression.Value == null)
			{
				builder.Append("default(");
				RenderType(expression.Type, builder);
				builder.Append(")");
				return;
			}
			string text = Convert.ToString(expression.Value, Constants.DefaultFormatProvider);
			if (expression.Type == typeof(string))
			{
				RenderTextLiteral(text, builder, isChar: false);
			}
			else if (expression.Type == typeof(char))
			{
				RenderTextLiteral(text, builder, isChar: true);
			}
			else if (expression.Type == typeof(Type))
			{
				builder.Append("typeof(");
				RenderType((Type)expression.Value, builder);
				builder.Append(")");
			}
			else if (expression.Type == typeof(ushort) || expression.Type == typeof(uint))
			{
				builder.Append(text).Append("u");
			}
			else if (expression.Type == typeof(ulong))
			{
				builder.Append(text).Append("ul");
			}
			else if (expression.Type == typeof(long))
			{
				builder.Append(text).Append("l");
			}
			else if (expression.Type == typeof(float) || expression.Type == typeof(double))
			{
				bool flag = expression.Type == typeof(float);
				double d = Convert.ToDouble(expression.Value, Constants.DefaultFormatProvider);
				if (double.IsPositiveInfinity(d))
				{
					builder.Append(flag ? "System.Single.PositiveInfinity" : "System.Double.PositiveInfinity");
				}
				if (double.IsNegativeInfinity(d))
				{
					builder.Append(flag ? "System.Single.NegativeInfinity" : "System.Double.NegativeInfinity");
				}
				if (double.IsNaN(d))
				{
					builder.Append(flag ? "System.Single.NaN" : "System.Double.NaN");
				}
				else
				{
					builder.Append(d.ToString("R", Constants.DefaultFormatProvider));
				}
				builder.Append(flag ? "f" : "d");
			}
			else if (expression.Type == typeof(decimal))
			{
				builder.Append(text).Append("m");
			}
			else if (expression.Type == typeof(bool))
			{
				builder.Append(text.ToLowerInvariant());
			}
			else
			{
				if (!(expression.Type == typeof(byte)) && !(expression.Type == typeof(sbyte)) && !(expression.Type == typeof(short)) && !(expression.Type == typeof(int)))
				{
					throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION, expression.Type));
				}
				builder.Append(text);
			}
		}

		private static void RenderUnary(UnaryExpression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			bool flag = expression.NodeType == ExpressionType.NegateChecked || (expression.NodeType != ExpressionType.Negate && checkedScope);
			bool flag2 = false;
			if (flag && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag2 = true;
			}
			else if (!flag & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag2 = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag2 = true;
			}
			switch (expression.NodeType)
			{
			case ExpressionType.Negate:
			case ExpressionType.NegateChecked:
				builder.Append("-");
				break;
			case ExpressionType.UnaryPlus:
				builder.Append("+");
				break;
			case ExpressionType.Not:
			{
				TypeCode typeCode = Type.GetTypeCode(expression.Operand.Type);
				_ = typeCode - 4;
				_ = 11;
				builder.Append("~");
				break;
			}
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expression.Type));
			}
			Render(expression.Operand, builder, wrapped: false, checkedScope);
			if (flag2)
			{
				builder.Append(")");
			}
		}

		private static void RenderBinary(BinaryExpression expression, StringBuilder builder, bool wrapped, bool checkedScope)
		{
			if (expression == null)
			{
				throw new ArgumentException("expression");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			bool flag = expression.NodeType == ExpressionType.AddChecked || expression.NodeType == ExpressionType.MultiplyChecked || expression.NodeType == ExpressionType.SubtractChecked || (expression.NodeType != ExpressionType.Add && expression.NodeType != ExpressionType.Multiply && expression.NodeType != ExpressionType.Subtract && checkedScope);
			bool flag2 = false;
			if (flag && !checkedScope)
			{
				builder.Append("checked(");
				checkedScope = true;
				flag2 = true;
			}
			else if (!flag & checkedScope)
			{
				builder.Append("unchecked(");
				checkedScope = false;
				flag2 = true;
			}
			else if (!wrapped)
			{
				builder.Append("(");
				flag2 = true;
			}
			Render(expression.Left, builder, wrapped: false, checkedScope);
			switch (expression.NodeType)
			{
			case ExpressionType.And:
				builder.Append(" & ");
				break;
			case ExpressionType.AndAlso:
				builder.Append(" && ");
				break;
			case ExpressionType.Add:
			case ExpressionType.AddChecked:
				builder.Append(" + ");
				break;
			case ExpressionType.Coalesce:
				builder.Append(" ?? ");
				break;
			case ExpressionType.Divide:
				builder.Append(" / ");
				break;
			case ExpressionType.Equal:
				builder.Append(" == ");
				break;
			case ExpressionType.ExclusiveOr:
				builder.Append(" ^ ");
				break;
			case ExpressionType.GreaterThan:
				builder.Append(" > ");
				break;
			case ExpressionType.GreaterThanOrEqual:
				builder.Append(" >= ");
				break;
			case ExpressionType.LeftShift:
				builder.Append(" << ");
				break;
			case ExpressionType.LessThan:
				builder.Append(" < ");
				break;
			case ExpressionType.LessThanOrEqual:
				builder.Append(" <= ");
				break;
			case ExpressionType.Modulo:
				builder.Append(" % ");
				break;
			case ExpressionType.Multiply:
			case ExpressionType.MultiplyChecked:
				builder.Append(" * ");
				break;
			case ExpressionType.NotEqual:
				builder.Append(" != ");
				break;
			case ExpressionType.Or:
				builder.Append(" | ");
				break;
			case ExpressionType.OrElse:
				builder.Append(" || ");
				break;
			case ExpressionType.RightShift:
				builder.Append(" >> ");
				break;
			case ExpressionType.Subtract:
			case ExpressionType.SubtractChecked:
				builder.Append(" - ");
				break;
			case ExpressionType.Power:
				builder.Append(" ** ");
				break;
			default:
				throw new InvalidOperationException(string.Format(Resources.EXCEPTION_BIND_UNKNOWNEXPRTYPE, expression.Type));
			}
			Render(expression.Right, builder, wrapped: false, checkedScope);
			if (flag2)
			{
				builder.Append(")");
			}
		}

		private static void RenderArguments(ReadOnlyCollection<Expression> arguments, StringBuilder builder, bool checkedScope)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			bool flag = true;
			foreach (Expression argument in arguments)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				Render(argument, builder, wrapped: true, checkedScope);
				flag = false;
			}
		}

		private static void RenderMemberBinding(MemberBinding memberBinding, StringBuilder builder, bool checkedScope)
		{
			if (memberBinding == null)
			{
				throw new ArgumentException("memberBinding");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			builder.Append(memberBinding.Member.Name).Append(" = ");
			switch (memberBinding.BindingType)
			{
			case MemberBindingType.Assignment:
				Render(((MemberAssignment)memberBinding).Expression, builder, wrapped: true, checkedScope);
				break;
			case MemberBindingType.MemberBinding:
			{
				builder.Append("{ ");
				bool flag2 = true;
				foreach (MemberBinding binding in ((MemberMemberBinding)memberBinding).Bindings)
				{
					if (!flag2)
					{
						builder.Append(", ");
					}
					RenderMemberBinding(binding, builder, checkedScope);
					flag2 = false;
				}
				builder.Append("} ");
				break;
			}
			case MemberBindingType.ListBinding:
			{
				builder.Append(" { ");
				bool flag = true;
				foreach (ElementInit initializer in ((MemberListBinding)memberBinding).Initializers)
				{
					if (!flag)
					{
						builder.Append(", ");
					}
					RenderListInitializer(initializer, builder, checkedScope);
					flag = false;
				}
				builder.Append(" }");
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void RenderListInitializer(ElementInit initializer, StringBuilder builder, bool checkedScope)
		{
			if (initializer == null)
			{
				throw new ArgumentException("initializer");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			if (initializer.Arguments.Count == 1)
			{
				Render(initializer.Arguments[0], builder, wrapped: true, checkedScope);
				return;
			}
			bool flag = true;
			builder.Append("{ ");
			foreach (Expression argument in initializer.Arguments)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				Render(argument, builder, wrapped: true, checkedScope);
				flag = false;
			}
			builder.Append("}");
		}

		private static void RenderType(Type type, StringBuilder builder)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			int length = builder.Length;
			NameUtils.WriteFullName(type, builder, writeGenericArguments: true);
			NameUtils.RemoveGenericSuffix(builder, length, builder.Length - length);
		}

		private static void RenderTextLiteral(string value, StringBuilder builder, bool isChar)
		{
			if (value == null)
			{
				throw new ArgumentException("value");
			}
			if (builder == null)
			{
				throw new ArgumentException("builder");
			}
			if (isChar && value.Length != 1)
			{
				throw new ArgumentException(string.Format(Resources.EXCEPTION_BIND_INVALIDCHARLITERAL, value));
			}
			if (isChar)
			{
				builder.Append("'");
			}
			else
			{
				builder.Append("\"");
			}
			builder.Append(value);
			for (int i = builder.Length - value.Length; i < builder.Length; i++)
			{
				if (builder[i] == '"')
				{
					builder.Insert(i, '\\');
					i++;
				}
				else if (builder[i] == '\\')
				{
					builder.Insert(i, '\\');
					i++;
				}
				else if (builder[i] == '\0')
				{
					builder[i] = '0';
					builder.Insert(i, '\\');
					i++;
				}
				else if (builder[i] == '\r')
				{
					builder[i] = 'r';
					builder.Insert(i, '\\');
					i++;
				}
				else if (builder[i] == '\n')
				{
					builder[i] = 'n';
					builder.Insert(i, '\\');
					i++;
				}
			}
			if (isChar)
			{
				builder.Append("'");
			}
			else
			{
				builder.Append("\"");
			}
		}
	}
}
