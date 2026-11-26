using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[DisallowMultipleComponent]
public sealed class WorldItemCollisionWindowReceiver : MonoBehaviour
{
	public bool IsActive { get; private set; }

	public event Action<WorldItemCollisionWindowReceiver, bool> ActiveStateChanged;

	public void SetCollisionActive(bool active)
	{
		if (IsActive != active)
		{
			IsActive = active;
			ActiveStateChanged?.Invoke(this, active);
		}
	}

	private void OnDisable()
	{
		SetCollisionActive(active: false);
	}

	private void OnDestroy()
	{
		SetCollisionActive(active: false);
		ActiveStateChanged = null;
	}
}
