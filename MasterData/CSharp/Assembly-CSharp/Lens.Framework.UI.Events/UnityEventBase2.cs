using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Lens.Framework.UI.Events;

[Serializable]
public abstract class UnityEventBase2 : ISerializationCallbackReceiver
{
	private bool m_CallsDirty = true;

	private InvokableCallList2 m_Calls;

	[SerializeField]
	[FormerlySerializedAs("m_PersistentListeners")]
	private PersistentCallGroup2 m_PersistentCalls;

	protected UnityEventBase2()
	{
		m_Calls = new InvokableCallList2();
		m_PersistentCalls = new PersistentCallGroup2();
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		DirtyPersistentCalls();
	}

	protected MethodInfo FindMethod_Impl(object targetObj, string name)
	{
		return FindMethod_Impl(targetObj.GetType(), name);
	}

	protected abstract MethodInfo FindMethod_Impl(Type targetObjType, string name);

	public abstract BaseInvokableCall2 GetDelegate(object target, MethodInfo theFunction);

	public MethodInfo FindMethod(PersistentCall2 call)
	{
		Type[] array = new Type[call.arguments.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Type.GetType(call.arguments.get_Item(i).unityObjectArgumentAssemblyTypeName, throwOnError: false) ?? typeof(UnityEngine.Object);
		}
		return GetValidMethodInfo(call.target, call.methodName, array);
	}

	public MethodInfo FindMethod(Type listenerType, string name, PersistentListenerMode2 mode, Type argumentType)
	{
		return mode switch
		{
			PersistentListenerMode2.EventDefined => FindMethod_Impl(listenerType, name), 
			PersistentListenerMode2.Void => GetValidMethodInfo(listenerType, name, new Type[0]), 
			PersistentListenerMode2.Object => GetValidMethodInfo(listenerType, name, new Type[1] { argumentType ?? typeof(UnityEngine.Object) }), 
			PersistentListenerMode2.Int => GetValidMethodInfo(listenerType, name, new Type[1] { typeof(int) }), 
			PersistentListenerMode2.Float => GetValidMethodInfo(listenerType, name, new Type[1] { typeof(float) }), 
			PersistentListenerMode2.String => GetValidMethodInfo(listenerType, name, new Type[1] { typeof(string) }), 
			PersistentListenerMode2.Bool => GetValidMethodInfo(listenerType, name, new Type[1] { typeof(bool) }), 
			PersistentListenerMode2.Enum => GetValidMethodInfo(listenerType, name, new Type[1] { typeof(Enum) }), 
			_ => null, 
		};
	}

	public MethodInfo FindMethod(object listener, string name, PersistentListenerMode2 mode, Type[] argumentTypes = null)
	{
		if (mode == PersistentListenerMode2.EventDefined)
		{
			return FindMethod_Impl(listener, name);
		}
		return GetValidMethodInfo(listener, name, argumentTypes);
	}

	public int GetPersistentEventCount()
	{
		return m_PersistentCalls.Count;
	}

	public UnityEngine.Object GetPersistentTarget(int index)
	{
		return m_PersistentCalls.GetListener(index)?.target;
	}

	public string GetPersistentMethodName(int index)
	{
		PersistentCall2 listener = m_PersistentCalls.GetListener(index);
		if (listener != null)
		{
			return listener.methodName;
		}
		return string.Empty;
	}

	private void DirtyPersistentCalls()
	{
		m_Calls.ClearPersistent();
		m_CallsDirty = true;
	}

	private void RebuildPersistentCallsIfNeeded(object[] parameters)
	{
		if (m_CallsDirty)
		{
			m_PersistentCalls.Initialize(m_Calls, this, parameters);
			m_CallsDirty = false;
		}
	}

	public void SetPersistentListenerState(int index, UnityEventCallState state)
	{
		PersistentCall2 listener = m_PersistentCalls.GetListener(index);
		if (listener != null)
		{
			listener.callState = state;
		}
		DirtyPersistentCalls();
	}

	protected void AddListener(object targetObj, MethodInfo method)
	{
		m_Calls.AddListener(GetDelegate(targetObj, method));
	}

	public void AddCall(BaseInvokableCall2 call)
	{
		m_Calls.AddListener(call);
	}

