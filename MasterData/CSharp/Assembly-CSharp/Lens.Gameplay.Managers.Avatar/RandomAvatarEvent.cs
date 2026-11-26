using System;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class RandomAvatarEvent : UnityEvent<GameObject, GameObject>
{
	public RandomAvatarEvent()
	{
	}

	public RandomAvatarEvent(RandomAvatarEvent source)
	{
		for (int i = 0; i < source.GetPersistentEventCount(); i++)
		{
			UnityEngine.Object persistentTarget = source.GetPersistentTarget(i);
			AddListener(persistentTarget, UnityEventBase.GetValidMethodInfo(persistentTarget, source.GetPersistentMethodName(i), new Type[2]
			{
				typeof(GameObject),
				typeof(GameObject)
			}));
		}
	}
}
