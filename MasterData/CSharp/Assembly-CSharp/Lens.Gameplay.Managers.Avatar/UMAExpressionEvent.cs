using System;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class UMAExpressionEvent : UnityEvent<AvatarData, string, float>
{
	public UMAExpressionEvent()
	{
	}

	public UMAExpressionEvent(UMAExpressionEvent source)
	{
		for (int i = 0; i < source.GetPersistentEventCount(); i++)
		{
			UnityEngine.Object persistentTarget = source.GetPersistentTarget(i);
			AddListener(persistentTarget, UnityEventBase.GetValidMethodInfo(persistentTarget, source.GetPersistentMethodName(i), new Type[3]
			{
				typeof(AvatarData),
				typeof(string),
				typeof(float)
			}));
		}
	}
}
