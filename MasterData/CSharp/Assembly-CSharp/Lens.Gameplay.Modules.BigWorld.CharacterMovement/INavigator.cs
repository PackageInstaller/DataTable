using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public interface INavigator
{
	Vector3 GetDirection();

	float GetVelocity();

	bool StateCheckAndChange(EntityHandle entity);

	bool IsRunning();
}
