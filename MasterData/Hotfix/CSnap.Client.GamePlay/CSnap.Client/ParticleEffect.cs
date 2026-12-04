using UnityEngine;

namespace CSnap.Client;

public class ParticleEffect : BaseEffect
{
	public ParticleSystem[] ParticleSystems;

	public TrailRenderer[] TrailRenderers;

	public LineRenderer[] LineRenderers;

	public virtual void ResetLineRender()
	{
		LineRenderer[] lineRenderers = LineRenderers;
		for (int i = 0; i < lineRenderers.Length; i++)
		{
			lineRenderers[i].positionCount = 0;
		}
	}
}
