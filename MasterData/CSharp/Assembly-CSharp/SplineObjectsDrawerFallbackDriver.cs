using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class SplineObjectsDrawerFallbackDriver : ManualUpdateNativeFallbackDriver<SplineObjectsDrawer>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
