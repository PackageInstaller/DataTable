using UnityEngine;
using UnityEngine.InputSystem.DualShock;

namespace Lens.Gameplay.Manager.GamepadLight;

internal sealed class PS5GamepadLightOutput : IGamepadLightOutput
{
	private readonly DualShockGamepad _gamepad;

	public PS5GamepadLightOutput(DualShockGamepad gamepad)
	{
		_gamepad = gamepad;
	}

	public void SetLight(Color color, float brightness)
	{
		_gamepad.SetLightBarColor(new Color(color.r * Mathf.Clamp01(brightness), color.g * Mathf.Clamp01(brightness), color.b * Mathf.Clamp01(brightness)));
	}

	public void Clear()
	{
		_gamepad.SetLightBarColor(Color.black);
	}
}
