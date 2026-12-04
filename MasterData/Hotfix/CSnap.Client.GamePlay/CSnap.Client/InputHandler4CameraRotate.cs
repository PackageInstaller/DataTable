using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class InputHandler4CameraRotate
{
	public float MouseRotationSensitivity { get; set; } = 3f;

	public Vector2 RotationVector { get; private set; } = Vector2.zero;

	public void Init()
	{
	}

	public void Clear()
	{
	}

	public bool Update(World world, float dt, InputConfigCopy inputConfig)
	{
		float axis = Input.GetAxis("Mouse X");
		float axis2 = Input.GetAxis("Mouse Y");
		if (Mathf.Abs(axis) <= 0f && Mathf.Abs(axis2) <= 0f)
		{
			RotationVector = Vector2.zero;
			return false;
		}
		Vector2 rotationVector = new Vector2(axis, axis2);
		rotationVector.x *= inputConfig.InputSensitivity.x;
		rotationVector.y *= inputConfig.InputSensitivity.y;
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return false;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
		{
			rotationVector.x *= inputConfig.ZoomInputSensitivity.x;
			rotationVector.y *= inputConfig.ZoomInputSensitivity.y;
		}
		if (WeaponStateUtil.GetWeaponIsInGeneralAdsState(currentWeaponEntity))
		{
			rotationVector.x *= inputConfig.OpenMirrorSensitivity.x;
			rotationVector.y *= inputConfig.OpenMirrorSensitivity.y;
		}
		Entity cameraEntity = CameraUtil.GetCameraEntity(world);
		if (cameraEntity != null && cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera != null)
		{
			Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
			if ((object)camera != null)
			{
				float fieldOfView = camera.fieldOfView;
				float num = inputConfig.FovCoe * (fieldOfView - inputConfig.StartFov);
				rotationVector.x *= 1f + num;
				rotationVector.y *= 1f + num;
			}
		}
		rotationVector.x *= 1f + inputConfig.PCInputExtraSensitivity.x;
		rotationVector.y *= 1f + inputConfig.PCInputExtraSensitivity.y;
		RotationVector = rotationVector;
		return true;
	}
}
