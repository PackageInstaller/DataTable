namespace GameDevWare.Dynamic.Expressions
{
	public sealed class UnboundExpression
	{
		private readonly Dictionary<MethodCallSignature, Expression> compiledExpressions;

		private readonly SyntaxTreeNode syntaxTree;

		public SyntaxTreeNode SyntaxTree => syntaxTree;

		public UnboundExpression(IDictionary<string, object> node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			compiledExpressions = new Dictionary<MethodCallSignature, Expression>();
			syntaxTree = ((node is SyntaxTreeNode) ? ((SyntaxTreeNode)node) : new SyntaxTreeNode(node));
		}

		public Func<ResultT> Bind<ResultT>()
		{
			MethodCallSignature key = new MethodCallSignature(typeof(ResultT));
			Expression value = null;
			lock (compiledExpressions)
			{
				if (!compiledExpressions.TryGetValue(key, out value))
				{
					value = new Binder(new ReadOnlyCollection<ParameterExpression>(new ParameterExpression[0]), typeof(ResultT)).Bind(SyntaxTree);
					compiledExpressions.Add(key, value);
				}
			}
			return ((Expression<Func<ResultT>>)value).CompileAot();
		}

		public Func<Arg1T, ResultT> Bind<Arg1T, ResultT>(string arg1Name = null)
		{
			MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), arg1Name ?? "arg1", typeof(ResultT));
			Expression value = null;
			lock (compiledExpressions)
			{
				if (!compiledExpressions.TryGetValue(key, out value))
				{
					value = new Binder(CreateParameters(new Type[1] { typeof(Arg1T) }, new string[1] { arg1Name ?? "arg1" }), typeof(ResultT)).Bind(SyntaxTree);
					compiledExpressions.Add(key, value);
				}
			}
			return ((Expression<Func<Arg1T, ResultT>>)value).CompileAot();
		}

		public Func<Arg1T, Arg2T, ResultT> Bind<Arg1T, Arg2T, ResultT>(string arg1Name = null, string arg2Name = null)
		{
			MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), arg1Name ?? "arg1", typeof(Arg2T), arg2Name ?? "arg2", typeof(ResultT));
			Expression value = null;
			lock (compiledExpressions)
			{
				if (!compiledExpressions.TryGetValue(key, out value))
				{
					value = new Binder(CreateParameters(new Type[2]
					{
						typeof(Arg1T),
						typeof(Arg2T)
					}, new string[2]
					{
						arg1Name ?? "arg1",
						arg2Name ?? "arg2"
					}), typeof(ResultT)).Bind(SyntaxTree);
					compiledExpressions.Add(key, value);
				}
			}
			return ((Expression<Func<Arg1T, Arg2T, ResultT>>)value).CompileAot();
		}

		public Func<Arg1T, Arg2T, Arg3T, ResultT> Bind<Arg1T, Arg2T, Arg3T, ResultT>(string arg1Name = null, string arg2Name = null, string arg3Name = null)
		{
			MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), arg1Name ?? "arg1", typeof(Arg2T), arg2Name ?? "arg2", typeof(Arg3T), arg3Name ?? "arg3", typeof(ResultT));
			Expression value = null;
			lock (compiledExpressions)
			{
				if (!compiledExpressions.TryGetValue(key, out value))
				{
					value = new Binder(CreateParameters(new Type[3]
					{
						typeof(Arg1T),
						typeof(Arg2T),
						typeof(Arg3T)
					}, new string[3]
					{
						arg1Name ?? "arg1",
						arg2Name ?? "arg2",
						arg3Name ?? "arg3"
					}), typeof(ResultT)).Bind(SyntaxTree);
					compiledExpressions.Add(key, value);
				}
			}
			return ((Expression<Func<Arg1T, Arg2T, Arg3T, ResultT>>)value).CompileAot();
		}

		public Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT> Bind<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(string arg1Name = null, string arg2Name = null, string arg3Name = null, string arg4Name = null)
		{
			MethodCallSignature key = new MethodCallSignature(typeof(Arg1T), arg1Name ?? "arg1", typeof(Arg2T), arg2Name ?? "arg2", typeof(Arg3T), arg3Name ?? "arg3", typeof(Arg4T), arg4Name ?? "arg4", typeof(ResultT));
			Expression value = null;
			lock (compiledExpressions)
			{
				if (!compiledExpressions.TryGetValue(key, out value))
				{
					value = new Binder(CreateParameters(new Type[4]
					{
						typeof(Arg1T),
						typeof(Arg2T),
						typeof(Arg3T),
						typeof(Arg4T)
					}, new string[4]
					{
						arg1Name ?? "arg1",
						arg2Name ?? "arg2",
						arg3Name ?? "arg3",
						arg4Name ?? "arg4"
					}), typeof(ResultT)).Bind(SyntaxTree);
					compiledExpressions.Add(key, value);
				}
			}
			return ((Expression<Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>>)value).CompileAot();
		}

		private static ReadOnlyCollection<ParameterExpression> CreateParameters(Type[] types, string[] names)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			if (names == null)
			{
				throw new ArgumentNullException("names");
			}
			if (types.Length != names.Length)
			{
				throw new ArgumentException(Resources.EXCEPTION_UNBOUNDEXPR_TYPESDOESNTMATCHNAMES, "types");
			}
			ParameterExpression[] array = new ParameterExpression[types.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (Array.IndexOf(names, names[i]) != i)
				{
					throw new ArgumentException(string.Format(Resources.EXCEPTION_UNBOUNDEXPR_DUPLICATEPARAMNAME, names[i]), "names");
				}
				array[i] = Expression.Parameter(types[i], names[i]);
			}
			return new ReadOnlyCollection<ParameterExpression>(array);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is UnboundExpression unboundExpression))
			{
				return false;
			}
			return syntaxTree.SequenceEqual(unboundExpression.SyntaxTree);
		}

		public override int GetHashCode()
		{
			return syntaxTree.GetHashCode();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			lock (compiledExpressions)
			{
				foreach (KeyValuePair<MethodCallSignature, Expression> compiledExpression in compiledExpressions)
				{
					stringBuilder.Append(compiledExpression.Key).Append(": ").Append(compiledExpression.Value)
						.AppendLine();
				}
			}
			return stringBuilder.ToString();
		}
	}
}
