using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDUtility
{
	public static Quaternion LookRotation(float3 _cameraPosition, Vector3 _selfPos, EHUDLookRotationMode _mode)
	{
		return _mode switch
		{
			EHUDLookRotationMode.Horizontal => HorizontalLookRotation(_cameraPosition, _selfPos), 
			EHUDLookRotationMode.Full => LookRotation(_cameraPosition, _selfPos), 
			_ => Quaternion.identity, 
		};
	}

	public static Quaternion HorizontalLookRotation(float3 _cameraPosition, Vector3 _selfPos)
	{
		Vector3 forward = _selfPos - (Vector3)_cameraPosition;
		forward.y = 0f;
		if (!(forward.sqrMagnitude > 0.0001f))
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(forward);
	}

	public static Quaternion LookRotation(float3 _cameraPosition, Vector3 _selfPos)
	{
		Vector3 forward = _selfPos - (Vector3)_cameraPosition;
		if (!(forward.sqrMagnitude > 0.0001f))
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(forward);
	}
}
