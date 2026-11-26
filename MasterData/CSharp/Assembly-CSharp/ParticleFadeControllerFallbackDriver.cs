using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class ParticleFadeControllerFallbackDriver : ManualUpdateNativeFallbackDriver<ParticleFadeController>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
