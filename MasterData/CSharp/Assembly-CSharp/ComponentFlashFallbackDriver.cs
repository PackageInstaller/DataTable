using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

[DisallowMultipleComponent]
public class ComponentFlashFallbackDriver : ManualUpdateNativeFallbackDriver<ComponentFlash>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
