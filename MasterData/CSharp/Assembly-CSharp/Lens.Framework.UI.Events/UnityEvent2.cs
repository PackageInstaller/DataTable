using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Events;

namespace Lens.Framework.UI.Events;

[Serializable]
public class UnityEvent2 : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[0];

	public void AddListener(UnityAction call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[0]);
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction action)
	{
		return new InvokableCall2(action);
	}

	public void Invoke()
	{
		List<BaseInvokableCall2> list = PrepareInvoke();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2 invokableCall)
			{
				invokableCall.Invoke();
			}
			else
			{
				list.get_Item(i).Invoke(m_InvokeArray);
			}
		}
	}

	public void AddPersistentListener(UnityAction call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[1];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[1] { typeof(T1) });
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1> action)
	{
		return new InvokableCall2<T1>(action);
	}

	public void Invoke(T1 arg1)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1> invokableCall)
			{
				invokableCall.Invoke(arg1);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[10];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[10]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5),
			typeof(T6),
			typeof(T7),
			typeof(T8),
			typeof(T9),
			typeof(T10)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			m_InvokeArray[5] = arg6;
			m_InvokeArray[6] = arg7;
			m_InvokeArray[7] = arg8;
			m_InvokeArray[8] = arg9;
			m_InvokeArray[9] = arg10;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[2];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[2]
		{
			typeof(T1),
			typeof(T2)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2> action)
	{
		return new InvokableCall2<T1, T2>(action);
	}

	public void Invoke(T1 arg1, T2 arg2)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[3];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[3]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3> action)
	{
		return new InvokableCall2<T1, T2, T3>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[4];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[4]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4> action)
	{
		return new InvokableCall2<T1, T2, T3, T4>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[5];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[5]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5, T6> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[6];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5, T6> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5, T6> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[6]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5),
			typeof(T6)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5, T6> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5, arg6);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5, T6> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5, arg6);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			m_InvokeArray[5] = arg6;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5, T6> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5, T6, T7> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[7];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5, T6, T7> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5, T6, T7> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[7]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5),
			typeof(T6),
			typeof(T7)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5, T6, T7> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5, T6, T7> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			m_InvokeArray[5] = arg6;
			m_InvokeArray[6] = arg7;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5, T6, T7> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5, T6, T7, T8> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[8];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[8]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5),
			typeof(T6),
			typeof(T7),
			typeof(T8)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			m_InvokeArray[5] = arg6;
			m_InvokeArray[6] = arg7;
			m_InvokeArray[7] = arg8;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5, T6, T7, T8> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
[Serializable]
public abstract class UnityEvent2<T1, T2, T3, T4, T5, T6, T7, T8, T9> : UnityEventBase2
{
	private readonly object[] m_InvokeArray = new object[9];

	public UnityEvent2()
	{
	}

	public void AddListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> call)
	{
		AddCall(GetDelegate(call));
	}

	public void RemoveListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> call)
	{
		RemoveListener(call.Target, call.Method);
	}

	protected override MethodInfo FindMethod_Impl(Type targetObj, string name)
	{
		return UnityEventBase2.GetValidMethodInfo(targetObj, name, new Type[9]
		{
			typeof(T1),
			typeof(T2),
			typeof(T3),
			typeof(T4),
			typeof(T5),
			typeof(T6),
			typeof(T7),
			typeof(T8),
			typeof(T9)
		});
	}

	public override BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9>(target, theFunction);
	}

	private static BaseInvokableCall2 GetDelegate(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> action)
	{
		return new InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9>(action);
	}

	public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
	{
		List<BaseInvokableCall2> list = PrepareInvoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is InvokableCall2<T1, T2, T3, T4, T5, T6, T7, T8, T9> invokableCall)
			{
				invokableCall.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
				continue;
			}
			if (list.get_Item(i) is InvokableCall2 invokableCall2)
			{
				invokableCall2.Invoke();
				continue;
			}
			m_InvokeArray[0] = arg1;
			m_InvokeArray[1] = arg2;
			m_InvokeArray[2] = arg3;
			m_InvokeArray[3] = arg4;
			m_InvokeArray[4] = arg5;
			m_InvokeArray[5] = arg6;
			m_InvokeArray[6] = arg7;
			m_InvokeArray[7] = arg8;
			m_InvokeArray[8] = arg9;
			list.get_Item(i).Invoke(m_InvokeArray);
		}
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> call)
	{
		AddPersistentListener(call, UnityEventCallState.RuntimeOnly);
	}

	public void AddPersistentListener(UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> call, UnityEventCallState callState)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterPersistentListener(persistentEventCount, call);
		SetPersistentListenerState(persistentEventCount, callState);
	}

	public void RegisterPersistentListener(int index, UnityAction<T1, T2, T3, T4, T5, T6, T7, T8, T9> call)
	{
		if (call != null)
		{
			RegisterPersistentListener(index, call.Target, call.Method);
		}
	}
}
