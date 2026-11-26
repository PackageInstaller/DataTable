using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Gameplay.Modules.Home.Mono;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class FloatCurveAnimationFallbackDriver : ManualUpdateNativeFallbackDriver<FloatCurveAnimation>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
