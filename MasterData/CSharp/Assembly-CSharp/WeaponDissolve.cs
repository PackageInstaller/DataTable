using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class WeaponDissolve : MonoBehaviour
{
	public static readonly int DiffuseMap = Shader.PropertyToID("_DiffuseMap");

	public static readonly int TotalEmissionTex = Shader.PropertyToID("_TotalEmissionTex");

	public static readonly int DissolveTex = Shader.PropertyToID("_DissolveTex");

	public static readonly int DiffuseColor = Shader.PropertyToID("_DiffuseColor");

	public static readonly int DissolveColor = Shader.PropertyToID("_DissolveColor");

	public static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	public static readonly int TexDissolveValue = Shader.PropertyToID("_TexDissolveValue");

	public static readonly int UvDissolveValue = Shader.PropertyToID("_UvDissolveValue");

	public static readonly int TotalEmissionIntensity = Shader.PropertyToID("_TotalEmissionIntensity");

	public static readonly int DissolveRange = Shader.PropertyToID("_DissolveRange");

	public static readonly int UvDissolveRange = Shader.PropertyToID("_UvDissolveRange");

	public static readonly int AlphaIntensity = Shader.PropertyToID("_AlphaIntensity");

	public static readonly int TexDissolveRange = Shader.PropertyToID("_TexDissolveRange");

	public static readonly int UvDissolveNoiseIntensity = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	public static readonly int DepthOffset = Shader.PropertyToID("_DepthOffset");

	public static readonly int IgnoreDiffuseAlpha = Shader.PropertyToID("_IgnoreDiffuseAlpha");

	private MaterialPropertyBlock propertyBlock;

	private Mesh bakedMesh;

	[Header("武器引用")]
	public GameObject weapon;

	public Renderer weaponEffectRenderer;

	[Header("运行时溶解参数")]
	public float texDissolve;

	public float uvDissolve;

	public float totalEmissionIntensity;

	[Header("初始化参数 - 颜色")]
	public Color diffuseColor = Color.white;

	public Color dissolveColor = new Color(191f / 255f, 61f / 255f, 10f / 255f);

	public float dissolveColorIntensity = 3.5f;

	public Color emissionColor = new Color(191f / 255f, 77f / 255f, 14f / 255f);

	public float emissionColorIntensity = 4f;

	public float depthOffset = -0.001f;

	public bool ignoreDiffuseAlpha = true;

	[Header("初始化参数 - 贴图")]
	public Texture dissolveTexture;

	public Texture emissionTexture;

	public Texture baseTexture;

	[Header("初始化参数 - 范围")]
	public float textureDissolveRange = 0.25f;

	public float uvDissolveRange = 0.03f;

	public float uvDissolveNoiseIntensity = 0.2f;

	[Header("粒子")]
	public ParticleSystem mainParticleSystem;

	public ParticleSystem[] particleSystems;

	public Mesh mesh;

	public bool needBake;

	public SkinnedMeshRenderer skinnedMeshRenderer;

	public MeshFilter weaponMeshFilter;

	public void OnEnable()
	{
		if (propertyBlock == null)
		{
			propertyBlock = new MaterialPropertyBlock();
		}
	}

	public void Update()
	{
	}

	private void OnDisable()
	{
		propertyBlock = null;
	}

	public void Initialize()
	{
		if (weaponEffectRenderer == null)
		{
			return;
		}
		if (particleSystems == null)
		{
			particleSystems = gameObject.GetComponentsInChildren<ParticleSystem>();
		}
		if (Application.isPlaying && mesh != null && mainParticleSystem != null)
		{
			ParticleSystem.ShapeModule shape = mainParticleSystem.shape;
			shape.mesh = mesh;
		}
		if (particleSystems != null)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				particleSystems[i].Stop();
			}
		}
		if (propertyBlock == null)
		{
			propertyBlock = new MaterialPropertyBlock();
		}
		weaponEffectRenderer.AZGetPropertyBlock("WeaponDissolve", propertyBlock);
		if ((bool)dissolveTexture)
		{
			propertyBlock.SetTexture(DissolveTex, dissolveTexture);
		}
		if ((bool)emissionTexture)
		{
			propertyBlock.SetTexture(TotalEmissionTex, emissionTexture);
		}
		if ((bool)baseTexture)
		{
			propertyBlock.SetTexture(DiffuseMap, baseTexture);
		}
		diffuseColor.a = 1f;
		propertyBlock.SetFloat(UvDissolveNoiseIntensity, uvDissolveNoiseIntensity);
		propertyBlock.SetColor(DiffuseColor, diffuseColor);
		propertyBlock.SetColor(EmissionColor, emissionColor * emissionColorIntensity);
		propertyBlock.SetColor(DissolveColor, dissolveColor * dissolveColorIntensity);
		propertyBlock.SetFloat(UvDissolveRange, uvDissolveRange);
		propertyBlock.SetFloat(TexDissolveRange, textureDissolveRange);
		propertyBlock.SetFloat(DepthOffset, depthOffset);
		propertyBlock.SetFloat(IgnoreDiffuseAlpha, ignoreDiffuseAlpha ? 1f : 0f);
		weaponEffectRenderer.AZSetPropertyBlock("WeaponDissolve", propertyBlock);
	}

	public void UpdateDissolveParams(float texDissolveValue, float uvDissolveValue, float diffuseAlpha, float emission)
	{
		if (!(weaponEffectRenderer == null))
		{
			if (propertyBlock == null)
			{
				propertyBlock = new MaterialPropertyBlock();
			}
			texDissolve = texDissolveValue;
			uvDissolve = uvDissolveValue;
			totalEmissionIntensity = emission;
			diffuseColor.a = diffuseAlpha;
			propertyBlock.SetFloat(TexDissolveValue, texDissolveValue);
			propertyBlock.SetFloat(UvDissolveValue, uvDissolveValue);
			propertyBlock.SetColor(DiffuseColor, diffuseColor);
			propertyBlock.SetFloat(TotalEmissionIntensity, emission);
			weaponEffectRenderer.AZSetPropertyBlock("WeaponDissolve", propertyBlock);
		}
	}

	public void StartDissolveEffect()
	{
		if (needBake && (bool)skinnedMeshRenderer && (bool)weaponMeshFilter)
		{
			if (bakedMesh == null)
			{
				bakedMesh = AssetManager.Instance.NewMesh("WeaponDissolve");
			}
			skinnedMeshRenderer.BakeMesh(bakedMesh, useScale: true);
			if (mainParticleSystem != null)
			{
				ParticleSystem.ShapeModule shape = mainParticleSystem.shape;
				shape.mesh = bakedMesh;
			}
			weaponMeshFilter.mesh = bakedMesh;
		}
		StopEffect();
		if (particleSystems != null)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				particleSystems[i].Simulate(0f, withChildren: true, restart: true);
				particleSystems[i].Play();
			}
		}
	}

	public void StopEffect(bool clearParticles = false)
	{
		if (particleSystems == null)
		{
			return;
		}
		for (int i = 0; i < particleSystems.Length; i++)
		{
			ParticleSystem particleSystem = particleSystems[i];
			if (!(particleSystem == null))
			{
				if (clearParticles)
				{
					particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
				else
				{
					particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
				}
			}
		}
	}

	public bool HasAliveParticles()
	{
		if (particleSystems == null)
		{
			return false;
		}
		for (int i = 0; i < particleSystems.Length; i++)
		{
			ParticleSystem particleSystem = particleSystems[i];
			if (particleSystem != null && particleSystem.particleCount > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void Simulate(float time, bool restart = false)
	{
		float maximumDeltaTime = Time.maximumDeltaTime;
		int num = particleSystems.Length;
		for (int i = 0; i < num; i++)
		{
			ParticleSystem particleSystem = particleSystems[i];
			if (!particleSystem.gameObject.activeInHierarchy)
			{
				continue;
			}
			float num2 = time;
			if (restart)
			{
				particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
				if (particleSystem.useAutoRandomSeed)
				{
					particleSystem.useAutoRandomSeed = false;
				}
				particleSystem.randomSeed = (uint)particleSystem.GetInstanceID();
				particleSystem.Simulate(0f, withChildren: false, restart: true, fixedTimeStep: false);
			}
			while (num2 > maximumDeltaTime)
			{
				particleSystem.Simulate(maximumDeltaTime, withChildren: false, restart: false, fixedTimeStep: false);
				num2 -= maximumDeltaTime;
			}
			particleSystem.Simulate(num2, withChildren: false, restart: false, fixedTimeStep: false);
		}
	}

	public void SetWeaponActiveState(bool activeState)
	{
		if (weapon != null)
		{
			weapon.SetActive(activeState);
		}
	}

	public void SetWeaponEffectVisible(bool visible)
	{
		if (weaponEffectRenderer != null)
		{
			weaponEffectRenderer.enabled = visible;
		}
	}

	private void OnDestroy()
	{
		if (bakedMesh != null)
		{
			ExternalManager.Destroy(bakedMesh);
		}
	}
}
