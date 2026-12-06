using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering;

public sealed class VolumeStack : IDisposable
{
	internal Dictionary<Type, VolumeComponent> components;

	internal VolumeStack()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	internal void Reload(IEnumerable<Type> baseTypes)
	{
		if (components == null)
		{
			components = new Dictionary<Type, VolumeComponent>();
		}
		else
		{
			components.Clear();
		}
		foreach (Type baseType in baseTypes)
		{
			VolumeComponent value = (VolumeComponent)ScriptableObject.CreateInstance(baseType);
			components.Add(baseType, value);
		}
	}

	public T GetComponent<T>() where T : VolumeComponent
	{
		return (T)GetComponent(typeof(T));
	}

	public VolumeComponent GetComponent(Type type)
	{
		components.TryGetValue(type, out var value);
		return value;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<Type, VolumeComponent> component in components)
		{
			CoreUtils.Destroy(component.Value);
		}
		components.Clear();
	}
}
