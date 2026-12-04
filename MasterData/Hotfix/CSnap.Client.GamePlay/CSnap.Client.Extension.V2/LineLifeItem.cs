using System;
using CustomGamePlay;
using UnityEngine;
using cfg;

namespace CSnap.Client.Extension.V2;

[Serializable]
public abstract class LineLifeItem : LineExtensionItemBase
{
	public float lifeSpan = 0.5f;

	protected float _totalLifeSpan;

	protected float _remainLifeSpan;

	protected float LifePercentage
	{
		get
		{
			if (!Mathf.Approximately(_remainLifeSpan, _totalLifeSpan))
			{
				return Mathf.Clamp01(1f - _remainLifeSpan / _totalLifeSpan);
			}
			return 0f;
		}
	}

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		foreach (EDespawnType item in owner.VFXBean.DespawnType)
		{
			switch (item)
			{
			case EDespawnType.TimeOver:
				lifeSpan = Mathf.Min(owner.VFXBean.VfxLifetime, lifeSpan);
				goto end_IL_0061;
			case EDespawnType.AutoRemoveWithFinish:
				lifeSpan = Mathf.Min(owner.autoRemoveTime, lifeSpan);
				goto end_IL_0061;
			}
			continue;
			end_IL_0061:
			break;
		}
		_totalLifeSpan = lifeSpan;
		_remainLifeSpan = lifeSpan;
	}

	public override void OnDispose()
	{
		base.OnDispose();
		renderer.positionCount = 0;
		_remainLifeSpan = 0f;
	}

	public override void OnUpdate(float delta)
	{
		if (_initialized && renderer.gameObject.activeInHierarchy)
		{
			_remainLifeSpan -= delta;
			if (_remainLifeSpan <= 0f)
			{
				OnDispose();
			}
		}
	}
}
