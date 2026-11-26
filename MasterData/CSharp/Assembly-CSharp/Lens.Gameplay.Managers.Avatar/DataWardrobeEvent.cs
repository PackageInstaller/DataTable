using System;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DataWardrobeEvent : UnityEvent<AvatarData, WardrobeRecipe>
{
	public DataWardrobeEvent()
	{
	}

	public DataWardrobeEvent(DataWardrobeEvent source)
	{
		for (int i = 0; i < source.GetPersistentEventCount(); i++)
		{
			UnityEngine.Object persistentTarget = source.GetPersistentTarget(i);
			AddListener(persistentTarget, UnityEventBase.GetValidMethodInfo(persistentTarget, source.GetPersistentMethodName(i), new Type[2]
			{
				typeof(AvatarData),
				typeof(WardrobeRecipe)
			}));
		}
	}
}
