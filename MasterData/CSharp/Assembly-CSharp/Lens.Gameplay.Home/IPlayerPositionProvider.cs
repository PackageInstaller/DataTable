using UnityEngine;

namespace Lens.Gameplay.Home;

public interface IPlayerPositionProvider
{
	Vector3 GetPlayerPosition();

	Vector3 GetPlayerRotation();
}
