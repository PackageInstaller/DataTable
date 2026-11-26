namespace Lens.Framework.Managers;

public class InputModeMobile : IInputMode
{
	void IInputMode.Initialize()
	{
		JoystickManager.Enable();
		CameraManager.SetControlCameraWithMouse(value: false, CameraForbidInputReason.UIOpen);
	}

	void IInputMode.OnInputControlMove(bool canControl)
	{
	}

	MouseControlToken IInputMode.OnInputControlCamera(bool isFollow, MouseControlSource eSource, object oOwner)
	{
		if (isFollow)
		{
			InputManager.ReleaseMouseControl(eSource, oOwner);
		}
		CameraManager.SetControlCameraWithMouse(isFollow, CameraForbidInputReason.UIOpen);
		return null;
	}

	void IInputMode.OnInputControlMouse(bool bShowMouse)
	{
	}
}
