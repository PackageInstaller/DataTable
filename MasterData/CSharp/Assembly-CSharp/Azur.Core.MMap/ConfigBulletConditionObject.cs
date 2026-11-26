using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBulletConditionObject : IAzurConfig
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

	public int bodySize => 168;

	public Hash128Key fingerprint => new Hash128Key(8504259137895595615uL, 1223183702034104385uL);

	public Vector3 eulerOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public ConfigFloatValueInfo targetAngleInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigFloatValueInfo
				{
					pointerOffset = _pointerOffset + 24
				};
			}
			return default;
		}
	}

	public ConfigFloatValueInfo targePosDistanceInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigFloatValueInfo
				{
					pointerOffset = _pointerOffset + 32
				};
			}
			return default;
		}
	}

	public ConfigFloatValueInfo heightDistanceInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigFloatValueInfo
				{
					pointerOffset = _pointerOffset + 40
				};
			}
			return default;
		}
	}

	public ConfigFloatValueInfo moveInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigFloatValueInfo
				{
					pointerOffset = _pointerOffset + 48
				};
			}
			return default;
		}
	}

	public ConfigArray<ConfigCustomVariable> customVariables => AzurConfigReadHelper.ReadArray<ConfigCustomVariable>(_pointerOffset, 56);

	public ConfigArray<ConfigRotationInfo> rotationInfos => AzurConfigReadHelper.ReadArray<ConfigRotationInfo>(_pointerOffset, 60);

	public EBulletConditionType conditionType => (EBulletConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public BulletConditionObject.ETargetDirType targetDirType => (BulletConditionObject.ETargetDirType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public ETargetType campType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public BulletConditionObject.EValueConditionType moveValueType => (BulletConditionObject.EValueConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public BulletConditionObject.EValueConditionType heightDistanceType => (BulletConditionObject.EValueConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public BulletConditionObject.EValueConditionType targePosDistanceType => (BulletConditionObject.EValueConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public BulletConditionObject.LoopType loopType => (BulletConditionObject.LoopType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int elementId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int delayTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int injectCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int loopInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int eCollisionLayer => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int skillBoardType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int totalTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int loopCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int lifeTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int collisionLayerCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public float moveDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 132);

	public float heightDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 136);

	public float rayCastDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 140);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 144);

	public float intervalTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 148);

	public float targetPosDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 152);

	public uint collisionEntityTypeCount => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 156);

	public uint collisionEntityType => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 160);

	public bool sumInjectCount => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 164);

	public bool useHeightCheck => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 165);

	public bool useBulletTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 166);

	public bool realTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 167);

	public static bool operator ==(ConfigBulletConditionObject a, ConfigBulletConditionObject b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletConditionObject a, ConfigBulletConditionObject b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletConditionObject? a, ConfigBulletConditionObject? b)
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

	public static bool operator !=(ConfigBulletConditionObject? a, ConfigBulletConditionObject? b)
	{
		return !(a == b);
	}
}
