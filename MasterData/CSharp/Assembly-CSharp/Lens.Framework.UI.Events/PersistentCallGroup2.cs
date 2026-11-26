using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Framework.UI.Events;

[Serializable]
internal class PersistentCallGroup2
{
	[SerializeField]
	[FormerlySerializedAs("m_Listeners")]
	private List<PersistentCall2> m_Calls;

	public int Count => m_Calls.Count;

	public PersistentCallGroup2()
	{
		m_Calls = new List<PersistentCall2>();
	}

	public PersistentCall2 GetListener(int index)
	{
		return m_Calls.get_Item(index);
	}

	public IEnumerable<PersistentCall2> GetListeners()
	{
		return m_Calls;
	}

	public void AddListener()
	{
		m_Calls.Add(new PersistentCall2());
	}

	public void AddListener(PersistentCall2 call)
	{
		m_Calls.Add(call);
	}

	public void RemoveListener(int index)
	{
		m_Calls.RemoveAt(index);
	}

	public void RegisterEventPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.EventDefined);
	}

	public void RegisterVoidPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Void);
	}

	public void RegisterObjectPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, UnityEngine.Object argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Object);
		listener.arguments.Add(new ArgumentCache2
		{
			unityObjectArgument = argument
		});
	}

	public void RegisterIntPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, int argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Int);
		listener.arguments.Add(new ArgumentCache2
		{
			intArgument = argument
		});
	}

	public void RegisterFloatPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, float argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Float);
		listener.arguments.Add(new ArgumentCache2
		{
			floatArgument = argument
		});
	}

	public void RegisterStringPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, string argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.String);
		listener.arguments.Add(new ArgumentCache2
		{
			stringArgument = argument
		});
	}

	public void RegisterBoolPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, bool argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Bool);
		listener.arguments.Add(new ArgumentCache2
		{
			boolArgument = argument
		});
	}

	public void RegisterEnumPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Enum argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Enum);
		listener.arguments.Add(new ArgumentCache2
		{
			enumArgument = argument
		});
	}

	public void RegisterVector2PersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Vector2 argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Vector2);
		listener.arguments.Add(new ArgumentCache2
		{
			vector2Argument = argument
		});
	}

	public void RegisterVector2IntPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Vector2Int argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Vector2Int);
		listener.arguments.Add(new ArgumentCache2
		{
			vector2IntArgument = argument
		});
	}

	public void RegisterVector3PersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Vector3 argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Vector3);
		listener.arguments.Add(new ArgumentCache2
		{
			vector3Argument = argument
		});
	}

	public void RegisterVector3IntPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Vector3Int argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Vector3Int);
		listener.arguments.Add(new ArgumentCache2
		{
			vector3IntArgument = argument
		});
	}

	public void RegisterVector4PersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, Vector4 argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.Vector4);
		listener.arguments.Add(new ArgumentCache2
		{
			vector4Argument = argument
		});
	}

	public void RegisterLayerMaskPersistentListener(int index, UnityEngine.Object targetObj, Type targetObjType, LayerMask argument, string methodName)
	{
		PersistentCall2 listener = GetListener(index);
		listener.RegisterPersistentListener(targetObj, targetObjType, methodName);
		listener.modes.Add(PersistentListenerMode2.LayerMask);
		listener.arguments.Add(new ArgumentCache2
		{
			layerMaskArgument = argument
		});
	}

	public void UnregisterPersistentListener(int index)
	{
		GetListener(index).UnregisterPersistentListener();
	}

	public void RemoveListeners(UnityEngine.Object target, string methodName)
	{
		List<PersistentCall2> list = new List<PersistentCall2>();
		for (int i = 0; i < m_Calls.Count; i++)
		{
			if (m_Calls.get_Item(i).target == target && m_Calls.get_Item(i).methodName == methodName)
			{
				list.Add(m_Calls.get_Item(i));
			}
		}
		m_Calls.RemoveAll(list.Contains);
	}

	public void Initialize(InvokableCallList2 invokableList, UnityEventBase2 unityEventBase, object[] parameters)
	{
		foreach (PersistentCall2 call in m_Calls)
		{
			if (call.IsValid())
			{
				BaseInvokableCall2 runtimeCall = call.GetRuntimeCall(unityEventBase, parameters);
				if (runtimeCall != null)
				{
					invokableList.AddPersistentInvokableCall(runtimeCall);
				}
			}
		}
	}
}
