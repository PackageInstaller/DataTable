namespace UnityEngine.Events
{
	internal class InvokableCall : BaseInvokableCall
	{
		private event UnityAction Delegate;

		public InvokableCall(object target, MethodInfo theFunction)
			: base(target, theFunction)
		{
			Delegate += (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), target, theFunction);
		}

		public InvokableCall(UnityAction action)
		{
			Delegate += action;
		}

		public override void Invoke(object[] args)
		{
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate();
			}
		}

		public void Invoke()
		{
			if (BaseInvokableCall.AllowInvoke(Delegate))
			{
				Delegate();
			}
		}

		public override bool Find(object targetObj, MethodInfo method)
		{
			return Delegate.Target == targetObj && Delegate.Method.Equals(method);
		}
	}
}
