using UnityEngine.InputSystem;

namespace Lens.Framework.Managers;

public class ControllerInputRemapper
{
	public static void Initialize()
	{
		string json = "\n            {\n                \"name\": \"DualSensePCTouchpadAsSelect\",\n                \"extend\": \"DualSenseGamepadPC\",\n                \"controls\": [\n                    {\n                        \"name\": \"select\",\n                        \"displayName\": \"Touchpad-Redirect\",\n                        \"offset\": 10,\n                        \"bit\": 1\n                    }\n                ]\n            }";
		string json2 = "\n            {\n                \"name\": \"DualShockTouchpadAsSelect\",\n                \"extend\": \"DualShock4GamepadHID\",\n                \"controls\": [\n                    {\n                        \"name\": \"select\",\n                        \"displayName\": \"Touchpad-Redirect\",\n                        \"offset\": 6,\n                        \"bit\": 1\n                    }\n                ]\n            }";
		InputSystem.RegisterLayoutOverride("\n            {\n                \"name\": \"DualSenseTouchpadAsSelect\",\n                \"extend\": \"DualSenseGamepadHID\",\n                \"controls\": [\n                    {\n                        \"name\": \"select\",\n                        \"displayName\": \"Touchpad-Redirect\",\n                        \"offset\": 8,\n                        \"bit\": 1\n                    }\n                ]\n            }");
		InputSystem.RegisterLayoutOverride(json);
		InputSystem.RegisterLayoutOverride(json2);
	}
}
