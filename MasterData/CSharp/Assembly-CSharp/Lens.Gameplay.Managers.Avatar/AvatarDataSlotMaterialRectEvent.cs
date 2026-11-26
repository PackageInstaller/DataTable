using System;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarDataSlotMaterialRectEvent : UnityEvent<AvatarData, SlotData, Material, Rect>
{
	public AvatarDataSlotMaterialRectEvent()
	{
	}

	public AvatarDataSlotMaterialRectEvent(AvatarDataSlotMaterialRectEvent source)
	{
		for (int i = 0; i < source.GetPersistentEventCount(); i++)
		{
			UnityEngine.Object persistentTarget = source.GetPersistentTarget(i);
			AddListener(persistentTarget, UnityEventBase.GetValidMethodInfo(persistentTarget, source.GetPersistentMethodName(i), new Type[4]
			{
				typeof(AvatarData),
				typeof(SlotData),
				typeof(Material),
				typeof(Rect)
			}));
		}
	}
}
