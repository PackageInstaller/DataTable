using UnityEngine;

[ExecuteInEditMode]
public class WaterTrailParticle : MonoBehaviour
{
	public ParticleSystem particleSystem;

	public Material trailMat;

	public AnimationCurve layer1FlipBookRange = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public AnimationCurve dissolveRange = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	private MaterialPropertyBlock propertyBlock;

	private const int ParticleMaxCount = 1;

	private ParticleSystem.Particle[] particles;

	private float time;

	private int _Layer1FlipBookTime = Shader.PropertyToID("_Layer1FlipBookTime");

	private int _NormalFlipBookTime = Shader.PropertyToID("_NormalFlipBookTime");

	private int _DissolveFlipBookTime = Shader.PropertyToID("_DissolveFlipBookTime");

	private int _DissolveRange = Shader.PropertyToID("_DissolveRange");

	private void Awake()
	{
		particles = new ParticleSystem.Particle[1];
		if (particleSystem == null)
		{
			particleSystem = GetComponent<ParticleSystem>();
		}
	}

	private void Update()
	{
		if (!(particleSystem == null) && !(trailMat == null))
		{
			if (particles == null)
			{
				particles = new ParticleSystem.Particle[1];
			}
			particleSystem.GetParticles(particles, 1);
			for (int i = 0; i < 1; i++)
			{
				time = 1f - particles[i].remainingLifetime / particles[i].startLifetime;
			}
			trailMat.SetFloat(_Layer1FlipBookTime, layer1FlipBookRange.Evaluate(time));
			trailMat.SetFloat(_NormalFlipBookTime, layer1FlipBookRange.Evaluate(time));
			trailMat.SetFloat(_DissolveFlipBookTime, layer1FlipBookRange.Evaluate(time));
			trailMat.SetFloat(_DissolveRange, dissolveRange.Evaluate(time));
		}
	}
}
