using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CreateThrowableBehaviorData : SkillBehaviorData
{
	public float speed;

	public float speedCurveMaximumTime;

	public float maximumDistance;

	public float explosionRadius;

	public int horizontalAngle;

	public float vSpeed;

	public float airResistance;

	public float gravity;

	public float mass;

	public float phyMaxLifeTime;

	public float delayTime = -1f;

	public float radius;

	public int maxExplosionTargetCount;

	public int toOwnInterval;

	public int toOwnMaxCount;

	public int maxCollideTargetCount;

	public int summonItemIDWhenDead;

	public int interval;

	public int maxTargetCount;

	public MyVector3 spawnOffset;

	public MyVector3 spawnEuler;

	public MyVector3 collisionSize;

	public MyVector3 colliderOffset;

	public Vector3 size;

	public bool explosionWhenReachDestination;

	public bool hasExplosion;

	public bool isRepeat;

	public bool drawCurveInScene;

	public bool summonItemWhenDead;

	[FormerlySerializedAs("m_isHorizontalDest")]
	public bool isHorizontalDest;

	public EThrowableCollisionType collisionType;

	public EThrowableCollisionType onCollideCollisionType;

	public EThrowableSpeedType speedType;

	public EThrowableType throwableType;

	public ETargetType targetType;

	public ECollisionLayer collisionLayer;

	public MyCurve speedCurve;

	public MyCurve heightCurve;

	public string deathEffectPath = string.Empty;

	public string collisionEffectPath = string.Empty;

	public string objPath = string.Empty;

	public List<int> explosionElements = new List<int>();

	public List<int> collisionElements = new List<int>();

	public List<int> injectToOwnElements = new List<int>();

	public List<TElementParams> explosionElementDatas = new List<TElementParams>();

	public List<TElementParams> collisionElementDatas = new List<TElementParams>();

	public List<TElementParams> injectToOwnElementDatas = new List<TElementParams>();

	public string mediaPackName;

	public string deathEffectMediaPackName;

	public string collisionEffectMediaPackName;

	public override Type runtimeType => typeof(EmptyBehavior);

	public override bool runOnRemote => false;

	public void SetPath()
	{
		if (!string.IsNullOrEmpty(deathEffectMediaPackName))
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(deathEffectMediaPackName);
			if (mediaPack != null && !string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				deathEffectPath = mediaPack.GetVfxPrefab(0);
			}
		}
		if (!string.IsNullOrEmpty(collisionEffectMediaPackName))
		{
			TDMediaPack mediaPack2 = TDMediaPackTable.GetMediaPack(collisionEffectMediaPackName);
			if (mediaPack2 != null && !string.IsNullOrEmpty(mediaPack2.GetVfxPrefab(0)))
			{
				collisionEffectPath = mediaPack2.GetVfxPrefab(0);
			}
		}
	}
}
