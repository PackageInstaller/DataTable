using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public interface IWorldInteractHost
{
	Vector3 GetWorldPosition();

	EHostType GetHostType();

	bool IsHostValid();
}
