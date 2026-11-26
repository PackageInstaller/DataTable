using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public readonly struct CameraViewData(Plane[] planes, Vector3 camPos, Vector3 camForward)
{
	public readonly Plane[] planes = planes;

	public readonly Vector3 camPos = camPos;

	public readonly Vector3 camForward = camForward;
}
