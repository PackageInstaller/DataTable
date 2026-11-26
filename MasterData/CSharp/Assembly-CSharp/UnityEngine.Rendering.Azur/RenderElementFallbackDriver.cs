using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
[ControlExecuteInEditor]
[DisallowMultipleComponent]
public class RenderElementFallbackDriver : ManualUpdateNativeFallbackDriver<RenderElement>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
