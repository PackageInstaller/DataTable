namespace GameDevWare.Dynamic.Expressions
{
	public static class AotCompilation
	{
		public static readonly bool IsAotCompiled;

		static AotCompilation()
		{
			IsAotCompiled = true;
			try
			{
				((Expression<Func<bool>>)(() => true)).Compile();
			}
			catch (Exception)
			{
				IsAotCompiled = true;
			}
			if (typeof(Expression).Name == string.Empty)
			{
				Expression.TypeIs(null, null);
				Expression.MakeUnary(ExpressionType.Add, null, null);
				Expression.MakeUnary(ExpressionType.Add, null, null, null);
				Expression.Negate(null);
				Expression.Negate(null, null);
				Expression.UnaryPlus(null);
				Expression.UnaryPlus(null, null);
				Expression.NegateChecked(null);
				Expression.NegateChecked(null, null);
				Expression.Not(null);
				Expression.Not(null, null);
				Expression.TypeAs(null, null);
				Expression.Convert(null, null);
				Expression.Convert(null, null, null);
				Expression.ConvertChecked(null, null);
				Expression.ConvertChecked(null, null, null);
				Expression.ArrayLength(null);
				Expression.Quote(null);
				Expression.ListInit((NewExpression)null, (ElementInit[])null);
				Expression.ListInit((NewExpression)null, (IEnumerable<ElementInit>)null);
				Expression.Bind((MemberInfo)null, (Expression)null);
				Expression.Bind(null, null);
				Expression.Field((Expression)null, (FieldInfo)null);
				Expression.Field((Expression)null, (string)null);
				Expression.Property((Expression)null, (string)null);
				Expression.Property((Expression)null, (PropertyInfo)null);
				Expression.Property((Expression)null, (MethodInfo)null);
				Expression.PropertyOrField(null, null);
				Expression.MakeMemberAccess(null, null);
				Expression.MemberInit((NewExpression)null, (MemberBinding[])null);
				Expression.MemberInit((NewExpression)null, (IEnumerable<MemberBinding>)null);
				Expression.ListBind((MemberInfo)null, (ElementInit[])null);
				Expression.ListBind((MemberInfo)null, (IEnumerable<ElementInit>)null);
				Expression.ListBind((MethodInfo)null, (ElementInit[])null);
				Expression.ListBind((MethodInfo)null, (IEnumerable<ElementInit>)null);
				Expression.MemberBind((MemberInfo)null, (MemberBinding[])null);
				Expression.MemberBind((MemberInfo)null, (IEnumerable<MemberBinding>)null);
				Expression.MemberBind((MethodInfo)null, (MemberBinding[])null);
				Expression.MemberBind((MethodInfo)null, (IEnumerable<MemberBinding>)null);
				Expression.Call((MethodInfo)null, (Expression[])null);
				Expression.Call((Expression)null, (MethodInfo)null);
				Expression.Call((Expression)null, (MethodInfo)null, (Expression[])null);
				Expression.Call((Expression)null, (MethodInfo)null, (IEnumerable<Expression>)null);
				Expression.Call((Expression)null, (string)null, (Type[])null, (Expression[])null);
				Expression.Call((Type)null, (string)null, (Type[])null, (Expression[])null);
				Expression.ArrayIndex((Expression)null, (Expression[])null);
				Expression.ArrayIndex((Expression)null, (IEnumerable<Expression>)null);
				Expression.NewArrayInit((Type)null, (Expression[])null);
				Expression.NewArrayInit((Type)null, (IEnumerable<Expression>)null);
				Expression.NewArrayBounds((Type)null, (Expression[])null);
				Expression.NewArrayBounds((Type)null, (IEnumerable<Expression>)null);
				Expression.New((ConstructorInfo)null);
				Expression.New((ConstructorInfo)null, (Expression[])null);
				Expression.New((ConstructorInfo)null, (IEnumerable<Expression>)null);
				Expression.New((ConstructorInfo)null, (IEnumerable<Expression>)null, (IEnumerable<MemberInfo>)null);
				Expression.New((ConstructorInfo)null, (IEnumerable<Expression>)null, (MemberInfo[])null);
				Expression.New((Type)null);
				Expression.Parameter(null, null);
				Expression.Invoke((Expression)null, (Expression[])null);
				Expression.Invoke((Expression)null, (IEnumerable<Expression>)null);
				Expression.Lambda((Expression)null, (ParameterExpression[])null);
				Expression.Lambda((Type)null, (Expression)null, (IEnumerable<ParameterExpression>)null);
				Expression.Lambda((Type)null, (Expression)null, (ParameterExpression[])null);
				Expression.GetFuncType((Type[])null);
				Expression.GetActionType((Type[])null);
				Expression.ListInit((NewExpression)null, (Expression[])null);
				Expression.ListInit((NewExpression)null, (IEnumerable<Expression>)null);
				Expression.ListInit((NewExpression)null, (MethodInfo)null, (Expression[])null);
				Expression.ListInit((NewExpression)null, (MethodInfo)null, (IEnumerable<Expression>)null);
				Expression.LeftShift(null, null);
				Expression.LeftShift(null, null, null);
				Expression.RightShift(null, null);
				Expression.RightShift(null, null, null);
				Expression.And(null, null);
				Expression.And(null, null, null);
				Expression.Or(null, null);
				Expression.Or(null, null, null);
				Expression.ExclusiveOr(null, null);
				Expression.ExclusiveOr(null, null, null);
				Expression.Power(null, null);
				Expression.Power(null, null, null);
				Expression.ArrayIndex((Expression)null, (Expression)null);
				Expression.Condition(null, null, null);
				Expression.Constant(null);
				Expression.Constant(null, null);
				Expression.ElementInit((MethodInfo)null, (Expression[])null);
				Expression.ElementInit((MethodInfo)null, (IEnumerable<Expression>)null);
				Expression.MakeBinary(ExpressionType.Add, null, null);
				Expression.MakeBinary(ExpressionType.Add, null, null, liftToNull: false, null);
				Expression.MakeBinary(ExpressionType.Add, null, null, liftToNull: false, null, null);
				Expression.Equal(null, null);
				Expression.Equal(null, null, liftToNull: false, null);
				Expression.NotEqual(null, null);
				Expression.NotEqual(null, null, liftToNull: false, null);
				Expression.GreaterThan(null, null);
				Expression.GreaterThan(null, null, liftToNull: false, null);
				Expression.LessThan(null, null);
				Expression.LessThan(null, null, liftToNull: false, null);
				Expression.GreaterThanOrEqual(null, null);
				Expression.GreaterThanOrEqual(null, null, liftToNull: false, null);
				Expression.LessThanOrEqual(null, null);
				Expression.LessThanOrEqual(null, null, liftToNull: false, null);
				Expression.AndAlso(null, null);
				Expression.AndAlso(null, null, null);
				Expression.OrElse(null, null);
				Expression.OrElse(null, null, null);
				Expression.Coalesce(null, null);
				Expression.Coalesce(null, null, null);
				Expression.Add(null, null);
				Expression.Add(null, null, null);
				Expression.AddChecked(null, null);
				Expression.AddChecked(null, null, null);
				Expression.Subtract(null, null);
				Expression.Subtract(null, null, null);
				Expression.SubtractChecked(null, null);
				Expression.SubtractChecked(null, null, null);
				Expression.Divide(null, null);
				Expression.Divide(null, null, null);
				Expression.Modulo(null, null);
				Expression.Modulo(null, null, null);
				Expression.Multiply(null, null);
				Expression.Multiply(null, null, null);
				Expression.MultiplyChecked(null, null);
				Expression.MultiplyChecked(null, null, null);
			}
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>()
		{
			Executor.RegisterForFastCall<InstanceT, Arg1T, Arg2T, Arg3T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, Arg2T, ResultT>()
		{
			Executor.RegisterForFastCall<InstanceT, Arg1T, Arg2T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, Arg1T, ResultT>()
		{
			Executor.RegisterForFastCall<InstanceT, Arg1T, ResultT>();
		}

		public static void RegisterForFastCall<InstanceT, ResultT>()
		{
			Executor.RegisterForFastCall<InstanceT, ResultT>();
		}

		public static void RegisterFunc<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>()
		{
			if (typeof(AotCompilation).Name == string.Empty)
			{
				Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT> func = Expression.Lambda<Func<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>>((Expression)null, (ParameterExpression[])null).CompileAot();
				func(default, default, default, default);
				func.DynamicInvoke(default(Arg1T), default(Arg2T), default(Arg3T), default(Arg4T));
				Executor.Prepare<Arg1T, Arg2T, Arg3T, Arg4T, ResultT>(null, null);
			}
		}

		public static void RegisterFunc<Arg1T, Arg2T, Arg3T, ResultT>()
		{
			if (typeof(AotCompilation).Name == string.Empty)
			{
				Func<Arg1T, Arg2T, Arg3T, ResultT> func = Expression.Lambda<Func<Arg1T, Arg2T, Arg3T, ResultT>>((Expression)null, (ParameterExpression[])null).CompileAot();
				func(default, default, default);
				func.DynamicInvoke(default(Arg1T), default(Arg2T), default(Arg3T));
				Executor.Prepare<Arg1T, Arg2T, Arg3T, ResultT>(null, null);
			}
		}

		public static void RegisterFunc<Arg1T, Arg2T, ResultT>()
		{
			if (typeof(AotCompilation).Name == string.Empty)
			{
				Func<Arg1T, Arg2T, ResultT> func = Expression.Lambda<Func<Arg1T, Arg2T, ResultT>>((Expression)null, (ParameterExpression[])null).CompileAot();
				func(default, default);
				func.DynamicInvoke(default(Arg1T), default(Arg2T));
				Executor.Prepare<Arg1T, Arg2T, ResultT>(null, null);
			}
		}

		public static void RegisterFunc<Arg1T, ResultT>()
		{
			if (typeof(AotCompilation).Name == string.Empty)
			{
				Func<Arg1T, ResultT> func = Expression.Lambda<Func<Arg1T, ResultT>>((Expression)null, (ParameterExpression[])null).CompileAot();
				func(default);
				func.DynamicInvoke(default(Arg1T));
				Executor.Prepare<Arg1T, ResultT>(null, null);
			}
		}

		public static void RegisterFunc<ResultT>()
		{
			if (typeof(AotCompilation).Name == string.Empty)
			{
				Func<ResultT> func = Expression.Lambda<Func<ResultT>>((Expression)null, (ParameterExpression[])null).CompileAot();
				func();
				func.DynamicInvoke();
				Executor.Prepare<ResultT>(null);
			}
		}
	}
}
