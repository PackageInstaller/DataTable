using UnityEngine;

namespace Lens.Gameplay.Manager.GamepadLight;

public interface IGamepadLightOutput
{
	void SetLight(Color color, float brightness);

	void Clear();
}
