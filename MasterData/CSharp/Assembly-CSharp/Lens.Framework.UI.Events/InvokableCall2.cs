using System;
using System.Reflection;
using UnityEngine.Events;

namespace Lens.Framework.UI.Events;

internal class InvokableCall2 : BaseInvokableCall2
{
	private event UnityAction Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction)System.Delegate.CreateDelegate(typeof(UnityAction), target, theFunction);
	}

	public InvokableCall2(UnityAction action)
	{
		Delegate += action;
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}

	public override void Invoke(object[] args)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate();
		}
	}

	public void Invoke()
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate();
		}
	}
}
internal class InvokableCall2<T1> : BaseInvokableCall2
{
	protected event UnityAction<T1> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1>)System.Delegate.CreateDelegate(typeof(UnityAction<T1>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 1)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 1");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0]);
		}
	}

	public virtual void Invoke(T1 args0)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 2)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 2");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1]);
		}
	}

	public void Invoke(T1 args0, T2 args1)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 3)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 3");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 4)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 4");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 5)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 5");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5, T6> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5, T6> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5, T6>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5, T6>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5, T6> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 6)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 6");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T6>(args[5], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4], (T6)args[5]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4, T6 args5)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4, args5);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5, T6, T7> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5, T6, T7> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5, T6, T7>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5, T6, T7>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5, T6, T7> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 7)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 7");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T6>(args[5], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T7>(args[6], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4], (T6)args[5], (T7)args[6]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4, T6 args5, T7 args6)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4, args5, args6);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5, T6, T7, T8>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 8)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 8");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T6>(args[5], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T7>(args[6], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T8>(args[7], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4], (T6)args[5], (T7)args[6], (T8)args[7]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4, T6 args5, T7 args6, T8 args7)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4, args5, args6, args7);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 9)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 9");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T6>(args[5], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T7>(args[6], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T8>(args[7], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T9>(args[8], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4], (T6)args[5], (T7)args[6], (T8)args[7], (T9)args[8]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4, T6 args5, T7 args6, T8 args7, T9 args8)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4, args5, args6, args7, args8);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
internal class InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : BaseInvokableCall2
{
	protected event UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Delegate;

	public InvokableCall2(object target, MethodInfo theFunction)
		: base(target, theFunction)
	{
		Delegate += (UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)System.Delegate.CreateDelegate(typeof(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>), target, theFunction);
	}

	public InvokableCall2(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> action)
	{
		Delegate += action;
	}

	public override void Invoke(object[] args)
	{
		if (args.Length != 10)
		{
			throw new ArgumentException("Passed argument 'args' is invalid size. Expected size is 10");
		}
		BaseInvokableCall2.ThrowOnInvalidArg<T1>(args[0], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T2>(args[1], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T3>(args[2], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T4>(args[3], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T5>(args[4], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T6>(args[5], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T7>(args[6], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T8>(args[7], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T9>(args[8], methodName, targetAssembly);
		BaseInvokableCall2.ThrowOnInvalidArg<T10>(args[9], methodName, targetAssembly);
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate((T1)args[0], (T2)args[1], (T3)args[2], (T4)args[3], (T5)args[4], (T6)args[5], (T7)args[6], (T8)args[7], (T9)args[8], (T10)args[9]);
		}
	}

	public void Invoke(T1 args0, T2 args1, T3 args2, T4 args3, T5 args4, T6 args5, T7 args6, T8 args7, T9 args8, T10 args9)
	{
		if (BaseInvokableCall2.AllowInvoke(Delegate))
		{
			Delegate(args0, args1, args2, args3, args4, args5, args6, args7, args8, args9);
		}
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		if (Delegate.Target == targetObj)
		{
			return Delegate.Method.Equals(method);
		}
		return false;
	}
}
