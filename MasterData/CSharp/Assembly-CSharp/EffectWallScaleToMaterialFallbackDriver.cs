using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class EffectWallScaleToMaterialFallbackDriver : ManualUpdateNativeFallbackDriver<EffectWallScaleToMaterial>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
