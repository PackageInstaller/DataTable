using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedVector2 : SharedVariable<UnityEngine.Vector2>
{
	public static implicit operator SharedVector2(UnityEngine.Vector2 value)
	{
		return new SharedVector2
		{
			mValue = value
		};
	}
}
