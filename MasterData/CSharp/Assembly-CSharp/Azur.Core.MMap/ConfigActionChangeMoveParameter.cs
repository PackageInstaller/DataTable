using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigActionChangeMoveParameter : IAzurConfig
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

	public int bodySize => 202;

	public Hash128Key fingerprint => new Hash128Key(12125491598247706304uL, 1428139114396405367uL);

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

	public Vector3 shooterOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 69);

	public Vector3 targetEur => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 81);

	public Vector3 targetOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 93);

	public Vector3 rotationAxis => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 105);

	public ConfigAnimationCurve speedCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 117)
	};

	public ConfigAnimationCurve angularSpeedCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 121)
	};

	public ConfigBulletAdGroundParameter bulletAdGroundParameter => new ConfigBulletAdGroundParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 125)
	};

	public ConfigBulletTargetCustomInfo bulletTargetCustomInfo => new ConfigBulletTargetCustomInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 129)
	};

	public EBulletMoveType bulletMoveType => (EBulletMoveType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 133);

	public BulletConfig.EBulletRotateTargetType bulletRotateTargetType => (BulletConfig.EBulletRotateTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 137);

	public EBulletSpeedType speedType => (EBulletSpeedType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 141);

	public EBulletSpeedType angularSpeedType => (EBulletSpeedType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 145);

	public EBulletTargetType bulletTargetType => (EBulletTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 149);

	public BulletConfig.EBulletTransformTargetType bulletTransformTargetType => (BulletConfig.EBulletTransformTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 153);

	public float angularSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 157);

	public float decoyTargetDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 161);

	public float maxTransformDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 165);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 169);

	public float captureDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 173);

	public float startRotateSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 177);

	public float g => AzurConfigReadHelper.ReadSingle(_pointerOffset, 181);

	public float parabolaHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 185);

	public float minParabolaHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 189);

	public float rotateAcceleratedSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 193);

	public bool horizontal => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 197);

	public bool baseShooter => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 198);

	public bool followMainControl => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 199);

	public bool refreshCustomTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 200);

	public bool forceToDecoyTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 201);

	public static bool operator ==(ConfigActionChangeMoveParameter a, ConfigActionChangeMoveParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionChangeMoveParameter a, ConfigActionChangeMoveParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionChangeMoveParameter? a, ConfigActionChangeMoveParameter? b)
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

	public static bool operator !=(ConfigActionChangeMoveParameter? a, ConfigActionChangeMoveParameter? b)
	{
		return !(a == b);
	}
}
