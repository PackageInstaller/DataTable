using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CSnap.Gameplay;

public interface ICameraHandler
{
	GameObject WorldCameraSocketTS { get; }

	GameObject WorldCameraLookAtSocketTS { get; }

	void ManualUpdateCameraRotation(World world, float3 rotation);
}
