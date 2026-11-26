using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[DisallowMultipleComponent]
public class StackEffectTextComponentFallbackDriver : ManualUpdateNativeFallbackDriver<StackEffectTextComponent>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
