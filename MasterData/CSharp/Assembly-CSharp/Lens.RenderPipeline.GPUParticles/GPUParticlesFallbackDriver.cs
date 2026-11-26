using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class GPUParticlesFallbackDriver : ManualUpdateNativeFallbackDriver<GPUParticles>
{
	private void Update()
	{
		Owner?.MonoUpdate();
	}
}
