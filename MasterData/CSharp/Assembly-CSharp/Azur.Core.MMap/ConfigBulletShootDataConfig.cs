using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBulletShootDataConfig : IAzurConfig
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

	public int bodySize => 113;

	public Hash128Key fingerprint => new Hash128Key(11433455566729566952uL, 4459044082055816565uL);

	public Quaternion boneOffsetRotation => AzurConfigReadHelper.Read<Quaternion>(_pointerOffset, 0);

	public Vector3 shootOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 16);

	public Vector3 shootDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 28);

	public Vector3 boneOffsetPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 40);

	public VString recordPositionIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string recordPositionIndex => recordPositionIndexVS.value;

	public VString boneNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string boneName => boneNameVS.value;

	public ConfigArray<ConfigBulletBornConfig> bullets => AzurConfigReadHelper.ReadArray<ConfigBulletBornConfig>(_pointerOffset, 60);

	public ConfigRingShootDataConfig ringShootDataConfig => new ConfigRingShootDataConfig
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 64)
	};

	public EBulletShootLookAtType lookAtType => (EBulletShootLookAtType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public EPositionType positionType => (EPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public EShotLayoutType shotLayoutType => (EShotLayoutType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int linkBulletId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int bulletCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public float bulletCircleAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 88);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 92);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 96);

	public float horDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 100);

	public bool buildLink => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 104);

	public bool followBinePos => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 105);

	public bool ignoreScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 106);

	public bool worldCenter => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 107);

	public bool isLocalRotation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 108);

	public bool followBindRot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 109);

	public bool horizontalY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 110);

	public bool bindBone => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 111);

	public bool isBakeBones => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 112);

	public static bool operator ==(ConfigBulletShootDataConfig a, ConfigBulletShootDataConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletShootDataConfig a, ConfigBulletShootDataConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletShootDataConfig? a, ConfigBulletShootDataConfig? b)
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

	public static bool operator !=(ConfigBulletShootDataConfig? a, ConfigBulletShootDataConfig? b)
	{
		return !(a == b);
	}
}
