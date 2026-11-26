using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigCreateThrowableBehaviorData : IAzurConfig, IConfigSkillBehaviorData
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 310;

	public Hash128Key fingerprint => new Hash128Key(10809617117758797237uL, 9775327002232395484uL);

	public MyVector3 spawnEuler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 collisionSize => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 colliderOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 spawnOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public Vector3 size => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 96);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 108);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString objPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 112);

	public string objPath => objPathVS.value;

	public VString mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 116);

	public string mediaPackName => mediaPackNameVS.value;

	public VString collisionEffectMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 120);

	public string collisionEffectMediaPackName => collisionEffectMediaPackNameVS.value;

	public VString deathEffectMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 124);

	public string deathEffectMediaPackName => deathEffectMediaPackNameVS.value;

	public VString deathEffectPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 128);

	public string deathEffectPath => deathEffectPathVS.value;

	public VString collisionEffectPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 132);

	public string collisionEffectPath => collisionEffectPathVS.value;

	public ConfigArray<int> injectToOwnElements => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 136);

	public ConfigArray<UObjectId> explosionElementDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 140);

	public ConfigArray<UObjectId> collisionElementDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 144);

	public ConfigArray<int> collisionElements => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 148);

	public ConfigArray<UObjectId> injectToOwnElementDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 152);

	public ConfigArray<int> explosionElements => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 156);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 160);

	public ConfigMyCurve heightCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 164)
	};

	public ConfigMyCurve speedCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 168)
	};

	public ECollisionLayer collisionLayer => (ECollisionLayer)AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public EThrowableCollisionType onCollideCollisionType => (EThrowableCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public EThrowableCollisionType collisionType => (EThrowableCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public EThrowableSpeedType speedType => (EThrowableSpeedType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public EThrowableType throwableType => (EThrowableType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int horizontalAngle => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 224);

	public int maxExplosionTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 228);

	public int toOwnInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 232);

	public int toOwnMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 236);

	public int maxCollideTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 240);

	public int summonItemIDWhenDead => AzurConfigReadHelper.ReadInt32(_pointerOffset, 244);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 248);

	public int maxTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 252);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 256);

	public float gravity => AzurConfigReadHelper.ReadSingle(_pointerOffset, 260);

	public float speedCurveMaximumTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 264);

	public float maximumDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 268);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 272);

	public float delayTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 276);

	public float phyMaxLifeTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 280);

	public float mass => AzurConfigReadHelper.ReadSingle(_pointerOffset, 284);

	public float airResistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 288);

	public float vSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 292);

	public float explosionRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 296);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 300);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 301);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 302);

	public bool summonItemWhenDead => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 303);

	public bool explosionWhenReachDestination => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 304);

	public bool hasExplosion => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 305);

	public bool isRepeat => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 306);

	public bool drawCurveInScene => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 307);

	public bool isHorizontalDest => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 308);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 309);

	public static bool operator ==(ConfigCreateThrowableBehaviorData a, ConfigCreateThrowableBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCreateThrowableBehaviorData a, ConfigCreateThrowableBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCreateThrowableBehaviorData? a, ConfigCreateThrowableBehaviorData? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigCreateThrowableBehaviorData? a, ConfigCreateThrowableBehaviorData? b)
	{
		return !(a == b);
	}
}
