using Unity.Mathematics;

namespace Lens.Framework.Managers;

public class CameraGlobalConfig
{
	public float BASE_SENSITIVITY_MIN = 0.1f;

	public float BASE_SENSITIVITY_MAX = 10f;

	public float BASE_SENSITIVITY_DEFAULT_PC = 1f;

	public float BASE_SENSITIVITY_DEFAULT_MOBILE = 1.5f;

	public float BASE_CONTROLLER_STICK_FACTOR = 3f;

	public float PET_CATCH_SENSITIVITY_MIN = 0.1f;

	public float PET_CATCH_SENSITIVITY_MAX = 1f;

	public float PET_CATCH_SENSITIVITY_DEFAULT_PC = 1f;

	public float PET_CATCH_SENSITIVITY_DEFAULT_MOBILE = 1f;

	public float TACTICS_CONTROLLER_STICK_FACTOR = 10f;

	public float CAMERA_ZOOM_CONTROLLER_THRESHOLD = 0.125f;

	private float baseSensitivity { get; set; } = 1f;

	public float BaseSensitivity => baseSensitivity * (float)((!CameraManager.IsForbidInput) ? 1 : 0);

	public float RawBaseSensitivity => baseSensitivity;

	public float petCatcheSensitivity { get; private set; } = 1f;

	public void Reset()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			SetBaseSensitivity(BASE_SENSITIVITY_DEFAULT_PC);
			SetPetCatchSensitivity(PET_CATCH_SENSITIVITY_DEFAULT_PC);
		}
		else
		{
			SetBaseSensitivity(BASE_SENSITIVITY_DEFAULT_MOBILE);
			SetPetCatchSensitivity(PET_CATCH_SENSITIVITY_DEFAULT_MOBILE);
		}
	}

	public void SetBaseSensitivity(float value)
	{
		value = math.min(value, BASE_SENSITIVITY_MAX);
		value = math.max(value, BASE_SENSITIVITY_MIN);
		baseSensitivity = value;
	}

	public void SetPetCatchSensitivity(float value)
	{
		value = math.min(value, PET_CATCH_SENSITIVITY_MAX);
		value = math.max(value, PET_CATCH_SENSITIVITY_MIN);
		petCatcheSensitivity = value;
	}

	public float ConvertToGamepadAxisBaseValue(float value)
	{
		return math.sign(value) * math.pow(value, 2f) * CameraManager.globalConfig.BASE_CONTROLLER_STICK_FACTOR;
	}

	public float ConvertToGamepadAxisTacticsValue(float value)
	{
		return math.sign(value) * math.pow(value, 2f) * CameraManager.globalConfig.TACTICS_CONTROLLER_STICK_FACTOR;
	}
}
