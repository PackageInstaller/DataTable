using System.Reflection;
using UnityEngine;

namespace Lens.Framework.UI.Events;

internal class CachedInvokableCall2<T1> : InvokableCall2<T1>
{
	private readonly object[] m_Args = new object[1];

	public CachedInvokableCall2(Object target, MethodInfo theFunction, T1 arg)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg;
	}

	public override void Invoke(object[] args)
	{
		base.Invoke(m_Args);
	}
}
