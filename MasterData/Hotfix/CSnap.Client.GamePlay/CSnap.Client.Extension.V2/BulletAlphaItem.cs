using System;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class BulletAlphaItem : LineLifeItem
{
	public AnimationCurve alphaCurve;

	private MaterialPropertyBlock _materialPropertyBlock;

	private Color _startColor;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (_materialPropertyBlock == null)
		{
			_materialPropertyBlock = GenericPool<MaterialPropertyBlock>.Get();
		}
		_materialPropertyBlock.Clear();
		_startColor = renderer.sharedMaterial.GetColor(ShaderEffectPropertyID.MainColor);
		if (spawnParam is VFXBallisticSpawnParam vFXBallisticSpawnParam)
		{
			renderer.positionCount = 2;
			renderer.SetPosition(0, vFXBallisticSpawnParam.Position.ToVector3());
			renderer.SetPosition(1, vFXBallisticSpawnParam.EndPosition.ToVector3());
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_initialized)
		{
			float lifePercentage = LifePercentage;
			float num = alphaCurve.Evaluate(lifePercentage);
			_startColor.a = num;
			_materialPropertyBlock.SetColor(ShaderEffectPropertyID.MainColor, _startColor);
			renderer.SetPropertyBlock(_materialPropertyBlock);
			if (num <= 0f)
			{
				OnDispose();
			}
		}
	}

	public override void OnDispose()
	{
		base.OnDispose();
		if (_materialPropertyBlock != null)
		{
			GenericPool<MaterialPropertyBlock>.Release(_materialPropertyBlock);
			_materialPropertyBlock = null;
		}
	}
}
