using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LoadingScreenShot : MonoBehaviour
{
	private const string _rtName = "Loading";

	private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

	private const GameRenderPostProcess.GlobalTextureType TextureType = GameRenderPostProcess.GlobalTextureType.MainCameraFinal;

	public List<ParticleSystem> _shotMartial;

	private readonly Dictionary<Material, Texture> _originalTextures = new Dictionary<Material, Texture>();

	private readonly Dictionary<Transform, Vector3> _originalScales = new Dictionary<Transform, Vector3>();

	private RenderTexture _rt;

	private void OnEnable()
	{
		try
		{
			RenderTexture globalTexture = GameRenderPostProcess.Instance.GetGlobalTexture(GameRenderPostProcess.GlobalTextureType.MainCameraFinal);
			if (globalTexture == null || _shotMartial == null)
			{
				return;
			}
			_rt = RenderTexture.GetTemporary(globalTexture.descriptor);
			_rt.name = "Loading";
			RenderTexture active = RenderTexture.active;
			try
			{
				Graphics.Blit(globalTexture, _rt);
			}
			finally
			{
				RenderTexture.active = active;
			}
			foreach (ParticleSystem item in _shotMartial)
			{
				if (!(item == null))
				{
					Material material = item.GetComponent<ParticleSystemRenderer>().material;
					if (!_originalTextures.ContainsKey(material))
					{
						_originalTextures.Add(material, material.GetTexture(MainTexId));
					}
					material.SetTexture(MainTexId, _rt);
				}
			}
			FitSnapshotParticles();
		}
		catch (Exception e)
		{
			ReleaseSnapshot();
			LogGame.LogException(e);
		}
	}

	private void OnTransformParentChanged()
	{
		if (isActiveAndEnabled && _rt != null)
		{
			FitSnapshotParticles();
		}
	}

	private void FitSnapshotParticles()
	{
		if (_rt == null || _shotMartial == null)
		{
			return;
		}
		Canvas componentInParent = GetComponentInParent<Canvas>();
		Camera camera = ((componentInParent != null) ? componentInParent.rootCanvas.worldCamera : null);
		if (camera == null)
		{
			return;
		}
		foreach (ParticleSystem item in _shotMartial)
		{
			if (!(item == null))
			{
				ParticleSystem.MainModule main = item.main;
				Transform transform = item.transform;
				float z = camera.WorldToViewportPoint(transform.position).z;
				Vector3 a = camera.ViewportToWorldPoint(new Vector3(0.5f, 0f, z));
				Vector3 b = camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, z));
				float num = Vector3.Distance(a, b);
				float num2 = num * (float)_rt.width / (float)_rt.height;
				Vector3 lossyScale = transform.parent.lossyScale;
				if (!_originalScales.TryGetValue(transform, out var value))
				{
					value = transform.localScale;
					_originalScales.Add(transform, value);
				}
				transform.localScale = new Vector3(Mathf.Sign(value.x) * num2 / (main.startSizeX.constant * Mathf.Abs(lossyScale.x)), Mathf.Sign(value.y) * num / (main.startSizeY.constant * Mathf.Abs(lossyScale.y)), value.z);
			}
		}
	}

	private void ReleaseSnapshot()
	{
		foreach (KeyValuePair<Transform, Vector3> originalScale in _originalScales)
		{
			if (originalScale.Key != null)
			{
				originalScale.Key.localScale = originalScale.Value;
			}
		}
		_originalScales.Clear();
		foreach (KeyValuePair<Material, Texture> originalTexture in _originalTextures)
		{
			if (originalTexture.Key != null)
			{
				originalTexture.Key.SetTexture(MainTexId, originalTexture.Value);
			}
		}
		_originalTextures.Clear();
		if (_rt != null)
		{
			RenderTexture.ReleaseTemporary(_rt);
			_rt = null;
		}
	}

	private void OnDisable()
	{
		ReleaseSnapshot();
	}
}
