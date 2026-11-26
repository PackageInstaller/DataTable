using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using UnityEngine;

[ExecuteInEditMode]
[ControlExecuteInEditor]
[DisallowMultipleComponent]
public class LineRendererHelperFallbackDriver : ManualUpdateNativeFallbackDriver<LineRendererHelper>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