	public int GetListenerCount()
	{
		return m_Calls.GetRuntimeListenerCount();
	}

	protected void RemoveListener(object targetObj, MethodInfo method)
	{
		m_Calls.RemoveListener(targetObj, method);
	}

	public void RemoveAllListeners()
	{
		m_Calls.Clear();
	}

	protected List<BaseInvokableCall2> PrepareInvoke(params object[] parameters)
	{
		RebuildPersistentCallsIfNeeded(parameters);
		return m_Calls.PrepareInvoke();
	}

	protected void Invoke(object[] parameters)
	{
		RebuildPersistentCallsIfNeeded(parameters);
		m_Calls.Invoke(parameters);
	}

	public override string ToString()
	{
		return base.ToString() + " " + GetType().FullName;
	}

	public static MethodInfo GetValidMethodInfo(object obj, string functionName, Type[] argumentTypes)
	{
		return GetValidMethodInfo(obj.GetType(), functionName, argumentTypes);
	}

	public static MethodInfo GetValidMethodInfo(Type objectType, string functionName, Type[] argumentTypes)
	{
		Type type = objectType;
		while (type != typeof(object) && type != null)
		{
			MethodInfo method = type.GetMethod(functionName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, argumentTypes, null);
			if (method != null)
			{
				ParameterInfo[] parameters = method.GetParameters();
				if (parameters.Length == argumentTypes.Length)
				{
					bool flag = true;
					int num = 0;
					ParameterInfo[] array = parameters;
					foreach (ParameterInfo parameterInfo in array)
					{
						flag = argumentTypes[num].IsPrimitive == parameterInfo.ParameterType.IsPrimitive;
						if (!flag)
						{
							break;
						}
						num++;
					}
					if (flag)
					{
						return method;
					}
				}
			}
			type = type.BaseType;
		}
		return null;
	}

	protected bool ValidateRegistration(MethodInfo method, object targetObj, PersistentListenerMode2 mode)
	{
		return ValidateRegistration(method, targetObj, mode, typeof(UnityEngine.Object));
	}

