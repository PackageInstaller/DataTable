using Lens.Framework.UI;

namespace Lens.Framework.Managers;

public class InputModePC : IInputMode
{
	void IInputMode.Initialize()
	{
		JoystickManager.Disable();
	}

	void IInputMode.OnInputControlMove(bool canControl)
	{
	}

	MouseControlToken IInputMode.OnInputControlCamera(bool isFollow, MouseControlSource eSource, object oOwner)
	{
		MouseControlToken result = InputManager.SetPlatformMouseControl(eSource, oOwner, !isFollow);
		CameraManager.SetControlCameraWithMouse(isFollow, CameraForbidInputReason.UIOpen);
		return result;
	}

	void IInputMode.OnInputControlMouse(bool bShowMouse)
	{
		CameraManager.SetCursor(bShowMouse);
		LSelectableAssistant instance = LSelectableAssistant.Instance;
		if (instance != null)
		{
			instance.SetRefreshSelectedEnabled(bShowMouse);
		}
	}
}
