using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Framework.Managers;

public class PhotographVirtualCameraInputProvider : VirtualCameraInputProvider
{
	[Tooltip("bool action for controller camera (Action Name/Id)")]
	public string ControllerCameraName;

	public override float GetAxisValue(int axis)
	{
		if (enabled && !string.IsNullOrEmpty(ControllerCameraName))
		{
			InputAction action = InputManager.GetAction(ControllerCameraName);
			if (action != null && action.IsPressed())
			{
				return base.GetAxisValue(axis);
			}
		}
		return 0f;
	}
}
