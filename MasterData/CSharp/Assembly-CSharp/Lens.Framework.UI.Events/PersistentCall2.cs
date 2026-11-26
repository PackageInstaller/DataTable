using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Lens.Framework.UI.Events;

[Serializable]
public class PersistentCall2 : ISerializationCallbackReceiver
{
	[SerializeField]
	private string m_TargetAssemblyTypeName;

	[FormerlySerializedAs("arguments")]
	[SerializeField]
	private List<ArgumentCache2> m_Arguments = new List<ArgumentCache2>();

	[SerializeField]
	[FormerlySerializedAs("enabled")]
	[FormerlySerializedAs("m_Enabled")]
	private UnityEventCallState m_CallState = UnityEventCallState.RuntimeOnly;

	[SerializeField]
	[FormerlySerializedAs("Instance")]
	private UnityEngine.Object m_Target;

	[FormerlySerializedAs("methodName")]
	[SerializeField]
	private string m_MethodName;

	[SerializeField]
	[FormerlySerializedAs("modes")]
	private List<PersistentListenerMode2> m_Modes = new List<PersistentListenerMode2>();

	public UnityEngine.Object target => m_Target;

	public string targetAssemblyTypeName
	{
		get
		{
			if (string.IsNullOrEmpty(m_TargetAssemblyTypeName) && m_Target != null)
			{
				m_TargetAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(m_Target.GetType().AssemblyQualifiedName);
			}
			return m_TargetAssemblyTypeName;
		}
	}

	public string methodName => m_MethodName;

	public List<ArgumentCache2> arguments => m_Arguments;

	public UnityEventCallState callState
	{
		get
		{
			return m_CallState;
		}
		set
		{
			m_CallState = value;
		}
	}

	public List<PersistentListenerMode2> modes
	{
		get
		{
			return m_Modes;
		}
		set
		{
			m_Modes = value;
		}
	}

	public bool IsValid()
	{
		if (!string.IsNullOrEmpty(targetAssemblyTypeName))
		{
			return !string.IsNullOrEmpty(methodName);
		}
		return false;
	}

	public BaseInvokableCall2 GetRuntimeCall(UnityEventBase2 theEvent, object[] parameters)
	{
		if (m_CallState == UnityEventCallState.RuntimeOnly && !Application.isPlaying)
		{
			return null;
		}
		if (m_CallState == UnityEventCallState.Off || theEvent == null)
		{
			return null;
		}
		if (m_Modes.Count == 0)
		{
			return null;
		}
		MethodInfo methodInfo = theEvent.FindMethod(this);
		if (methodInfo == null)
		{
			return null;
		}
		if (m_Modes.Count == 1)
		{
			UnityEngine.Object obj = (methodInfo.IsStatic ? null : target);
			return m_Modes.get_Item(0) switch
			{
				PersistentListenerMode2.EventDefined => theEvent.GetDelegate(obj, methodInfo), 
				PersistentListenerMode2.Void => new InvokableCall2(obj, methodInfo), 
				PersistentListenerMode2.Object => GetObjectCall(obj, methodInfo, m_Arguments.get_Item(0)), 
				PersistentListenerMode2.Int => new CachedInvokableCall2<int>(obj, methodInfo, m_Arguments.get_Item(0).intArgument), 
				PersistentListenerMode2.Float => new CachedInvokableCall2<float>(obj, methodInfo, m_Arguments.get_Item(0).floatArgument), 
				PersistentListenerMode2.String => new CachedInvokableCall2<string>(obj, methodInfo, m_Arguments.get_Item(0).stringArgument), 
				PersistentListenerMode2.Bool => new CachedInvokableCall2<bool>(obj, methodInfo, m_Arguments.get_Item(0).boolArgument), 
				PersistentListenerMode2.Enum => new CachedInvokableCall2<int>(obj, methodInfo, m_Arguments.get_Item(0).intArgument), 
				PersistentListenerMode2.Vector2 => new CachedInvokableCall2<Vector2>(obj, methodInfo, m_Arguments.get_Item(0).vector2Argument), 
				PersistentListenerMode2.Vector2Int => new CachedInvokableCall2<Vector2Int>(obj, methodInfo, m_Arguments.get_Item(0).vector2IntArgument), 
				PersistentListenerMode2.Vector3 => new CachedInvokableCall2<Vector3>(obj, methodInfo, m_Arguments.get_Item(0).vector3Argument), 
				PersistentListenerMode2.Vector3Int => new CachedInvokableCall2<Vector3Int>(obj, methodInfo, m_Arguments.get_Item(0).vector3IntArgument), 
				PersistentListenerMode2.Vector4 => new CachedInvokableCall2<Vector4>(obj, methodInfo, m_Arguments.get_Item(0).vector4Argument), 
				PersistentListenerMode2.LayerMask => new CachedInvokableCall2<LayerMask>(obj, methodInfo, m_Arguments.get_Item(0).layerMaskArgument), 
				PersistentListenerMode2.Color => new CachedInvokableCall2<Color>(obj, methodInfo, m_Arguments.get_Item(0).colorArgument), 
				_ => null, 
			};
		}
		return GetInvokableCall(target, methodInfo, m_Modes, m_Arguments.ToArray(), parameters);
	}

