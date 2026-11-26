using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Render.Effect;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class CrystalMaterialHelperFallbackDriver : ManualUpdateNativeFallbackDriver<CrystalMaterialHelper>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
