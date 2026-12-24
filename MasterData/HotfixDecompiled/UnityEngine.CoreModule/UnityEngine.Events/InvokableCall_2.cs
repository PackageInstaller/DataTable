namespace UnityEngine.Events
{
	internal class InvokableCall<T1> : BaseInvokableCall
	{
		protected event UnityAction<T1> Delegate;

		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			Delegate += (UnityAction<T1>)System.Delegate.CreateDelegate(typeof(UnityAction<T1>), target, theFunction);
		}

		public InvokableCall(UnityAction<T1> action)
		{
			Delegate += action;
		}

		public override void Invoke(object[] args)
		{
			if (args.Length != 1)
			{
				throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
			}
			BaseInvokableCall.ThrowOnInvalidArg<T1>(args[0]);
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate((T1)args[0]);
			}
		}

		public virtual void Invoke(T1 args0)
		{
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate(args0);
			}
		}

		public override bool Find(object targetObj, MethodInfo method)
		{
			return Delegate.Target == targetObj && Delegate.Method.Equals(method);
		}
	}
}
