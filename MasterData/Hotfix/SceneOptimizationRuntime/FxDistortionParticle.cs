using UnityEngine;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
[ExecuteAlways]
public class FxDistortionParticle : MonoBehaviour
{
	private void OnBecameVisible()
	{
		EX_FxDistortionRenderPass.RendererCounter.Increase(this);
	}

	private void OnBecameInvisible()
	{
		EX_FxDistortionRenderPass.RendererCounter.Decrease(this);
	}
}
