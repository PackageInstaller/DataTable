using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

public interface IRendererDataActivator
{
	int priority { get; }

	ScriptableRendererData data { get; }
}
