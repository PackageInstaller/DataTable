using System;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class WeaponDissolveControl : MonoBehaviour
{
	public WeaponDissolveAnimator animator;

	public Mesh mesh;

	[SerializeField]
	[Range(0f, 1f)]
	public float textureDissolveValue;

	[SerializeField]
	[Range(0f, 1f)]
	public float uvDissolveValue = 0.25f;

	[SerializeField]
	[Range(0f, 1f)]
	public float diffuseColorAlpha = 1f;

	public float emissionIntensity = 3f;

	public ParticleSystem particleSystem;

	public ParticleSystem[] particleSystems;

	public GameObject weapon;

	public Renderer weaponRenderer;

	public SkinnedMeshRenderer skinnedMeshRenderer;

	public MeshFilter weaponMeshFilter;

	public bool needBake;

	private MaterialPropertyBlock m_block;

	private bool m_isPlaying;

	private Mesh bakedMesh;

	[HideInInspector]
	public Color diffuseColor = Color.white;

	[HideInInspector]
	public Color dissolveColor = new Color(191f / 255f, 61f / 255f, 10f / 255f);

	[HideInInspector]
	public Color emissionColor = new Color(191f / 255f, 77f / 255f, 14f / 255f);

	[HideInInspector]
	public float emissionColorIntensity = 4f;

	[HideInInspector]
	public float dissolveColorIntensity = 3.5f;

	[HideInInspector]
	public Texture dissolveTexture;

	[HideInInspector]
	public Texture emissionTexture;

	[HideInInspector]
	public Texture baseTexture;

	[HideInInspector]
	public float textureDissolveRange = 0.25f;

	[HideInInspector]
	public float uvDissolveRange = 0.03f;

	[HideInInspector]
	public float uvDissolveNoiseIntensity = 0.2f;

	private Action otherShowWeaponAction;

	private Action otherHideWeaponAction;

	private void Awake()
	{
		Initialize();
	}

	private void Start()
	{
	}

	public void Initialize()
	{
		if (particleSystems == null)
		{
			particleSystems = gameObject.GetComponentsInChildren<ParticleSystem>();
		}
		if (Application.isPlaying && mesh != null)
		{
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			shape.mesh = mesh;
		}
		if (particleSystems != null)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				particleSystems[i].Stop();
			}
		}
		if (animator != null)
		{
			animator.onShowWeapon = null;
			animator.onHideWeapon = null;
			animator.onPlayDissolveEffect = null;
			animator.onAnimationFinish = null;
			animator.onShowWeapon = ShowWeapon;
			animator.onHideWeapon = HideWeapon;
			animator.onPlayDissolveEffect = StartDissolveEffect;
			animator.onAnimationFinish = OnDissolveFinish;
		}
		if (m_block == null)
		{
			m_block = new MaterialPropertyBlock();
		}
		weaponRenderer.AZGetPropertyBlock("WeaponDissolveControl", m_block);
		if ((bool)dissolveTexture)
		{
			m_block.SetTexture(MaterialPropId.DissolveTex, dissolveTexture);
		}
		if ((bool)emissionTexture)
		{
			m_block.SetTexture(MaterialPropId.TotalEmissionTex, emissionTexture);
		}
		if ((bool)baseTexture)
		{
			m_block.SetTexture(MaterialPropId.DiffuseMap, baseTexture);
		}
		diffuseColor.a = 1f;
		m_block.SetFloat(MaterialPropId.UvDissolveNoiseIntensity, uvDissolveNoiseIntensity);
		m_block.SetColor(MaterialPropId.DiffuseColor, diffuseColor);
		m_block.SetColor(MaterialPropId.EmissionColor, emissionColor * emissionColorIntensity);
		m_block.SetColor(MaterialPropId.DissolveColor, dissolveColor * dissolveColorIntensity);
		m_block.SetFloat(MaterialPropId.UvDissolveRange, uvDissolveRange);
		m_block.SetFloat(MaterialPropId.TexDissolveRange, textureDissolveRange);
		weaponRenderer.AZSetPropertyBlock("WeaponDissolveControl", m_block);
	}

	private void Update()
	{
		UpdateShaderParams();
	}

	private void UpdateShaderParams(bool force = false)
	{
		if (!(animator == null) && (animator.isPlaying || force))
		{
			if (m_block == null)
			{
				m_block = new MaterialPropertyBlock();
			}
			textureDissolveValue = animator.TextureDissolveValue;
			uvDissolveValue = animator.UvDissolveValue;
			diffuseColorAlpha = animator.DiffuseColorAlpha;
			emissionIntensity = animator.EmissionIntensity;
			weaponRenderer.AZGetPropertyBlock("WeaponDissolveControl", m_block);
			EffectUtility.SetDissolveValue(m_block, textureDissolveValue, uvDissolveValue);
			Color color = m_block.GetColor(MaterialPropId.DiffuseColor);
			color.a = diffuseColorAlpha;
			m_block.SetColor(MaterialPropId.DiffuseColor, color);
			m_block.SetFloat(MaterialPropId.TotalEmissionIntensity, emissionIntensity);
			weaponRenderer.AZSetPropertyBlock("WeaponDissolveControl", m_block);
		}
	}

	public void StartDissolveEffect()
	{
		if (needBake && (bool)skinnedMeshRenderer && (bool)weaponMeshFilter)
		{
			if (bakedMesh == null)
			{
				bakedMesh = AssetManager.Instance.NewMesh("WeaponDissolveControl");
			}
			skinnedMeshRenderer.BakeMesh(bakedMesh, useScale: true);
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			shape.mesh = bakedMesh;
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

	public void SetShowWeaponCallback(Action callback)
	{
		otherShowWeaponAction = callback;
	}

	public void SetHideWeaponCallback(Action callback)
	{
		otherHideWeaponAction = callback;
	}

	public void ShowWeapon()
	{
		if (otherShowWeaponAction != null)
		{
			otherShowWeaponAction();
		}
		else if (weapon != null)
		{
			weapon.SetActive(value: true);
		}
	}

	public void HideWeapon()
	{
		if (otherHideWeaponAction != null)
		{
			otherHideWeaponAction();
		}
		else if (weapon != null)
		{
			weapon.SetActive(value: false);
		}
	}

	public void StartToAppear()
	{
		weaponRenderer.enabled = true;
		StopEffect();
		animator.Play(0, 1f);
	}

	public void StartToDisappear()
	{
		if (weaponRenderer != null)
		{
			weaponRenderer.enabled = true;
		}
		animator?.Play(1);
	}

	public void StopAll()
	{
		animator.Stop();
		StopEffect();
	}

	public void StopEffect()
	{
		if (particleSystems == null)
		{
			return;
		}
		for (int i = 0; i < particleSystems.Length; i++)
		{
			if (particleSystems[i].isPlaying)
			{
				particleSystems[i].Stop();
			}
		}
	}

	public void OnDissolveFinish()
	{
		UpdateShaderParams(force: true);
		m_isPlaying = false;
		weaponRenderer.enabled = false;
	}

	public void ForceUpdate()
	{
		UpdateShaderParams(force: true);
	}

	public void Simulate(int type, float time)
	{
		if (!(animator == null))
		{
			animator.Play(type);
			animator.Evaluate(time);
			ForceUpdate();
		}
	}

	private void OnDisable()
	{
		m_block = null;
	}

	private void OnDestroy()
	{
		if (bakedMesh != null)
		{
			ExternalManager.Destroy(bakedMesh);
		}
		if (gameObject.transform.parent != null)
		{
			Renderer[] componentsInChildren = gameObject.transform.parent.transform.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].MaterialDestroy();
			}
		}
	}
}
