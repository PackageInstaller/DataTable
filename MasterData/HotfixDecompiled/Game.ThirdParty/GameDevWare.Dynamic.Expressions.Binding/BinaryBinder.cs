namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal static class BinaryBinder
	{
		private static readonly Func<object, object, string> StringConcat = string.Concat;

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
			SyntaxTreeNode leftExpression = node.GetLeftExpression(throwOnError: true);
			SyntaxTreeNode rightExpression = node.GetRightExpression(throwOnError: true);
			Expression boundExpression2 = null;
			Expression boundExpression3 = null;
			if (!AnyBinder.TryBindInNewScope(leftExpression, bindingContext, TypeDescription.ObjectType, out boundExpression2, out bindingError))
			{
				return false;
			}
			if (!AnyBinder.TryBindInNewScope(rightExpression, bindingContext, TypeDescription.ObjectType, out boundExpression3, out bindingError))
			{
				return false;
			}
			switch (expressionType)
			{
			case "Add":
				if (boundExpression2.Type == typeof(string) || boundExpression3.Type == typeof(string))
				{
					boundExpression = Expression.Call(StringConcat.Method, Expression.Convert(boundExpression2, typeof(object)), Expression.Convert(boundExpression3, typeof(object)));
				}
				else if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Add, out boundExpression))
				{
					boundExpression = Expression.Add(boundExpression2, boundExpression3);
				}
				break;
			case "AddChecked":
				if (boundExpression2.Type == typeof(string) || boundExpression3.Type == typeof(string))
				{
					boundExpression = Expression.Call(StringConcat.Method, Expression.Convert(boundExpression2, typeof(object)), Expression.Convert(boundExpression3, typeof(object)));
				}
				else if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.AddChecked, out boundExpression))
				{
					boundExpression = Expression.AddChecked(boundExpression2, boundExpression3);
				}
				break;
			case "Subtract":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Subtract, out boundExpression))
				{
					boundExpression = Expression.Subtract(boundExpression2, boundExpression3);
				}
				break;
			case "SubtractChecked":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.SubtractChecked, out boundExpression))
				{
					boundExpression = Expression.SubtractChecked(boundExpression2, boundExpression3);
				}
				break;
			case "LeftShift":
				ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.LeftShift, out boundExpression);
				ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression3, ExpressionType.LeftShift, out boundExpression);
				boundExpression = Expression.LeftShift(boundExpression2, boundExpression3);
				break;
			case "RightShift":
				ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression2, ExpressionType.RightShift, out boundExpression);
				ExpressionUtils.TryPromoteUnaryOperation(ref boundExpression3, ExpressionType.RightShift, out boundExpression);
				boundExpression = Expression.RightShift(boundExpression2, boundExpression3);
				break;
			case "GreaterThan":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.GreaterThan, out boundExpression))
				{
					boundExpression = Expression.GreaterThan(boundExpression2, boundExpression3);
				}
				break;
			case "GreaterThanOrEqual":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.GreaterThanOrEqual, out boundExpression))
				{
					boundExpression = Expression.GreaterThanOrEqual(boundExpression2, boundExpression3);
				}
				break;
			case "LessThan":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.LessThan, out boundExpression))
				{
					boundExpression = Expression.LessThan(boundExpression2, boundExpression3);
				}
				break;
			case "LessThanOrEqual":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.LessThanOrEqual, out boundExpression))
				{
					boundExpression = Expression.LessThanOrEqual(boundExpression2, boundExpression3);
				}
				break;
			case "Power":
			{
				TypeDescription typeDescription = TypeDescription.GetTypeDescription(boundExpression2.Type);
				TypeDescription typeDescription2 = (typeDescription.IsNullable ? typeDescription.UnderlyingType : typeDescription);
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Power, out boundExpression))
				{
					TypeDescription typeDescription3 = TypeDescription.GetTypeDescription(boundExpression2.Type);
					TypeDescription typeDescription4 = (typeDescription3.IsNullable ? typeDescription3.UnderlyingType : typeDescription3);
					bool flag = typeDescription.IsNullable || typeDescription3.IsNullable;
					if (typeDescription4 != typeof(double) && boundExpression2.Type == boundExpression3.Type)
					{
						boundExpression2 = Expression.ConvertChecked(boundExpression2, flag ? typeof(double?) : typeof(double));
						boundExpression3 = Expression.ConvertChecked(boundExpression3, flag ? typeof(double?) : typeof(double));
					}
					boundExpression = Expression.Power(boundExpression2, boundExpression3);
					if (typeDescription != typeof(double))
					{
						boundExpression = Expression.ConvertChecked(boundExpression, flag ? typeDescription2.GetNullableType() : typeDescription2);
					}
				}
				break;
			}
			case "Divide":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Divide, out boundExpression))
				{
					boundExpression = Expression.Divide(boundExpression2, boundExpression3);
				}
				break;
			case "Multiply":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Multiply, out boundExpression))
				{
					boundExpression = Expression.Multiply(boundExpression2, boundExpression3);
				}
				break;
			case "MultiplyChecked":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.MultiplyChecked, out boundExpression))
				{
					boundExpression = Expression.MultiplyChecked(boundExpression2, boundExpression3);
				}
				break;
			case "Modulo":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Modulo, out boundExpression))
				{
					boundExpression = Expression.Modulo(boundExpression2, boundExpression3);
				}
				break;
			case "Equal":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Equal, out boundExpression))
				{
					boundExpression = Expression.Equal(boundExpression2, boundExpression3);
				}
				break;
			case "NotEqual":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.NotEqual, out boundExpression))
				{
					boundExpression = Expression.NotEqual(boundExpression2, boundExpression3);
				}
				break;
			case "And":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.And, out boundExpression))
				{
					boundExpression = Expression.And(boundExpression2, boundExpression3);
				}
				break;
			case "Or":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Or, out boundExpression))
				{
					boundExpression = Expression.Or(boundExpression2, boundExpression3);
				}
				break;
			case "ExclusiveOr":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.ExclusiveOr, out boundExpression))
				{
					boundExpression = Expression.ExclusiveOr(boundExpression2, boundExpression3);
				}
				break;
			case "AndAlso":
				boundExpression = Expression.AndAlso(boundExpression2, boundExpression3);
				break;
			case "OrElse":
				boundExpression = Expression.OrElse(boundExpression2, boundExpression3);
				break;
			case "Coalesce":
				if (!ExpressionUtils.TryPromoteBinaryOperation(ref boundExpression2, ref boundExpression3, ExpressionType.Coalesce, out boundExpression))
				{
					boundExpression = Expression.Coalesce(boundExpression2, boundExpression3);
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
