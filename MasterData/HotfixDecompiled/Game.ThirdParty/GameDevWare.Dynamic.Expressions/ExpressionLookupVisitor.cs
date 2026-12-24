namespace GameDevWare.Dynamic.Expressions
{
	internal sealed class ExpressionLookupVisitor : ExpressionVisitor
	{
		private readonly List<Expression> lookupList;

		private int found;

		public ExpressionLookupVisitor(List<Expression> lookupList)
		{
			if (lookupList == null)
			{
				throw new ArgumentNullException("lookupList");
			}
			this.lookupList = lookupList;
		}

		protected override Expression VisitBinary(BinaryExpression binaryExpression)
		{
			if (lookupList.Contains(binaryExpression))
			{
				found++;
			}
			return base.VisitBinary(binaryExpression);
		}

		protected override Expression VisitConditional(ConditionalExpression conditionalExpression)
		{
			if (lookupList.Contains(conditionalExpression))
			{
				found++;
			}
			return base.VisitConditional(conditionalExpression);
		}

		protected override Expression VisitConstant(ConstantExpression constantExpression)
		{
			if (lookupList.Contains(constantExpression))
			{
				found++;
			}
			return base.VisitConstant(constantExpression);
		}

		protected override Expression VisitInvocation(InvocationExpression invocationExpression)
		{
			if (lookupList.Contains(invocationExpression))
			{
				found++;
			}
			return base.VisitInvocation(invocationExpression);
		}

		protected override Expression VisitLambda(LambdaExpression lambda)
		{
			if (lookupList.Contains(lambda))
			{
				found++;
			}
			return base.VisitLambda(lambda);
		}

		protected override Expression VisitListInit(ListInitExpression listInitExpression)
		{
			if (lookupList.Contains(listInitExpression))
			{
				found++;
			}
			return base.VisitListInit(listInitExpression);
		}

		protected override Expression VisitMemberAccess(MemberExpression memberExpression)
		{
			if (lookupList.Contains(memberExpression))
			{
				found++;
			}
			return base.VisitMemberAccess(memberExpression);
		}

		protected override Expression VisitMemberInit(MemberInitExpression memberInitExpression)
		{
			if (lookupList.Contains(memberInitExpression))
			{
				found++;
			}
			return base.VisitMemberInit(memberInitExpression);
		}

		protected override Expression VisitMethodCall(MethodCallExpression methodCallExpression)
		{
			if (lookupList.Contains(methodCallExpression))
			{
				found++;
			}
			return base.VisitMethodCall(methodCallExpression);
		}

		protected override NewExpression VisitNew(NewExpression newExpression)
		{
			if (lookupList.Contains(newExpression))
			{
				found++;
			}
			return base.VisitNew(newExpression);
		}

		protected override Expression VisitNewArray(NewArrayExpression newArrayExpression)
		{
			if (lookupList.Contains(newArrayExpression))
			{
				found++;
			}
			return base.VisitNewArray(newArrayExpression);
		}

		protected override Expression VisitParameter(ParameterExpression parameterExpression)
		{
			if (lookupList.Contains(parameterExpression))
			{
				found++;
			}
			return base.VisitParameter(parameterExpression);
		}

		protected override Expression VisitTypeIs(TypeBinaryExpression typeBinaryExpression)
		{
			if (lookupList.Contains(typeBinaryExpression))
			{
				found++;
			}
			return base.VisitTypeIs(typeBinaryExpression);
		}

		protected override Expression VisitUnary(UnaryExpression unaryExpression)
		{
			if (lookupList.Contains(unaryExpression))
			{
				found++;
			}
			return base.VisitUnary(unaryExpression);
		}

		public static bool Lookup(Expression expression, List<Expression> lookupList)
		{
			ExpressionLookupVisitor expressionLookupVisitor = new ExpressionLookupVisitor(lookupList);
			expressionLookupVisitor.Visit(expression);
			return expressionLookupVisitor.found == lookupList.Count;
		}
	}
}
