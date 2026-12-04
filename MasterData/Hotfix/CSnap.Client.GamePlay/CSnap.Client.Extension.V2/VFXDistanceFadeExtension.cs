using System.Buffers;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXDistanceFadeExtension")]
public class VFXDistanceFadeExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public float startFadeDistance = 10f;

	public float fadePerMeter = 0.1f;

	private Color[] _originalColors;

	private MaterialPropertyBlock[] _materialPropertyBlocks;

	private Transform _targetCamTrans;

	private float _curDistance;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (!(_owner == null) && _owner.Renderers != null && _owner.Renderers.Length != 0 && !(Camera.main == null))
		{
			Renderer[] renderers = _owner.Renderers;
			_materialPropertyBlocks = ArrayPool<MaterialPropertyBlock>.Shared.Rent(renderers.Length);
			_originalColors = ArrayPool<Color>.Shared.Rent(renderers.Length);
			for (int i = 0; i < renderers.Length; i++)
			{
				_materialPropertyBlocks[i] = GenericPool<MaterialPropertyBlock>.Get();
				_materialPropertyBlocks[i].Clear();
				Color color = renderers[i].sharedMaterial.GetColor(ShaderEffectPropertyID.MainColor);
				_originalColors[i] = new Color(Mathf.LinearToGammaSpace(color.r), Mathf.LinearToGammaSpace(color.g), Mathf.LinearToGammaSpace(color.b), color.a);
			}
			_targetCamTrans = Camera.main.transform;
		}
	}

	public override void OnDispose()
	{
	}

	public void OnUpdate(float delta)
	{
		Renderer[] renderers = _owner.Renderers;
		_curDistance = Vector3.Distance(transform.position, _targetCamTrans.position);
		if (_curDistance > startFadeDistance)
		{
			float num = _curDistance - startFadeDistance;
			float num2 = Mathf.Min(1f, num * fadePerMeter);
			for (int i = 0; i < renderers.Length; i++)
			{
				float a = Mathf.Max(0f, _originalColors[i].a * (1f - num2));
				Color value = new Color(_originalColors[i].r, _originalColors[i].g, _originalColors[i].b, a);
				_materialPropertyBlocks[i].SetColor(ShaderEffectPropertyID.MainColor, value);
				renderers[i].SetPropertyBlock(_materialPropertyBlocks[i]);
			}
		}
		else
		{
			for (int j = 0; j < renderers.Length; j++)
			{
				_materialPropertyBlocks[j].SetColor(ShaderEffectPropertyID.MainColor, _originalColors[j]);
				renderers[j].SetPropertyBlock(_materialPropertyBlocks[j]);
			}
		}
	}
}
