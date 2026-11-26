using Azur;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.World.BRG;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;

public class FractureComponent : MonoBehaviour
{
	[SerializeField]
	private Renderer[] Renderers;

	private BreakItemRenderer m_BreakItemRenderer;

	[Header("Params")]
	public float simulateSpeedScale = 1f;

	public Vector3 explosionPoint = Vector3.zero;

	public float explosionTranslateEnergy = 4f;

	public float explosionRotationalEnergy = 1f;

	[Range(0f, 1.5f)]
	public float explosionMassInfluence = 0.5f;

	public Vector3 extraVelocity = Vector3.zero;

	public float shrinkSpeed;

	public Vector3 acceleration = Vector3.zero;

	[Header("破碎控制")]
	public float progress;

	public bool fractureTriggered;

	[Header("DEBUG")]
	[Tooltip("开启时, 手动拖动进度即时生效")]
	public bool debugToggle;

	private MaterialPropertyBlock m_block;

	private static readonly int Fracture = Shader.PropertyToID("_Fracture");

	private static readonly int TranslationalEnergy = Shader.PropertyToID("_TranslationalEnergy");

	private static readonly int RotationalEnergy = Shader.PropertyToID("_RotationalEnergy");

	private static readonly int MassInfluence = Shader.PropertyToID("_MassInfluence");

	private static readonly int ExplosionCenter = Shader.PropertyToID("_ExplosionCenter");

	private static readonly int ExtraVelocity = Shader.PropertyToID("_ExtraVelocity");

	private static readonly int ExplodeTime = Shader.PropertyToID("_ExplodeTime");

	private static readonly int ShrinkSpeed = Shader.PropertyToID("_ShrinkSpeed");

	private static readonly int Acceleration = Shader.PropertyToID("_Acceleration");

	private void OnValidate()
	{
		if (!debugToggle && !Application.isPlaying)
		{
			DisableFractureParams();
		}
	}

	public void DisableFractureParams()
	{
		if ((AzurShell.openBRG && !(m_BreakItemRenderer == null)) || Renderers == null)
		{
			return;
		}
		Renderer[] renderers = Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials;
			if (!Application.isPlaying)
			{
				sharedMaterials = renderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if ((bool)material)
					{
						material.DisableKeyword("_FRACTURE_ON");
					}
				}
				continue;
			}
			sharedMaterials = renderer.MaterialsGet("FractureComponent");
			foreach (Material material2 in sharedMaterials)
			{
				if ((bool)material2)
				{
					material2.DisableKeyword("_FRACTURE_ON");
				}
			}
		}
	}

	public void EnableFracture(bool enable, BreakItemRenderer breakItemRenderer = null)
	{
		m_BreakItemRenderer = breakItemRenderer;
		if (!(m_BreakItemRenderer == null) || Renderers == null)
		{
			return;
		}
		Renderer[] renderers = Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials;
			if (!Application.isPlaying)
			{
				sharedMaterials = renderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if ((bool)material)
					{
						material.SetFloat(Fracture, enable ? 1 : 0);
						material.EnableKeyword("_FRACTURE_ON");
					}
				}
				continue;
			}
			sharedMaterials = renderer.MaterialsGet("FractureComponent");
			foreach (Material material2 in sharedMaterials)
			{
				if ((bool)material2)
				{
					material2.SetFloat(Fracture, enable ? 1 : 0);
					material2.EnableKeyword("_FRACTURE_ON");
				}
			}
		}
	}

	public void StartFracture()
	{
		fractureTriggered = true;
		progress = 0f;
		if (AzurShell.openBRG && m_BreakItemRenderer != null)
		{
			float4 explosionCenter = new float4(transform.InverseTransformPoint(explosionPoint), 0f);
			m_BreakItemRenderer.StartFracture(0f, explosionTranslateEnergy, explosionRotationalEnergy, explosionMassInfluence, shrinkSpeed, explosionCenter, new float4(extraVelocity, 0f), new float4(acceleration, 0f));
		}
		else if (Renderers != null)
		{
			if (m_block == null)
			{
				m_block = new MaterialPropertyBlock();
			}
			Renderer[] renderers = Renderers;
			foreach (Renderer renderer in renderers)
			{
				renderer.AZGetPropertyBlock("FractureComponent", m_block);
				m_block.SetFloat(Fracture, 1f);
				m_block.SetFloat(ExplodeTime, 0f);
				m_block.SetFloat(TranslationalEnergy, explosionTranslateEnergy);
				m_block.SetFloat(RotationalEnergy, explosionRotationalEnergy);
				m_block.SetFloat(MassInfluence, explosionMassInfluence);
				m_block.SetFloat(ShrinkSpeed, shrinkSpeed);
				m_block.SetVector(ExplosionCenter, renderer.transform.InverseTransformPoint(explosionPoint));
				m_block.SetVector(ExtraVelocity, extraVelocity);
				m_block.SetVector(Acceleration, acceleration);
				renderer.AZSetPropertyBlock("FractureComponent", m_block);
			}
		}
	}

	public void SetBRGProgress(float _progress)
	{
		progress = _progress;
		float4 explosionCenter = new float4(transform.InverseTransformPoint(explosionPoint), 0f);
		m_BreakItemRenderer?.UpdateProgress(_progress, explosionTranslateEnergy, explosionRotationalEnergy, explosionMassInfluence, shrinkSpeed, explosionCenter, new float4(extraVelocity, 0f), new float4(acceleration, 0f));
	}

	public void Tick()
	{
		if ((!AzurShell.openBRG && Renderers == null) || !fractureTriggered)
		{
			return;
		}
		progress += Time.deltaTime * simulateSpeedScale;
		if (AzurShell.openBRG && m_BreakItemRenderer != null)
		{
			SetBRGProgress(progress);
			if (progress >= 10f)
			{
				fractureTriggered = false;
			}
			return;
		}
		m_block.SetFloat(ExplodeTime, progress);
		Renderer[] renderers = Renderers;
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].AZSetPropertyBlock("FractureComponent", m_block);
		}
	}

	public void Recover(BreakItemRenderer breakItemRenderer = null)
	{
		fractureTriggered = false;
		m_BreakItemRenderer = breakItemRenderer;
		if (!AzurShell.openBRG && m_BreakItemRenderer == null && Renderers != null)
		{
			progress = 0f;
			if (m_block == null)
			{
				m_block = new MaterialPropertyBlock();
			}
			Renderer[] renderers = Renderers;
			foreach (Renderer r in renderers)
			{
				m_block.SetFloat(Fracture, 1f);
				m_block.SetFloat(ExplodeTime, 0f);
				r.AZSetPropertyBlock("FractureComponent", m_block);
			}
		}
	}

	private void OnDestroy()
	{
		if (AzurShell.openBRG && !(m_BreakItemRenderer == null))
		{
			return;
		}
		Renderer[] renderers = Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (renderer != null)
			{
				Object.Destroy(renderer);
			}
		}
	}
}
