using Gameplay.World.MonoUpdateHostManager;

namespace UnityEngine.Rendering.Azur;

[DisallowMultipleComponent]
public class WeatherMotionElementFallbackDriver : ManualUpdateNativeFallbackDriver<WeatherMotionElement>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
