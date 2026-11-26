using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Guide;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.QTE;

public static class QTEKeyDisplayHelper
{
	public static string GetKeyDisplayString(EInputKeyType keyType)
	{
		if (keyType == EInputKeyType.None)
		{
			return string.Empty;
		}
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return string.Empty;
		}
		if (GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			InputAction action = InputManager.GetAction(value);
			if (action != null)
			{
				InputBinding? inputBinding = InputManager.FindBindingForDevice(action, InputManager.GetCurrentDevice(includeVirtualMouse: false));
				InputDevice currentDevice = InputManager.GetCurrentDevice(includeVirtualMouse: false);
				return inputBinding.Value.ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions, currentDevice);
			}
		}
		return string.Empty;
	}
}
