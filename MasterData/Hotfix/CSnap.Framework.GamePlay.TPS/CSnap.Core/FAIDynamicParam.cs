using System;
using NodeCanvas.Framework;
using Unity.Collections;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
public struct FAIDynamicParam
{
	[ReadOnly]
	public readonly string DisplayName;

	[HideInInspector]
	public readonly string ParamName;

	public BBParameter BBKey;

	public FAIDynamicParam(string displayName, string name, Type type, IBlackboard blackboard, object defaultValue)
	{
		ParamName = name;
		DisplayName = displayName;
		BBKey = BBParameter.CreateInstance(type, blackboard);
		BBKey.value = defaultValue;
	}

	public object GetValue()
	{
		return BBKey.value;
	}
}
