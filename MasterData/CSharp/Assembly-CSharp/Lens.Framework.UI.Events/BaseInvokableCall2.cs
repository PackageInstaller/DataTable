using System;
using System.Reflection;
using UnityEngine;

namespace Lens.Framework.UI.Events;

public abstract class BaseInvokableCall2
{
	protected string targetAssembly;

	protected string methodName;

	protected BaseInvokableCall2()
	{
	}

	protected BaseInvokableCall2(object target, MethodInfo function)
	{
		if (function.IsStatic)
		{
			if (target != null)
			{
				throw new ArgumentException("target must be null");
			}
		}
		else if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (function == null)
		{
			throw new ArgumentNullException("function");
		}
		targetAssembly = target.GetType().AssemblyQualifiedName;
		methodName = function.Name;
	}

	public abstract void Invoke(object[] args);

	protected static void ThrowOnInvalidArg<T>(object arg, string methodName, string targetAssembly)
	{
		if (arg != null && !(arg is T))
		{
			throw new ArgumentException($"Passed argument 'arg' on method '{methodName}' for target '{targetAssembly}' is of the wrong type. Type:{arg.GetType()} Expected:{typeof(T)}");
		}
	}

	protected static bool AllowInvoke(Delegate @delegate)
	{
		object target = @delegate.Target;
		if (target == null)
		{
			return true;
		}
		if (target is UnityEngine.Object obj)
		{
			return obj != null;
		}
		return true;
	}

	public abstract bool Find(object targetObj, MethodInfo method);
}
