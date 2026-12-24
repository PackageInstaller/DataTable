namespace GameDevWare.Dynamic.Expressions
{
	internal static class ExpressionUtils
	{
		public static readonly Expression NullConstant = Expression.Constant(null, typeof(object));

		public static readonly Expression TrueConstant = Expression.Constant(true);

		public static readonly Expression FalseConstant = Expression.Constant(false);

		public static readonly Expression NegativeSingle = Expression.Constant(-1f);

		public static readonly Expression NegativeDouble = Expression.Constant(-1.0);

		public static bool TryPromoteBinaryOperation(ref Expression leftOperand, ref Expression rightOperand, ExpressionType type, out Expression operation)
		{
			if (leftOperand == null)
			{
				throw new ArgumentNullException("leftOperand");
			}
			if (rightOperand == null)
			{
				throw new ArgumentNullException("rightOperand");
			}
			operation = null;
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(leftOperand.Type);
			TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(rightOperand.Type);
			TypeDescription typeDescription3 = (typeDescription.IsNullable ? typeDescription.UnderlyingType : typeDescription);
			TypeDescription typeDescription4 = (typeDescription2.IsNullable ? typeDescription2.UnderlyingType : typeDescription2);
			if (typeDescription3.IsEnum || typeDescription4.IsEnum)
			{
				return TryPromoteEnumBinaryOperation(ref leftOperand, typeDescription, ref rightOperand, typeDescription2, type, out operation);
			}
			if (typeDescription3.IsNumber && typeDescription4.IsNumber)
			{
				return TryPromoteNumberBinaryOperation(ref leftOperand, typeDescription, ref rightOperand, typeDescription2, type, out operation);
			}
			if (IsNull(leftOperand) && typeDescription2.CanBeNull)
			{
				typeDescription = typeDescription2;
				leftOperand = typeDescription2.DefaultExpression;
			}
			else if (IsNull(rightOperand) && typeDescription.CanBeNull)
			{
				typeDescription2 = typeDescription;
				rightOperand = typeDescription.DefaultExpression;
			}
			else if (typeDescription.IsNullable != typeDescription2.IsNullable)
			{
				leftOperand = ConvertToNullable(leftOperand, typeDescription);
				if (type != ExpressionType.Coalesce)
				{
					rightOperand = ConvertToNullable(rightOperand, typeDescription2);
				}
			}
			return false;
		}

		private static bool TryPromoteNumberBinaryOperation(ref Expression leftOperand, TypeDescription leftType, ref Expression rightOperand, TypeDescription rightType, ExpressionType type, out Expression operation)
		{
			if (leftOperand == null)
			{
				throw new ArgumentNullException("leftOperand");
			}
			if (leftType == null)
			{
				throw new ArgumentNullException("leftType");
			}
			if (rightOperand == null)
			{
				throw new ArgumentNullException("rightOperand");
			}
			if (rightType == null)
			{
				throw new ArgumentNullException("rightType");
			}
			operation = null;
			TypeDescription typeDescription = (leftType.IsNullable ? leftType.UnderlyingType : leftType);
			TypeDescription typeDescription2 = (rightType.IsNullable ? rightType.UnderlyingType : rightType);
			TypeCode typeCode = typeDescription.TypeCode;
			TypeCode typeCode2 = typeDescription2.TypeCode;
			bool flag = leftType.IsNullable || rightType.IsNullable;
			bool flag2 = rightType.IsNullable || ((type != ExpressionType.Coalesce) & flag);
			if (typeDescription == typeDescription2)
			{
				if (typeCode >= TypeCode.SByte && typeCode <= TypeCode.UInt16)
				{
					leftOperand = Expression.Convert(leftOperand, flag ? TypeDescription.Int32Type.GetNullableType() : TypeDescription.Int32Type);
					rightOperand = Expression.Convert(rightOperand, flag2 ? TypeDescription.Int32Type.GetNullableType() : TypeDescription.Int32Type);
					return false;
				}
			}
			else if (typeCode == TypeCode.Decimal || typeCode2 == TypeCode.Decimal)
			{
				if (typeCode == TypeCode.Double || typeCode == TypeCode.Single || typeCode2 == TypeCode.Double || typeCode2 == TypeCode.Single)
				{
					return false;
				}
				if (typeCode == TypeCode.Decimal)
				{
					rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(decimal?) : typeof(decimal));
				}
				else
				{
					leftOperand = Expression.Convert(leftOperand, flag ? typeof(decimal?) : typeof(decimal));
				}
			}
			else if (typeCode == TypeCode.Double || typeCode2 == TypeCode.Double)
			{
				if (typeCode == TypeCode.Double)
				{
					rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(double?) : typeof(double));
				}
				else
				{
					leftOperand = Expression.Convert(leftOperand, flag ? typeof(double?) : typeof(double));
				}
			}
			else if (typeCode == TypeCode.Single || typeCode2 == TypeCode.Single)
			{
				if (typeCode == TypeCode.Single)
				{
					rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(float?) : typeof(float));
				}
				else
				{
					leftOperand = Expression.Convert(leftOperand, flag ? typeof(float?) : typeof(float));
				}
			}
			else if (typeCode == TypeCode.UInt64)
			{
				float quality = 0f;
				Expression expression = rightOperand;
				Type type2 = (flag2 ? typeof(ulong?) : typeof(ulong));
				if (NumberUtils.IsSignedInteger(typeCode2) && !TryMorphType(ref expression, type2, out quality))
				{
					return false;
				}
				rightOperand = expression;
				rightOperand = ((rightOperand.Type != type2) ? Expression.Convert(rightOperand, type2) : rightOperand);
			}
			else if (typeCode2 == TypeCode.UInt64)
			{
				float quality2 = 0f;
				Expression expression2 = leftOperand;
				Type type3 = (flag ? typeof(ulong?) : typeof(ulong));
				if (NumberUtils.IsSignedInteger(typeCode) && !TryMorphType(ref expression2, type3, out quality2))
				{
					return false;
				}
				leftOperand = expression2;
				leftOperand = ((leftOperand.Type != type3) ? Expression.Convert(leftOperand, type3) : leftOperand);
			}
			else if (typeCode == TypeCode.Int64 || typeCode2 == TypeCode.Int64)
			{
				if (typeCode == TypeCode.Int64)
				{
					rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(long?) : typeof(long));
				}
				else
				{
					leftOperand = Expression.Convert(leftOperand, flag ? typeof(long?) : typeof(long));
				}
			}
			else if ((typeCode == TypeCode.UInt32 && NumberUtils.IsSignedInteger(typeCode2)) || (typeCode2 == TypeCode.UInt32 && NumberUtils.IsSignedInteger(typeCode)))
			{
				rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(long?) : typeof(long));
				leftOperand = Expression.Convert(leftOperand, flag ? typeof(long?) : typeof(long));
			}
			else if (typeCode == TypeCode.UInt32 || typeCode2 == TypeCode.UInt32)
			{
				if (typeCode == TypeCode.UInt32)
				{
					rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(uint?) : typeof(uint));
				}
				else
				{
					leftOperand = Expression.Convert(leftOperand, flag ? typeof(uint?) : typeof(uint));
				}
			}
			else
			{
				rightOperand = Expression.Convert(rightOperand, flag2 ? typeof(int?) : typeof(int));
				leftOperand = Expression.Convert(leftOperand, flag ? typeof(int?) : typeof(int));
			}
			if (flag)
			{
				leftOperand = ConvertToNullable(leftOperand, null);
			}
			if (flag2)
			{
				rightOperand = ConvertToNullable(rightOperand, null);
			}
			return false;
		}

		private static bool TryPromoteEnumBinaryOperation(ref Expression leftOperand, TypeDescription leftType, ref Expression rightOperand, TypeDescription rightType, ExpressionType type, out Expression operation)
		{
			if (leftOperand == null)
			{
				throw new ArgumentNullException("leftOperand");
			}
			if (leftType == null)
			{
				throw new ArgumentNullException("leftType");
			}
			if (rightOperand == null)
			{
				throw new ArgumentNullException("rightOperand");
			}
			if (rightType == null)
			{
				throw new ArgumentNullException("rightType");
			}
			operation = null;
			TypeDescription typeDescription = (leftType.IsNullable ? leftType.UnderlyingType : leftType);
			TypeDescription typeDescription2 = (rightType.IsNullable ? rightType.UnderlyingType : rightType);
			bool flag = leftType.IsNullable != rightType.IsNullable;
			if (typeDescription.IsEnum && typeDescription2.IsNumber && (type == ExpressionType.Add || type == ExpressionType.AddChecked || type == ExpressionType.Subtract || type == ExpressionType.SubtractChecked))
			{
				TypeDescription underlyingType = typeDescription.UnderlyingType;
				leftOperand = Expression.Convert(leftOperand, flag ? underlyingType.GetNullableType() : underlyingType);
				if (flag)
				{
					rightOperand = ConvertToNullable(rightOperand, leftType);
				}
				switch (type)
				{
				case ExpressionType.Add:
					operation = Expression.Add(leftOperand, rightOperand);
					break;
				case ExpressionType.AddChecked:
					operation = Expression.AddChecked(leftOperand, rightOperand);
					break;
				case ExpressionType.Subtract:
					operation = Expression.Subtract(leftOperand, rightOperand);
					break;
				case ExpressionType.SubtractChecked:
					operation = Expression.SubtractChecked(leftOperand, rightOperand);
					break;
				default:
					throw new InvalidOperationException("Only subtraction and addition with numbers are promoted.");
				}
				operation = Expression.Convert(operation, flag ? typeDescription.GetNullableType() : typeDescription);
				return true;
			}
			if (typeDescription2.IsEnum && typeDescription.IsNumber && (type == ExpressionType.Add || type == ExpressionType.AddChecked || type == ExpressionType.Subtract || type == ExpressionType.SubtractChecked))
			{
				TypeDescription underlyingType2 = typeDescription2.UnderlyingType;
				rightOperand = Expression.ConvertChecked(rightOperand, flag ? underlyingType2.GetNullableType() : underlyingType2);
				if (flag)
				{
					leftOperand = ConvertToNullable(leftOperand, rightType);
				}
				operation = Expression.MakeBinary(type, leftOperand, rightOperand);
				operation = Expression.Convert(operation, flag ? typeDescription2.GetNullableType() : typeDescription2);
				return true;
			}
			if (IsNull(leftOperand) && rightType.CanBeNull)
			{
				leftType = rightType;
				leftOperand = rightType.DefaultExpression;
			}
			else if (IsNull(rightOperand) && leftType.CanBeNull)
			{
				rightType = leftType;
				rightOperand = leftType.DefaultExpression;
			}
			else
			{
				if (typeDescription2 == typeDescription && (type == ExpressionType.And || type == ExpressionType.Or || type == ExpressionType.ExclusiveOr || type == ExpressionType.GreaterThan || type == ExpressionType.GreaterThanOrEqual || type == ExpressionType.LessThan || type == ExpressionType.LessThanOrEqual))
				{
					TypeDescription underlyingType3 = typeDescription2.UnderlyingType;
					rightOperand = Expression.ConvertChecked(rightOperand, flag ? underlyingType3.GetNullableType() : underlyingType3);
					leftOperand = Expression.Convert(leftOperand, flag ? underlyingType3.GetNullableType() : underlyingType3);
					operation = Expression.MakeBinary(type, leftOperand, rightOperand);
					return true;
				}
				if (flag)
				{
					leftOperand = ConvertToNullable(leftOperand, leftType);
					if (type != ExpressionType.Coalesce)
					{
						rightOperand = ConvertToNullable(rightOperand, rightType);
					}
				}
			}
			return false;
		}

		public static bool TryPromoteUnaryOperation(ref Expression operand, ExpressionType type, out Expression operation)
		{
			if (operand == null)
			{
				throw new ArgumentNullException("operand");
			}
			operation = null;
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(operand.Type);
			TypeDescription typeDescription2 = (typeDescription.IsNullable ? typeDescription.UnderlyingType : typeDescription);
			bool isNullable = typeDescription.IsNullable;
			if (typeDescription2.IsEnum)
			{
				MorphType(ref operand, isNullable ? typeDescription2.UnderlyingType.GetNullableType() : typeDescription2.UnderlyingType);
			}
			else if (typeDescription2.TypeCode >= TypeCode.SByte && typeDescription2.TypeCode <= TypeCode.UInt16)
			{
				MorphType(ref operand, isNullable ? typeof(int?) : typeof(int));
			}
			else if (typeDescription2.TypeCode == TypeCode.UInt32 && type == ExpressionType.Not)
			{
				MorphType(ref operand, isNullable ? typeof(long?) : typeof(long));
			}
			return false;
		}

		public static bool IsNull(Expression expression, bool unwrapConversions = true)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (expression == NullConstant)
			{
				return true;
			}
			ConstantExpression constantExpression = null;
			if (!TryExposeConstant(expression, out constantExpression))
			{
				return false;
			}
			if (constantExpression == NullConstant)
			{
				return true;
			}
			if (constantExpression.Value == null)
			{
				return constantExpression.Type == typeof(object);
			}
			return false;
		}

		public static void MorphType(ref Expression expression, Type toType)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (toType == null)
			{
				throw new ArgumentNullException("toType");
			}
			float quality = 0f;
			if (!TryMorphType(ref expression, toType, out quality) || quality <= 0f)
			{
				throw new InvalidOperationException($"Failed to change type of expression '{expression}' to '{toType}'.");
			}
		}

		public static bool TryMorphType(ref Expression expression, Type toType, out float quality)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (toType == null)
			{
				throw new ArgumentNullException("toType");
			}
			if (expression.Type == toType)
			{
				quality = 1f;
				return true;
			}
			TypeDescription typeDescription = TypeDescription.GetTypeDescription(expression.Type);
			TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(toType);
			if (TryConvertInPlace(ref expression, typeDescription2, out quality) || TryFindConversion(ref expression, typeDescription, typeDescription2, out quality))
			{
				return true;
			}
			quality = 0f;
			return false;
		}

		private static bool TryFindConversion(ref Expression expression, TypeDescription actualType, TypeDescription targetType, out float quality)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (actualType == null)
			{
				throw new ArgumentNullException("actualType");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			quality = 0f;
			TypeDescription typeDescription = (actualType.IsNullable ? actualType.UnderlyingType : actualType);
			TypeDescription typeDescription2 = (targetType.IsNullable ? targetType.UnderlyingType : targetType);
			if (targetType.CanBeNull && IsNull(expression))
			{
				expression = targetType.DefaultExpression;
				quality = 1f;
				return true;
			}
			if (typeDescription2 == actualType)
			{
				expression = Expression.Convert(expression, targetType);
				quality = 0.7f;
				return true;
			}
			TypeConversion typeConversion = null;
			if (!TypeConversion.TryGetTypeConversion(typeDescription, typeDescription2, out typeConversion) || typeConversion.Quality <= 0f)
			{
				return false;
			}
			if (typeConversion.Implicit != null && typeConversion.Implicit.TryMakeConversion(expression, out expression, checkedConversion: true))
			{
				quality = 0.5f;
				return true;
			}
			expression = Expression.Convert(expression, targetType);
			quality = typeConversion.Quality;
			return true;
		}

		private static bool TryConvertInPlace(ref Expression expression, TypeDescription targetType, out float quality)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			quality = 0f;
			TypeDescription typeDescription = (targetType.IsNullable ? targetType.UnderlyingType : targetType);
			ConstantExpression constantExpression = null;
			if (!TryExposeConstant(expression, out constantExpression))
			{
				return false;
			}
			object value = constantExpression.Value;
			TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(constantExpression.Type);
			TypeDescription typeDescription3 = (typeDescription2.IsNullable ? typeDescription2.UnderlyingType : typeDescription2);
			if (value == null && typeDescription2.DefaultExpression != constantExpression && targetType.CanBeNull)
			{
				quality = 1f;
				expression = Expression.Constant(null, targetType);
				return true;
			}
			if (value == null)
			{
				return false;
			}
			TypeCode typeCode = typeDescription3.TypeCode;
			bool flag = false;
			switch (typeDescription.TypeCode)
			{
			case TypeCode.Byte:
				flag = IsInRange(value, typeCode, 0L, 255uL);
				break;
			case TypeCode.SByte:
				flag = IsInRange(value, typeCode, -128L, 127uL);
				break;
			case TypeCode.Char:
			case TypeCode.UInt16:
				flag = IsInRange(value, typeCode, 0L, 65535uL);
				break;
			case TypeCode.Int16:
				flag = IsInRange(value, typeCode, -32768L, 32767uL);
				break;
			case TypeCode.UInt32:
				flag = IsInRange(value, typeCode, 0L, 4294967295uL);
				break;
			case TypeCode.Int32:
				flag = IsInRange(value, typeCode, -2147483648L, 2147483647uL);
				break;
			case TypeCode.UInt64:
				flag = IsInRange(value, typeCode, 0L, ulong.MaxValue);
				break;
			case TypeCode.Int64:
				flag = IsInRange(value, typeCode, long.MinValue, 9223372036854775807uL);
				break;
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				flag = NumberUtils.IsSignedInteger(typeCode) || NumberUtils.IsUnsignedInteger(typeCode);
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return false;
			}
			object value2 = Convert.ChangeType(value, typeDescription.TypeCode, Constants.DefaultFormatProvider);
			expression = Expression.Constant(value2, targetType);
			quality = 0.7f;
			return true;
		}

		private static Expression ConvertToNullable(Expression notNullableExpression, TypeDescription typeDescription)
		{
			if (notNullableExpression == null)
			{
				throw new ArgumentNullException("notNullableExpression");
			}
			if (typeDescription != null && notNullableExpression.Type != typeDescription)
			{
				throw new ArgumentException("Wrong type description.", "typeDescription");
			}
			if (typeDescription == null)
			{
				typeDescription = TypeDescription.GetTypeDescription(notNullableExpression.Type);
			}
			if (!typeDescription.CanBeNull)
			{
				return Expression.Convert(notNullableExpression, typeDescription.GetNullableType());
			}
			return notNullableExpression;
		}

		public static Expression MakeNullPropagationExpression(List<Expression> nullTestExpressions, Expression ifNotNullExpression)
		{
			if (nullTestExpressions == null)
			{
				throw new ArgumentNullException("nullTestExpressions");
			}
			if (ifNotNullExpression == null)
			{
				throw new ArgumentNullException("ifNotNullExpression");
			}
			Expression expression = null;
			foreach (Expression nullTestExpression in nullTestExpressions)
			{
				TypeDescription typeDescription = TypeDescription.GetTypeDescription(nullTestExpression.Type);
				BinaryExpression binaryExpression = Expression.NotEqual(nullTestExpression, typeDescription.DefaultExpression);
				expression = ((expression != null) ? Expression.AndAlso(expression, binaryExpression) : binaryExpression);
			}
			if (expression == null)
			{
				expression = TrueConstant;
			}
			TypeDescription typeDescription2 = TypeDescription.GetTypeDescription(ifNotNullExpression.Type);
			TypeDescription typeDescription3 = ((!typeDescription2.CanBeNull) ? TypeDescription.GetTypeDescription(typeof(Nullable<>).MakeGenericType(ifNotNullExpression.Type)) : typeDescription2);
			if (typeDescription3 != ifNotNullExpression.Type)
			{
				ifNotNullExpression = Expression.Convert(ifNotNullExpression, typeDescription3);
			}
			return Expression.Condition(expression, ifNotNullExpression, typeDescription3.DefaultExpression);
		}

		public static bool ExtractNullPropagationExpression(ConditionalExpression conditionalExpression, out List<Expression> nullTestExpressions, out Expression ifNotNullExpression)
		{
			if (conditionalExpression == null)
			{
				throw new ArgumentNullException("conditionalExpression");
			}
			nullTestExpressions = null;
			ifNotNullExpression = null;
			if (!TryExtractTestTargets(conditionalExpression.Test, ref nullTestExpressions))
			{
				return false;
			}
			if (nullTestExpressions == null || nullTestExpressions.Count == 0)
			{
				return false;
			}
			ConstantExpression constantExpression = conditionalExpression.IfFalse as ConstantExpression;
			Expression expression = ((conditionalExpression.IfTrue.NodeType == ExpressionType.Convert) ? ((UnaryExpression)conditionalExpression.IfTrue).Operand : conditionalExpression.IfTrue);
			if (constantExpression == null || constantExpression.Value != null || !ExpressionLookupVisitor.Lookup(conditionalExpression.IfTrue, nullTestExpressions))
			{
				return false;
			}
			ifNotNullExpression = expression;
			return true;
		}

		private static bool TryExtractTestTargets(Expression testExpression, ref List<Expression> nullTestExpressions)
		{
			if (testExpression == null)
			{
				throw new ArgumentNullException("testExpression");
			}
			if (testExpression.NodeType == ExpressionType.NotEqual)
			{
				BinaryExpression binaryExpression = (BinaryExpression)testExpression;
				ConstantExpression constantExpression = binaryExpression.Right as ConstantExpression;
				object obj = constantExpression?.Value;
				if (binaryExpression.Left.Type != binaryExpression.Right.Type || constantExpression == null || obj != null)
				{
					return false;
				}
				if (nullTestExpressions == null)
				{
					nullTestExpressions = new List<Expression>();
				}
				nullTestExpressions.Add(binaryExpression.Left);
				return true;
			}
			if (testExpression.NodeType == ExpressionType.AndAlso)
			{
				BinaryExpression binaryExpression2 = (BinaryExpression)testExpression;
				if (TryExtractTestTargets(binaryExpression2.Left, ref nullTestExpressions))
				{
					return TryExtractTestTargets(binaryExpression2.Right, ref nullTestExpressions);
				}
				return false;
			}
			return false;
		}

		private static bool TryExposeConstant(Expression expression, out ConstantExpression constantExpression)
		{
			UnaryExpression unaryExpression = expression as UnaryExpression;
			while (unaryExpression != null && (unaryExpression.NodeType == ExpressionType.Convert || unaryExpression.NodeType == ExpressionType.ConvertChecked))
			{
				expression = unaryExpression.Operand;
				unaryExpression = expression as UnaryExpression;
			}
			constantExpression = null;
			constantExpression = expression as ConstantExpression;
			return constantExpression != null;
		}

		private static bool IsInRange(object value, TypeCode valueTypeCode, long minValue, ulong maxValue)
		{
			if (NumberUtils.IsSignedInteger(valueTypeCode))
			{
				long num = Convert.ToInt64(value, Constants.DefaultFormatProvider);
				if (num >= minValue && num >= 0 && (ulong)num <= maxValue)
				{
					return true;
				}
			}
			else if (NumberUtils.IsUnsignedInteger(valueTypeCode) && Convert.ToUInt64(value, Constants.DefaultFormatProvider) <= maxValue)
			{
				return true;
			}
			return false;
		}
	}
}
