using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class DistortionItem : VFXExtensionItemBase
{
	public ParticleSystemRenderer renderer;

	public AnimationCurve fireCount2DistortionCurve;

	public AnimationCurve notFireTime2DistortionCurve;

	public Vector2 range = new Vector2(0f, 1f);

	private float _intensity;

	private float _lastEndFireIntensity;

	private MaterialPropertyBlock _materialPropertyBlock;

	private uint _spawnerEntityID;

	private VFXBase _owner;

	private Entity spawnerEntity => _owner?.SpawnWorld?.GetEntity(_spawnerEntityID);

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		_owner = owner;
		_spawnerEntityID = spawnParam.SpawnerEntityId;
		if (_materialPropertyBlock == null)
		{
			_materialPropertyBlock = GenericPool<MaterialPropertyBlock>.Get();
		}
		_materialPropertyBlock.Clear();
	}

	public override void OnUpdate(float delta)
	{
		if (_initialized && renderer.gameObject.activeInHierarchy)
		{
			UpdateIntensity();
			_materialPropertyBlock.SetFloat(ShaderEffectUtils.IntensityID, _intensity);
			renderer.SetPropertyBlock(_materialPropertyBlock);
		}
	}

	public override void OnDispose()
	{
		base.OnDispose();
		_lastEndFireIntensity = 0f;
		_intensity = 0f;
		if (_materialPropertyBlock != null)
		{
			GenericPool<MaterialPropertyBlock>.Release(_materialPropertyBlock);
			_materialPropertyBlock = null;
		}
	}

	private void UpdateIntensity()
	{
		if (spawnerEntity == null)
		{
			return;
		}
		WeaponFireStateComponent component = spawnerEntity.GetComponent<WeaponFireStateComponent, Game>();
		WeaponFireStateLocalComponent component2 = spawnerEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
		if (component != null && component2 != null)
		{
			AcInt fireCounts = component.m_FireCounts;
			if (fireCounts != 0)
			{
				float num = (_lastEndFireIntensity = fireCount2DistortionCurve.Evaluate((int)fireCounts));
				if (num > _intensity)
				{
					_intensity = num;
				}
			}
			else
			{
				float lastFireStateEndTime = component2.lastFireStateEndTime;
				float commandFrameTime = _owner.SpawnWorld.CommandFrameTime;
				float num2 = notFireTime2DistortionCurve.Evaluate(commandFrameTime - lastFireStateEndTime);
				_intensity = _lastEndFireIntensity + num2;
			}
		}
		float min = Mathf.Min(range.x, range.y);
		float max = Mathf.Max(range.x, range.y);
		_intensity = Mathf.Clamp(_intensity, min, max);
	}
}
