using Gameplay.World.MonoUpdateHostManager;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class RenderFieldFallbackDriver : ManualUpdateNativeFallbackDriver<RenderField>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