	private static BaseInvokableCall2 GetObjectCall(UnityEngine.Object target, MethodInfo method, ArgumentCache2 arguments)
	{
		Type type = typeof(UnityEngine.Object);
		if (!string.IsNullOrEmpty(arguments.unityObjectArgumentAssemblyTypeName))
		{
			type = Type.GetType(arguments.unityObjectArgumentAssemblyTypeName, throwOnError: false) ?? typeof(UnityEngine.Object);
		}
		ConstructorInfo constructor = typeof(CachedInvokableCall2<>).MakeGenericType(type).GetConstructor(new Type[3]
		{
			typeof(UnityEngine.Object),
			typeof(MethodInfo),
			type
		});
		UnityEngine.Object obj = arguments.unityObjectArgument;
		if (obj != null && !type.IsAssignableFrom(obj.GetType()))
		{
			obj = null;
		}
		if (obj == null)
		{
			obj = null;
		}
		return constructor.Invoke(new object[3] { target, method, obj }) as BaseInvokableCall2;
	}

	private static BaseInvokableCall2 GetInvokableCall(UnityEngine.Object target, MethodInfo method, List<PersistentListenerMode2> modes, ArgumentCache2[] arguments, object[] informedParameters)
	{
		Type[] array = new Type[arguments.Length];
		Type[] array2 = new Type[arguments.Length + 3];
		object[] array3 = new object[arguments.Length + 3];
		array2[0] = typeof(UnityEngine.Object);
		array2[1] = typeof(MethodInfo);
		array2[2] = typeof(bool);
		array3[0] = target;
		array3[1] = method;
		array3[2] = false;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Type.GetType(arguments[i].unityObjectArgumentAssemblyTypeName, throwOnError: false) ?? typeof(UnityEngine.Object);
			array2[i + 3] = array[i];
			if (modes.get_Item(i) == PersistentListenerMode2.EventDefined)
			{
				array3[2] = true;
				array3[i + 3] = informedParameters[i];
			}
			else
			{
				array3[i + 3] = GetValue(array[i], arguments[i]);
			}
		}
		Type typeFromHandle = typeof(InvokableCall2);
		if (array.Length == 2)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, >);
		}
		else if (array.Length == 3)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , >);
		}
		else if (array.Length == 4)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , >);
		}
		else if (array.Length == 5)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , >);
		}
		else if (array.Length == 6)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , , >);
		}
		else if (array.Length == 7)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , , , >);
		}
		else if (array.Length == 8)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , , , , >);
		}
		else if (array.Length == 9)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , , , , , >);
		}
		else if (array.Length == 10)
		{
			typeFromHandle = typeof(UpdatableInvokableCall<, , , , , , , , , >);
		}
		ConstructorInfo constructor = typeFromHandle.MakeGenericType(array).GetConstructor(array2);
		if (!(constructor == null))
		{
			return constructor.Invoke(array3) as BaseInvokableCall2;
		}
		return null;
	}

	private static object GetValue(Type type, ArgumentCache2 argument)
	{
		if (type == typeof(int) || type.IsEnum)
		{
			return argument.intArgument;
		}
		if (type == typeof(float))
		{
			return argument.floatArgument;
		}
		if (type == typeof(string))
		{
			return argument.stringArgument;
		}
		if (type == typeof(bool))
		{
			return argument.boolArgument;
		}
		if (type == typeof(Vector2))
		{
			return argument.vector2Argument;
		}
		if (type == typeof(Vector2Int))
		{
			return argument.vector2IntArgument;
		}
		if (type == typeof(Vector3))
		{
			return argument.vector3Argument;
		}
		if (type == typeof(Vector3Int))
		{
			return argument.vector3IntArgument;
		}
		if (type == typeof(Vector4))
		{
			return argument.vector4Argument;
		}
		if (type == typeof(LayerMask))
		{
			return argument.layerMaskArgument;
		}
		if (type == typeof(Color))
		{
			return argument.colorArgument;
		}
		return argument.unityObjectArgument;
	}

	public void RegisterPersistentListener(UnityEngine.Object ttarget, Type targetType, string mmethodName)
	{
		m_Target = ttarget;
		m_TargetAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(targetType.AssemblyQualifiedName);
		m_MethodName = methodName;
	}

	public void UnregisterPersistentListener()
	{
		m_MethodName = string.Empty;
		m_Target = null;
		m_TargetAssemblyTypeName = string.Empty;
	}

	public void OnBeforeSerialize()
	{
		m_TargetAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(m_TargetAssemblyTypeName);
	}

	public void OnAfterDeserialize()
	{
		m_TargetAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(m_TargetAssemblyTypeName);
	}
}
