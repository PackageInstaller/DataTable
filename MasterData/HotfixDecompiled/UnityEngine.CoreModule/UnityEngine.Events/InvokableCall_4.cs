namespace UnityEngine.Events
{
	internal class InvokableCall<T1, T2, T3> : BaseInvokableCall
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private UnityAction<T1, T2, T3> Delegate;

		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			Delegate = (UnityAction<T1, T2, T3>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3>), target, theFunction);
		}

		public override void Invoke(object[] args)
		{
			if (args.Length != 3)
			{
				throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
			}
			BaseInvokableCall.ThrowOnInvalidArg<T1>(args[0]);
			BaseInvokableCall.ThrowOnInvalidArg<T2>(args[1]);
			BaseInvokableCall.ThrowOnInvalidArg<T3>(args[2]);
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate((T1)args[0], (T2)args[1], (T3)args[2]);
			}
		}

		public void Invoke(T1 args0, T2 args1, T3 args2)
		{
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate(args0, args1, args2);
			}
		}

		public override bool Find(object targetObj, MethodInfo method)
		{
			return Delegate.Target == targetObj && Delegate.Method.Equals(method);
		}
	}
}
