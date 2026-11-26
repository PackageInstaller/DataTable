using System.Reflection;
using UnityEngine;

namespace Lens.Framework.UI.Events;

internal class UpdatableInvokableCall<T1, T2> : InvokableCall2<T1, T2>
{
	private readonly object[] m_Args = new object[2];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3> : InvokableCall2<T1, T2, T3>
{
	private readonly object[] m_Args = new object[3];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4> : InvokableCall2<T1, T2, T3, T4>
{
	private readonly object[] m_Args = new object[4];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5> : InvokableCall2<T1, T2, T3, T4, T5>
{
	private readonly object[] m_Args = new object[5];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5, T6> : InvokableCall2<T1, T2, T3, T4, T5, T6>
{
	private readonly object[] m_Args = new object[6];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4, T6 arg5)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_Args[5] = arg5;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5, T6, T7> : InvokableCall2<T1, T2, T3, T4, T5, T6, T7>
{
	private readonly object[] m_Args = new object[7];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4, T6 arg5, T7 arg6)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_Args[5] = arg5;
		m_Args[6] = arg6;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5, T6, T7, T8> : InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8>
{
	private readonly object[] m_Args = new object[8];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4, T6 arg5, T7 arg6, T8 arg7)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_Args[5] = arg5;
		m_Args[6] = arg6;
		m_Args[7] = arg7;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5, T6, T7, T8, T9> : InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
	private readonly object[] m_Args = new object[9];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4, T6 arg5, T7 arg6, T8 arg7, T9 arg8)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_Args[5] = arg5;
		m_Args[6] = arg6;
		m_Args[7] = arg7;
		m_Args[8] = arg8;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
internal class UpdatableInvokableCall<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
	private readonly object[] m_Args = new object[10];

	private bool m_IsEventDefined;

	public UpdatableInvokableCall(Object target, MethodInfo theFunction, bool isEventDefined, T1 arg0, T2 arg1, T3 arg2, T4 arg3, T5 arg4, T6 arg5, T7 arg6, T8 arg7, T9 arg8, T10 arg9)
		: base((object)target, theFunction)
	{
		m_Args[0] = arg0;
		m_Args[1] = arg1;
		m_Args[2] = arg2;
		m_Args[3] = arg3;
		m_Args[4] = arg4;
		m_Args[5] = arg5;
		m_Args[6] = arg6;
		m_Args[7] = arg7;
		m_Args[8] = arg8;
		m_Args[9] = arg9;
		m_IsEventDefined = isEventDefined;
	}

	public override void Invoke(object[] args)
	{
		if (m_IsEventDefined)
		{
			for (int i = 0; i < args.Length; i++)
			{
				m_Args[i] = args[i];
			}
		}
		base.Invoke(m_Args);
	}
}
