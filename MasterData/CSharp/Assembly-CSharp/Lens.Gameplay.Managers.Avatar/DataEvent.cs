using System;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DataEvent : UnityEvent<AvatarData>
{
	public DataEvent()
	{
	}

	public DataEvent(DataEvent source)
	{
		for (int i = 0; i < source.GetPersistentEventCount(); i++)
		{
			UnityEngine.Object persistentTarget = source.GetPersistentTarget(i);
			AddListener(persistentTarget, UnityEventBase.GetValidMethodInfo(persistentTarget, source.GetPersistentMethodName(i), new Type[1] { typeof(AvatarData) }));
		}
	}

	public void AddAction(Action<AvatarData> action)
	{
		AddListener(action.Target, action.Method);
	}

	public void RemoveAction(Action<AvatarData> action)
	{
		RemoveListener(action.Target, action.Method);
	}
}
