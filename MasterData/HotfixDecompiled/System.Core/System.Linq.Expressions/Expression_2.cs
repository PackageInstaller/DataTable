namespace System.Linq.Expressions
{
	public class Expression<TDelegate> : LambdaExpression
	{
		internal sealed override Type TypeCore => typeof(TDelegate);

		internal override Type PublicType => typeof(Expression<TDelegate>);

		internal Expression(Expression body)
			: base(body)
		{
		}

		public new TDelegate Compile()
		{
			return Compile(preferInterpretation: false);
		}

		public new TDelegate Compile(bool preferInterpretation)
		{
			return (TDelegate)(object)new LightCompiler().CompileTop(this).CreateDelegate();
		}

		public Expression<TDelegate> Update(Expression body, IEnumerable<ParameterExpression> parameters)
		{
			if (body == Body)
			{
				ICollection<ParameterExpression> collection;
				if (parameters == null)
				{
					collection = null;
				}
				else
				{
					collection = parameters as ICollection<ParameterExpression>;
					if (collection == null)
					{
						parameters = (collection = parameters.ToReadOnly());
					}
				}
				if (SameParameters(collection))
				{
					return this;
				}
			}
			return Expression.Lambda<TDelegate>(body, Name, TailCall, parameters);
		}

		[ExcludeFromCodeCoverage]
		internal virtual bool SameParameters(ICollection<ParameterExpression> parameters)
		{
			throw ContractUtils.Unreachable;
		}

		[ExcludeFromCodeCoverage]
		internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			throw ContractUtils.Unreachable;
		}

		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitLambda(this);
		}

		public new TDelegate Compile(DebugInfoGenerator debugInfoGenerator)
		{
			return Compile();
		}

		internal Expression()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