	protected bool ValidateRegistration(MethodInfo method, object targetObj, PersistentListenerMode2 mode, Type argumentType)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method", $"Can not register null method on {targetObj} for callback!");
		}
		if (method.DeclaringType == null)
		{
			throw new NullReferenceException($"Method '{method.Name}' declaring type is null, global methods are not supported");
		}
		Type type;
		if (!method.IsStatic)
		{
			UnityEngine.Object obj = targetObj as UnityEngine.Object;
			if (obj == null || obj.GetInstanceID() == 0)
			{
				throw new ArgumentException(string.Format("Could not register callback {0} on {1}. The class {2} does not derive from UnityEngine.Object", method.Name, targetObj, (targetObj == null) ? "null" : targetObj.GetType().ToString()));
			}
			type = obj.GetType();
			if (!method.DeclaringType.IsAssignableFrom(type))
			{
				throw new ArgumentException($"Method '{method.Name}' declaring type '{method.DeclaringType.Name}' is not assignable from object type '{obj.GetType().Name}'");
			}
		}
		else
		{
			type = method.DeclaringType;
		}
		if (FindMethod(type, method.Name, mode, argumentType) == null)
		{
			return false;
		}
		return true;
	}

	public void AddPersistentListener()
	{
		m_PersistentCalls.AddListener();
	}

	protected void RegisterPersistentListener(int index, object targetObj, MethodInfo method)
	{
		RegisterPersistentListener(index, targetObj, targetObj.GetType(), method);
	}

	protected void RegisterPersistentListener(int index, object targetObj, Type targetObjType, MethodInfo method)
	{
		if (ValidateRegistration(method, targetObj, PersistentListenerMode2.EventDefined))
		{
			m_PersistentCalls.RegisterEventPersistentListener(index, targetObj as UnityEngine.Object, targetObjType, method.Name);
			DirtyPersistentCalls();
		}
	}

	public void RemovePersistentListener(UnityEngine.Object target, MethodInfo method)
	{
		if (!(method == null) && !method.IsStatic && !(target == null) && target.GetInstanceID() != 0)
		{
			m_PersistentCalls.RemoveListeners(target, method.Name);
			DirtyPersistentCalls();
		}
	}

	public void RemovePersistentListener(int index)
	{
		m_PersistentCalls.RemoveListener(index);
		DirtyPersistentCalls();
	}

	public void UnregisterPersistentListener(int index)
	{
		m_PersistentCalls.UnregisterPersistentListener(index);
		DirtyPersistentCalls();
	}

	public void AddVoidPersistentListener(UnityAction call)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVoidPersistentListener(persistentEventCount, call);
	}

	public void RegisterVoidPersistentListener(int index, UnityAction call)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Void))
		{
			m_PersistentCalls.RegisterVoidPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddIntPersistentListener(UnityAction<int> call, int argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterIntPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterIntPersistentListener(int index, UnityAction<int> call, int argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Int))
		{
			m_PersistentCalls.RegisterIntPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddFloatPersistentListener(UnityAction<float> call, float argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterFloatPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterFloatPersistentListener(int index, UnityAction<float> call, float argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Float))
		{
			m_PersistentCalls.RegisterFloatPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddBoolPersistentListener(UnityAction<bool> call, bool argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterBoolPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterBoolPersistentListener(int index, UnityAction<bool> call, bool argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Bool))
		{
			m_PersistentCalls.RegisterBoolPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddEnumPersistentListener(UnityAction<Enum> call, Enum argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterEnumPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterEnumPersistentListener(int index, UnityAction<Enum> call, Enum argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Bool))
		{
			m_PersistentCalls.RegisterEnumPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddStringPersistentListener(UnityAction<string> call, string argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterStringPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterStringPersistentListener(int index, UnityAction<string> call, string argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.String))
		{
			m_PersistentCalls.RegisterStringPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddObjectPersistentListener<T>(UnityAction<T> call, T argument) where T : UnityEngine.Object
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterObjectPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterObjectPersistentListener<T>(int index, UnityAction<T> call, T argument) where T : UnityEngine.Object
	{
		if (call == null)
		{
			throw new ArgumentNullException("call", "Registering a Listener requires a non null call");
		}
		if (ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Object, (argument == null) ? typeof(UnityEngine.Object) : argument.GetType()))
		{
			m_PersistentCalls.RegisterObjectPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddVector2PersistentListener(UnityAction<Vector2> call, Vector2 argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVector2PersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterVector2PersistentListener(int index, UnityAction<Vector2> call, Vector2 argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Vector2))
		{
			m_PersistentCalls.RegisterVector2PersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddVector2IntPersistentListener(UnityAction<Vector2Int> call, Vector2Int argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVector2IntPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterVector2IntPersistentListener(int index, UnityAction<Vector2Int> call, Vector2Int argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Vector2Int))
		{
			m_PersistentCalls.RegisterVector2PersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddVector3PersistentListener(UnityAction<Vector3> call, Vector3 argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVector3PersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterVector3PersistentListener(int index, UnityAction<Vector3> call, Vector3 argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Bool))
		{
			m_PersistentCalls.RegisterVector3PersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddVector3IntPersistentListener(UnityAction<Vector3Int> call, Vector3Int argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVector3IntPersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterVector3IntPersistentListener(int index, UnityAction<Vector3Int> call, Vector3Int argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Bool))
		{
			m_PersistentCalls.RegisterVector3IntPersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}

	public void AddVector4PersistentListener(UnityAction<Vector4> call, Vector4 argument)
	{
		int persistentEventCount = GetPersistentEventCount();
		AddPersistentListener();
		RegisterVector4PersistentListener(persistentEventCount, call, argument);
	}

	public void RegisterVector4PersistentListener(int index, UnityAction<Vector4> call, Vector4 argument)
	{
		if (call != null && ValidateRegistration(call.Method, call.Target, PersistentListenerMode2.Bool))
		{
			m_PersistentCalls.RegisterVector4PersistentListener(index, call.Target as UnityEngine.Object, call.Method.DeclaringType, argument, call.Method.Name);
			DirtyPersistentCalls();
		}
	}
}
