using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

[DisallowMultipleComponent]
public class VisualizeDebugSystemFallbackDriver : ManualUpdateNativeFallbackDriver<VisualizeDebugSystem>
{
	private void Update()
	{
	}
}
