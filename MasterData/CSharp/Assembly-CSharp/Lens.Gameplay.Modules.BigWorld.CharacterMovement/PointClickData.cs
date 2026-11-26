using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class PointClickData : ScriptableObject
{
	public Action<BaseEventData> baseDataPointerClick;

	public void Invoke(BaseEventData data)
	{
		baseDataPointerClick?.Invoke(data);
	}
}
