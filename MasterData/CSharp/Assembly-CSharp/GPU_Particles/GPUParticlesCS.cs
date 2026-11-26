using System;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace GPU_Particles;

public class GPUParticlesCS : MonoBehaviour
{
	public ComputeShader ParticleSystemKernel;

	[Space(10f)]
	[Header("Particles")]
	public Mesh particlesMesh;

	public Material ParticleMaterial;

	public ColorRamp ColorByLife;

	public Vector2 Lifespan = new Vector2(5f, 5f);

	public int PreWarmFrames;

	[Header("Shape")]
	[Range(0f, 500000f)]
	public int EmissionCount = 65000;

	public Vector2 EmissionSize = new Vector2(1f, 1f);

	public Vector3 EmissionArea = new Vector3(1f, 1f, 1f);

	public bool updateSkinMesh;

	public GameObject skinMeshRoot;

	private SkinnedMeshRenderer[] skinMeshRenderers;

	[Header("Velocity")]
	public Vector3 DirectionSpeed = Vector3.zero;

	public Texture2D VelocityNoise;

	public float noiseRandom;

	public float noiseIntensity;

	[Header("Dissolve")]
	public bool useCenterToEdge;

	public bool useReverse;

	public Texture2D dissolveTex;

	public Vector4 dissolveTexTilingOffset = Vector4.one;

	[ColorUsage(true, true)]
	public Color dissolveColor = Color.white;

	[Range(0f, 1f)]
	public float textureDissolveRange;

	[Range(-0.01f, 1.01f)]
	public float textureDissolveValue;

	[Range(0f, 0.5f)]
	public float uvDissolveRange = 0.2f;

	[Range(-0.01f, 1.01f)]
	public float uvDissolveValue;

	[Range(0f, 1f)]
	public float uvDissolveNoiseIntensity;

	[Header("Debug")]
	public Mesh EmissionSurfaceMesh;

	private ComputeBuffer particlesBuffer;

	private ComputeBuffer visibilityBuffer;

	private ComputeBuffer verticeBuffer;

	private ComputeBuffer triangleBuffer;

	private ComputeBuffer uvBuffer;

	private ComputeBuffer uvBuffer3;

	private int _kernel;

	private Vector3 origin;

	private const int NumElements = 13;

	private const int VertCount = 1048576;

	private const int MaxCount = 500000;

	private MaterialPropertyBlock props;

	private void OnEnable()
	{
		_kernel = ParticleSystemKernel.FindKernel("ParticleSystemKernel");
		props = new MaterialPropertyBlock();
		UpdateSkinMesh();
		CreateBuffers();
		UpdateUniforms();
		if (PreWarmFrames > 0)
		{
			for (int i = 0; i < PreWarmFrames; i++)
			{
				Dispatch();
			}
		}
	}

	private void FixedUpdate()
	{
		if (updateSkinMesh)
		{
			UpdateSkinMesh();
		}
		UpdateUniforms();
		Dispatch();
	}

	private void Update()
	{
		ParticleMaterial.SetVector("_TransformPos", transform.position);
		ParticleMaterial.SetVector("_TransformRot", transform.eulerAngles * (MathF.PI / 180f));
		ParticleMaterial.SetVector("_TransformSca", transform.lossyScale);
		ParticleMaterial.SetFloat("_UvDissolveRange", uvDissolveRange);
		ParticleMaterial.SetFloat("_UvDissolveValue", uvDissolveValue);
		ParticleMaterial.SetBuffer("dataBuffer", particlesBuffer);
		ParticleMaterial.SetBuffer("visibilityBuffer", visibilityBuffer);
		Draw(bound: new Bounds(origin, EmissionArea), mesh: particlesMesh, mat: ParticleMaterial, count: EmissionCount);
	}

	private void OnDisable()
	{
		ReleaseBuffers();
	}

	public void Draw(Mesh mesh, Material mat, Bounds bound, int count, int subMesh = 0)
	{
		if (count > 0)
		{
			Graphics.DrawMeshInstancedProcedural(mesh, subMesh, mat, bound, count);
		}
	}

