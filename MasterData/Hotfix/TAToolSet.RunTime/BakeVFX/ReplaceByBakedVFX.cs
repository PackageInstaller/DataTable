using System;
using CSnap.Core;
using UnityEngine;

namespace BakeVFX;

public class ReplaceByBakedVFX : MonoBehaviour
{
	public static bool UseReplaceByBakedVFX = true;

	public int visibleSubMeshIndex;

	public float playingTime;

	public ParticleSystem originalParticleSystem;

	public Material vaildMaterial;

	public Material invaildMaterial;

	public Mesh targetMesh;

	public MeshFilter targetMeshFilter;

	public MeshRenderer targetRenderer;

	[SerializeField]
	public float _duration;

	[SerializeField]
	private int _meshSubMeshCount;

	private ParticleSystemRenderer originalParticleSystemRenderer;

	private Material[] originalMaterials;

	private Camera m_MainCamera;

	private void OnEnable()
	{
		if (UseReplaceByBakedVFX)
		{
			if (null == targetRenderer)
			{
				if (TryGetComponent<MeshRenderer>(out var component))
				{
					targetRenderer = component;
				}
				else
				{
					targetRenderer = gameObject.AddComponent<MeshRenderer>();
				}
			}
			if (null == targetMeshFilter)
			{
				if (TryGetComponent<MeshFilter>(out var component2))
				{
					targetMeshFilter = component2;
				}
				else
				{
					targetMeshFilter = gameObject.AddComponent<MeshFilter>();
				}
				targetMeshFilter.sharedMesh = targetMesh;
			}
			_meshSubMeshCount = targetMesh.subMeshCount;
			playingTime = 0f;
			visibleSubMeshIndex = 0;
			if (null != originalParticleSystem)
			{
				originalParticleSystem.TryGetComponent<ParticleSystemRenderer>(out originalParticleSystemRenderer);
				if (null != originalParticleSystemRenderer)
				{
					originalParticleSystemRenderer.enabled = false;
					targetRenderer.enabled = true;
				}
				_duration = originalParticleSystem.main.startLifetime.constant;
			}
		}
		else if (null != originalParticleSystemRenderer)
		{
			originalParticleSystemRenderer.enabled = true;
			targetRenderer.enabled = false;
		}
	}

	private void OnDisable()
	{
		if (UseReplaceByBakedVFX && null != originalParticleSystemRenderer)
		{
			originalParticleSystemRenderer.enabled = true;
			targetRenderer.enabled = false;
		}
	}

	public void Tick()
	{
		Profiler.BeginSample("ReplaceByBakedVFX");
		UpdateReplaceParticleSystem(Time.deltaTime);
		Profiler.EndSample();
	}

	private void UpdateReplaceParticleSystem(float deltaTime)
	{
		if (!UseReplaceByBakedVFX)
		{
			return;
		}
		if (playingTime <= _duration)
		{
			playingTime = Math.Clamp(playingTime, 0f, _duration);
			visibleSubMeshIndex = (int)(playingTime / _duration * (float)(_meshSubMeshCount - 1));
			if (targetMeshFilter != null && targetMeshFilter.sharedMesh != null)
			{
				_meshSubMeshCount = targetMeshFilter.sharedMesh.subMeshCount;
			}
			if (originalMaterials == null || originalMaterials.Length != _meshSubMeshCount)
			{
				originalMaterials = new Material[_meshSubMeshCount];
				for (int i = 0; i < _meshSubMeshCount; i++)
				{
					if (i == visibleSubMeshIndex)
					{
						originalMaterials[i] = vaildMaterial;
					}
					else
					{
						originalMaterials[i] = invaildMaterial;
					}
				}
			}
			else
			{
				for (int j = 0; j < _meshSubMeshCount; j++)
				{
					if (j == visibleSubMeshIndex)
					{
						originalMaterials[j] = vaildMaterial;
					}
					else
					{
						originalMaterials[j] = invaildMaterial;
					}
				}
			}
		}
		else
		{
			playingTime = Math.Clamp(playingTime, 0f, _duration);
			visibleSubMeshIndex = (int)(playingTime / _duration * (float)(_meshSubMeshCount - 1));
			for (int k = 0; k < _meshSubMeshCount; k++)
			{
				originalMaterials[k] = invaildMaterial;
			}
		}
		targetRenderer.sharedMaterials = originalMaterials;
		playingTime += deltaTime;
	}

	public static void LinkBakedVFX()
	{
	}
}
