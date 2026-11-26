using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IKinematicProvider
{
	Vector3 GetDisplacement();

	Quaternion GetRotation();
}