	private void Dispatch()
	{
		visibilityBuffer.SetCounterValue(0u);
		ParticleSystemKernel.Dispatch(_kernel, 32, 32, 1);
	}

	private void UpdateUniforms()
	{
		origin = transform.position;
		ParticleSystemKernel.SetFloat("dt", Time.deltaTime);
		ParticleSystemKernel.SetVector("origin", origin);
		ParticleSystemKernel.SetVector("lifespanNew", Lifespan);
		ParticleSystemKernel.SetVector("directionSpeed", DirectionSpeed);
		ParticleSystemKernel.SetInt("emissionCount", EmissionCount);
		ParticleSystemKernel.SetVector("emissionSize", EmissionSize);
		ParticleSystemKernel.SetVector("emissionArea", EmissionArea);
		if ((bool)VelocityNoise)
		{
			ParticleSystemKernel.SetTexture(_kernel, "_NoiseTex", VelocityNoise);
		}
		else
		{
			ParticleSystemKernel.SetTexture(_kernel, "_NoiseTex", Texture2D.blackTexture);
		}
		ParticleSystemKernel.SetFloat("noiseRandom", noiseRandom);
		ParticleSystemKernel.SetFloat("noiseIntensity", noiseIntensity);
		if ((bool)EmissionSurfaceMesh)
		{
			if (updateSkinMesh)
			{
				verticeBuffer.SetData(EmissionSurfaceMesh.vertices);
				ParticleSystemKernel.SetBuffer(_kernel, "verticeBuffer", verticeBuffer);
			}
			ParticleSystemKernel.SetInt("triangleCount", EmissionSurfaceMesh.triangles.Length);
			ParticleSystemKernel.SetInt("verticeCount", EmissionSurfaceMesh.vertices.Length);
		}
		if ((bool)dissolveTex)
		{
			ParticleSystemKernel.SetTexture(_kernel, "_DissolveTex", dissolveTex);
		}
		else
		{
			ParticleSystemKernel.SetTexture(_kernel, "_DissolveTex", Texture2D.whiteTexture);
		}
		ParticleSystemKernel.SetVector("_DissolveTex_ST", dissolveTexTilingOffset);
		ParticleSystemKernel.SetFloat("_TexDissolveRange", textureDissolveRange);
		ParticleSystemKernel.SetFloat("_TexDissolveValue", textureDissolveValue);
		ParticleSystemKernel.SetInt("_UseCenterToEdge", useCenterToEdge ? 1 : 0);
		ParticleSystemKernel.SetFloat("_UvDissolveRange", uvDissolveRange);
		ParticleSystemKernel.SetFloat("_UvDissolveValue", uvDissolveValue);
		ParticleSystemKernel.SetFloat("_UvDissolveNoiseIntensity", uvDissolveNoiseIntensity);
		ParticleSystemKernel.SetInt("_UseReverse", useReverse ? 1 : 0);
		if (skinMeshRenderers == null)
		{
			return;
		}
		SkinnedMeshRenderer[] array = skinMeshRenderers;
		foreach (SkinnedMeshRenderer obj in array)
		{
			obj.AZGetPropertyBlock("GPUParticlesCS", props);
			if ((bool)dissolveTex)
			{
				props.SetTexture("_DissolveTex", dissolveTex);
			}
			else
			{
				props.SetTexture("_DissolveTex", Texture2D.whiteTexture);
			}
			props.SetVector("_DissolveTex_ST", dissolveTexTilingOffset);
			props.SetFloat("_TexDissolveRange", textureDissolveRange);
			props.SetInt("_UseCenterToEdge", useCenterToEdge ? 1 : 0);
			props.SetColor("_DissolveColor", dissolveColor);
			props.SetFloat("_UvDissolveRange", uvDissolveRange);
			EffectUtility.SetDissolveValue(props, textureDissolveValue, uvDissolveValue);
			props.SetFloat("_UvDissolveNoiseIntensity", uvDissolveNoiseIntensity);
			props.SetInt("_UseReverse", useReverse ? 1 : 0);
			obj.AZSetPropertyBlock("GPUParticlesCS", props);
			EffectUtility.EnableFadeOnKeyword(obj.sharedMaterial, enable: true);
		}
	}

