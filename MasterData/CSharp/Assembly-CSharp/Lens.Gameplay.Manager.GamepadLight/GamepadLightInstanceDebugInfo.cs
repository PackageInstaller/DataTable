using UnityEngine;

namespace Lens.Gameplay.Manager.GamepadLight;

public readonly struct GamepadLightInstanceDebugInfo(int lightId, GamepadLightBlendMode blendMode, float phase, float duration, Color color, float brightness)
{
	public readonly int LightId = lightId;

	public readonly GamepadLightBlendMode BlendMode = blendMode;

	public readonly float Phase = phase;

	public readonly float Duration = duration;

	public readonly Color Color = color;

	public readonly float Brightness = brightness;
}
