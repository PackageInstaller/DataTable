using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
[DefaultExecutionOrder(999)]
public class DecalParticle : MonoBehaviour
{
	public bool useTransformRotation;

	public bool useTransformScale;

	public AnimationCurve dissolveRange = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve dissolveHardness = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	private const int ParticleMaxCount = 200;

	public ParticleSystem particleSystem;

	private List<Vector4> particleCenterPos = new List<Vector4>();

	private List<Vector4> particleRotations = new List<Vector4>();

	private ParticleSystem.Particle[] particles;

	private Vector3 size;

	private float time;

	private Renderer renderer;

	private MaterialPropertyBlock props;

	private Vector3 psPositonOffset = Vector3.zero;

	private Vector3 psPositonScale = Vector3.one;

	private int _UseTransformScale = Shader.PropertyToID("_UseTransformScale");

	private int _TransformScale = Shader.PropertyToID("_TransformScale");

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Awake()
	{
		particles = new ParticleSystem.Particle[200];
	}

	private void LateUpdate()
	{
		LateUpdateFunction();
	}

	private void LateUpdateFunction()
	{
		if (null == particleSystem)
		{
			return;
		}
		if (particles == null)
		{
			particles = new ParticleSystem.Particle[200];
		}
		if (particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local)
		{
			psPositonOffset = particleSystem.transform.position;
			psPositonScale = particleSystem.transform.lossyScale;
		}
		else
		{
			psPositonOffset = Vector3.zero;
			psPositonScale = Vector3.one;
		}
		particleSystem.GetCustomParticleData(particleCenterPos, ParticleSystemCustomData.Custom1);
		particleSystem.GetCustomParticleData(particleRotations, ParticleSystemCustomData.Custom2);
		particleSystem.GetParticles(particles, particleSystem.particleCount);
		for (int i = 0; i < particleSystem.particleCount; i++)
		{
			size = particles[i].GetCurrentSize3D(particleSystem) / 10f;
			particleCenterPos.set_Item(i, new Vector4(particles[i].position.x * psPositonScale.x + psPositonOffset.x, particles[i].position.y * psPositonScale.y + psPositonOffset.y, particles[i].position.z * psPositonScale.z + psPositonOffset.z, ToFloat(size.x, size.y, size.z)));
			time = 1f - particles[i].remainingLifetime / particles[i].startLifetime;
			if (useTransformRotation || particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local)
			{
				Quaternion quaternion = Quaternion.Euler(particles[i].rotation3D.x, particles[i].rotation3D.y, particles[i].rotation3D.z);
				Quaternion rotation = transform.rotation;
				Vector3 eulerAngles = (quaternion * rotation).eulerAngles;
				particleRotations.set_Item(i, new Vector4(eulerAngles.x * (MathF.PI / 180f), eulerAngles.y * (MathF.PI / 180f), eulerAngles.z * (MathF.PI / 180f), ToFloat(dissolveRange.Evaluate(time), dissolveHardness.Evaluate(time) / 100f)));
			}
			else
			{
				float num = Vector3.Angle(transform.forward, Vector3.right) * Vector3.Dot(Vector3.Cross(transform.forward, Vector3.right).normalized, -Vector3.up);
				particleRotations.set_Item(i, new Vector4(particles[i].rotation3D.x * (MathF.PI / 180f), (particles[i].rotation3D.y + num) * (MathF.PI / 180f), particles[i].rotation3D.z * (MathF.PI / 180f), ToFloat(dissolveRange.Evaluate(time), dissolveHardness.Evaluate(time) / 100f)));
			}
		}
		particleSystem.SetCustomParticleData(particleCenterPos, ParticleSystemCustomData.Custom1);
		particleSystem.SetCustomParticleData(particleRotations, ParticleSystemCustomData.Custom2);
		SetTransformScale();
	}

	private void SetTransformScale()
	{
		if (renderer == null)
		{
			renderer = GetComponent<Renderer>();
		}
		if (!(renderer == null))
		{
			if (props == null)
			{
				props = new MaterialPropertyBlock();
			}
			renderer.AZGetPropertyBlock("DecalParticle", props);
			if (!useTransformScale)
			{
				props.SetFloat(_UseTransformScale, 0f);
				renderer.AZSetPropertyBlock("DecalParticle", props);
			}
			else
			{
				props.SetFloat(_UseTransformScale, 1f);
				props.SetVector(_TransformScale, transform.lossyScale);
				renderer.AZSetPropertyBlock("DecalParticle", props);
			}
		}
	}

	private static float ToFloat(float x, float y)
	{
		x = Mathf.Clamp(x, 0.001f, 1f);
		y = Mathf.Clamp(y, 0.001f, 1f);
		return (Mathf.FloorToInt(y * 4095f) << 12) + Mathf.FloorToInt(x * 4095f);
	}

	private static float ToFloat(float x, float y, float z)
	{
		x = ((x < 0f) ? 0f : ((1f < x) ? 1f : x));
		y = ((y < 0f) ? 0f : ((1f < y) ? 1f : y));
		z = ((z < 0f) ? 0f : ((1f < z) ? 1f : z));
		return (Mathf.FloorToInt(z * 255f) << 16) + (Mathf.FloorToInt(y * 255f) << 8) + Mathf.FloorToInt(x * 255f);
	}

	public void ForceUpdate()
	{
		particleSystem?.Stop();
		particleSystem?.Play();
	}
}
