using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteAlways]
[DisallowMultipleComponent]
public class EffectLODToolFallbackDriver : ManualUpdateNativeFallbackDriver<EffectLODTool>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
