namespace GameDevWare.Dynamic.Expressions
{
	internal class ExpressionSubstitutor : ExpressionVisitor
	{
		private readonly Dictionary<Expression, Expression> substitutions;

		private ExpressionSubstitutor(Dictionary<Expression, Expression> substitutions)
		{
			if (substitutions == null)
			{
				throw new ArgumentNullException("substitutions");
			}
			this.substitutions = substitutions;
		}

		protected override Expression VisitParameter(ParameterExpression parameterExpression)
		{
			Expression value = null;
			if (substitutions.TryGetValue(parameterExpression, out value))
			{
				return value;
			}
			return base.VisitParameter(parameterExpression);
		}

		protected override Expression VisitConstant(ConstantExpression constantExpression)
		{
			Expression value = null;
			if (substitutions.TryGetValue(constantExpression, out value))
			{
				return value;
			}
			return base.VisitConstant(constantExpression);
		}

		public static Expression Visit(Expression expression, Dictionary<Expression, Expression> substitutions)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (substitutions == null)
			{
				throw new ArgumentNullException("substitutions");
			}
			return new ExpressionSubstitutor(substitutions).Visit(expression);
		}
	}
}
