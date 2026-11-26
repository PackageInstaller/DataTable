using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[DisallowMultipleComponent]
public class BuffComponentFallbackDriver : ManualUpdateNativeFallbackDriver<BuffComponent>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