	private void UpdateSkinMesh()
	{
		if (skinMeshRenderers == null || skinMeshRenderers.Length == 0)
		{
			skinMeshRenderers = skinMeshRoot?.GetComponentsInChildren<SkinnedMeshRenderer>();
		}
		if (skinMeshRenderers != null)
		{
			CombineInstance[] array = new CombineInstance[skinMeshRenderers.Length];
			for (int i = 0; i < skinMeshRenderers.Length; i++)
			{
				SkinnedMeshRenderer obj = skinMeshRenderers[i];
				Mesh mesh = AssetManager.Instance.NewMesh("GPUParticlesCS-update");
				obj.BakeMesh(mesh);
				array[i].mesh = mesh;
				array[i].transform = Matrix4x4.identity;
			}
			if (EmissionSurfaceMesh == null)
			{
				EmissionSurfaceMesh = AssetManager.Instance.NewMesh("GPUParticlesCS-emission");
			}
			EmissionSurfaceMesh.Clear();
			EmissionSurfaceMesh.CombineMeshes(array);
			CombineInstance[] array2 = array;
			foreach (CombineInstance combineInstance in array2)
			{
				UnityEngine.Object.Destroy(combineInstance.mesh);
			}
		}
		else
		{
			EmissionSurfaceMesh = null;
		}
	}

	private void CreateBuffers()
	{
		particlesBuffer = new ComputeBuffer(EmissionCount, 52);
		visibilityBuffer = new ComputeBuffer(EmissionCount, 4, ComputeBufferType.Append);
		float[] array = new float[EmissionCount * 13];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0f;
		}
		particlesBuffer.SetData(array);
		ParticleSystemKernel.SetBuffer(_kernel, "output", particlesBuffer);
		ParticleSystemKernel.SetBuffer(_kernel, "visibilityBuffer", visibilityBuffer);
		if ((bool)EmissionSurfaceMesh)
		{
			verticeBuffer = new ComputeBuffer(EmissionSurfaceMesh.vertexCount, 12);
			verticeBuffer.SetData(EmissionSurfaceMesh.vertices);
			ParticleSystemKernel.SetBuffer(_kernel, "verticeBuffer", verticeBuffer);
			triangleBuffer = new ComputeBuffer(EmissionSurfaceMesh.triangles.Length, 4);
			triangleBuffer.SetData(EmissionSurfaceMesh.triangles);
			ParticleSystemKernel.SetBuffer(_kernel, "triangleBuffer", triangleBuffer);
			uvBuffer = new ComputeBuffer(EmissionSurfaceMesh.uv.Length, 8);
			uvBuffer.SetData(EmissionSurfaceMesh.uv);
			ParticleSystemKernel.SetBuffer(_kernel, "uvBuffer", uvBuffer);
			if (EmissionSurfaceMesh.uv3.Length != 0)
			{
				uvBuffer3 = new ComputeBuffer(EmissionSurfaceMesh.uv3.Length, 8);
				uvBuffer3.SetData(EmissionSurfaceMesh.uv3);
			}
			else
			{
				Debug.LogError("EmissionSurfaceMesh does not have uv3!!!");
				uvBuffer3 = new ComputeBuffer(EmissionSurfaceMesh.uv.Length, 8);
				uvBuffer3.SetData(EmissionSurfaceMesh.uv);
			}
			ParticleSystemKernel.SetBuffer(_kernel, "uvBuffer3", uvBuffer3);
		}
		ColorByLife.Setup();
		ParticleSystemKernel.SetTexture(_kernel, "_colorByLife", ColorByLife.Texture);
	}

	private void ReleaseBuffers()
	{
		if (skinMeshRenderers != null)
		{
			SkinnedMeshRenderer[] array = skinMeshRenderers;
			foreach (SkinnedMeshRenderer obj in array)
			{
				obj.AZGetPropertyBlock("GPUParticlesCS", props);
				props.Clear();
				obj.AZSetPropertyBlock("GPUParticlesCS", props);
				EffectUtility.EnableFadeOnKeyword(obj.sharedMaterial, enable: false);
			}
		}
		particlesBuffer.Release();
		visibilityBuffer.Release();
	}
}
