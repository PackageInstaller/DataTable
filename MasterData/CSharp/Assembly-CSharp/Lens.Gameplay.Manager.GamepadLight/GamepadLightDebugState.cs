using UnityEngine;

namespace Lens.Gameplay.Manager.GamepadLight;

public readonly struct GamepadLightDebugState(GamepadLightPlatform? platform, Color outputColor, float outputBrightness, GamepadLightInstanceDebugInfo? baseLight, GamepadLightInstanceDebugInfo[] overlays)
{
	public readonly GamepadLightPlatform? Platform = platform;

	public readonly Color OutputColor = outputColor;

	public readonly float OutputBrightness = outputBrightness;

	public readonly GamepadLightInstanceDebugInfo? BaseLight = baseLight;

	public readonly GamepadLightInstanceDebugInfo[] Overlays = overlays;
}
