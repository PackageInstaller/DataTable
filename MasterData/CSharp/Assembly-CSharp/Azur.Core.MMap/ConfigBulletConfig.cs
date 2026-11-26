using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBulletConfig : IAzurConfig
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

	public int bodySize => 502;

	public Hash128Key fingerprint => new Hash128Key(12328374735534414148uL, 17921275916295944068uL);

	public ConfigSurroundInfo surroundInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigSurroundInfo
				{
					pointerOffset = _pointerOffset
				};
			}
			return default;
		}
	}

	public ConfigFollowInfo followInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigFollowInfo
				{
					pointerOffset = _pointerOffset + 45
				};
			}
			return default;
		}
	}

	public Vector3 rotationAxis => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 69);

	public Vector3 targetEur => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 81);

	public Vector3 deathEffectDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 93);

	public Vector3 deathEffectScale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 105);

	public Vector3 deathOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 117);

	public Vector3 targetOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 129);

	public Vector3 collisionSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 141);

	public Vector3 colliderOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 153);

	public Vector3 shooterOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 165);

	public Vector3 preColliderDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 177);

	public Vector3 preColliderOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 189);

	public Vector3 preCollisionSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 201);

	public Vector3 effectScaleOfRoot => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 213);

	public Vector3 effectDirOfRoot => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 225);

	public Vector3 effectOffsetOfRoot => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 237);

	public Vector3 colliderDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 249);

	public VString deathEffectAudioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 261);

	public string deathEffectAudioPackName => deathEffectAudioPackNameVS.value;

	public VString prefabPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 265);

	public string prefabPath => prefabPathVS.value;

	public VString deathEffectMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 269);

	public string deathEffectMediaPackName => deathEffectMediaPackNameVS.value;

	public VString effectAudioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 273);

	public string effectAudioPackName => effectAudioPackNameVS.value;

	public VString effectMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 277);

	public string effectMediaPackName => effectMediaPackNameVS.value;

	public ConfigArray<ConfigBulletLogicObject> bulletLogicObjects => AzurConfigReadHelper.ReadArray<ConfigBulletLogicObject>(_pointerOffset, 281);

	public ConfigArray<ConfigDetectCountStruct> detectCountStructs => AzurConfigReadHelper.ReadArray<ConfigDetectCountStruct>(_pointerOffset, 285);

	public ConfigArray<ConfigKeyFrameBulletCollisionInfo> keyBulletCollisionInfos => AzurConfigReadHelper.ReadArray<ConfigKeyFrameBulletCollisionInfo>(_pointerOffset, 289);

	public ConfigArray<ConfigKeyFrameBulletCollisionInfo> preKeyBulletCollisionInfos => AzurConfigReadHelper.ReadArray<ConfigKeyFrameBulletCollisionInfo>(_pointerOffset, 293);

	public ConfigAnimationCurve speedCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 297)
	};

	public ConfigAnimationCurve angularSpeedCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 301)
	};

	public ConfigBulletAdGroundParameter bulletAdGroundParameter => new ConfigBulletAdGroundParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 305)
	};

	public ConfigBulletTargetCustomInfo bulletTargetCustomInfo => new ConfigBulletTargetCustomInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 309)
	};

	public ConfigLinkBulletInfo linkBulletInfo => new ConfigLinkBulletInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 313)
	};

	public EBulletCollisionState bulletCollisionState => (EBulletCollisionState)AzurConfigReadHelper.ReadInt32(_pointerOffset, 317);

	public EBulletCollisionState preBulletCollisionState => (EBulletCollisionState)AzurConfigReadHelper.ReadInt32(_pointerOffset, 321);

	public EBulletCollisionType preCollisionType => (EBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 325);

	public EBulletCollisionType collisionType => (EBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 329);

	public EBulletFilterType bulletFilterType => (EBulletFilterType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 333);

	public EBulletMoveType bulletMoveType => (EBulletMoveType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 337);

	public BulletConfig.EBulletRotateTargetType bulletRotateTargetType => (BulletConfig.EBulletRotateTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 341);

	public EBulletSpeedType speedType => (EBulletSpeedType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 345);

	public EBulletSpeedType angularSpeedType => (EBulletSpeedType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 349);

	public EBulletTargetType bulletTargetType => (EBulletTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 353);

	public BulletConfig.EBulletTransformTargetType bulletTransformTargetType => (BulletConfig.EBulletTransformTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 357);

	public EBulletType bulletType => (EBulletType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 361);

	public int reboundSkillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 365);

	public int repeatCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 369);

	public int reboundSubSkillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 373);

	public int effectDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 377);

	public int damageEffectId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 381);

	public float startRotateSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 385);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 389);

	public float innerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 393);

	public float height => AzurConfigReadHelper.ReadSingle(_pointerOffset, 397);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 401);

	public float preAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 405);

	public float repeatTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 409);

	public float repeatObstacleTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 413);

	public float preInnerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 417);

	public float preRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 421);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 425);

	public float preHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 429);

	public float rotateAcceleratedSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 433);

	public float deathEffectPlaySpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 437);

	public float captureDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 441);

	public float minParabolaHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 445);

	public float g => AzurConfigReadHelper.ReadSingle(_pointerOffset, 449);

	public float maxTransformDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 453);

	public float parabolaHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 457);

	public float decoyTargetDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 461);

	public float effectPlaySpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 465);

	public float angularSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 469);

	public float visualLerpTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 473);

	public uint bulletId => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 477);

	public bool preFreezeColliderRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 481);

	public bool preFreezeColliderRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 482);

	public bool preFreezeColliderRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 483);

	public bool debugInfo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 484);

	public bool horizontal => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 485);

	public bool baseShooter => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 486);

	public bool forceToDecoyTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 487);

	public bool closeColliderCompensation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 488);

	public bool freezeEffectRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 489);

	public bool followMainControl => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 490);

	public bool preCollision => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 491);

	public bool collision => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 492);

	public bool isLogicVisualDivide => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 493);

	public bool replaceReboundEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 494);

	public bool freezeEffectRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 495);

	public bool freezeColliderRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 496);

	public bool freezeColliderRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 497);

	public bool freezeColliderRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 498);

	public bool freezeEffectRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 499);

	public bool deathSyncEffectTransformInfo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 500);

	public bool canBeRebound => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 501);

	public void GetEffect(List<string> effects)
	{
		if (!string.IsNullOrEmpty(deathEffectMediaPackName))
		{
			effects.Add(deathEffectMediaPackName);
		}
		if (bulletLogicObjects != null)
		{
			for (int i = 0; i < bulletLogicObjects.Count; i++)
			{
				bulletLogicObjects[i].GetEffect(effects);
			}
		}
	}

	public static bool operator ==(ConfigBulletConfig a, ConfigBulletConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletConfig a, ConfigBulletConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletConfig? a, ConfigBulletConfig? b)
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

	public static bool operator !=(ConfigBulletConfig? a, ConfigBulletConfig? b)
	{
		return !(a == b);
	}
}
