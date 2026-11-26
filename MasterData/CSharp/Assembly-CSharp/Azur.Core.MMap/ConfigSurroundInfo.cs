using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigSurroundInfo : IAzurConfig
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

	public int bodySize => 45;

	public Hash128Key fingerprint => new Hash128Key(9188593647436951870uL, 16185007801349313656uL);

	public Vector3 surroundOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public VString surroundBoneNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string surroundBoneName => surroundBoneNameVS.value;

	public ConfigBulletTargetCustomInfo surroundCustomCenter => new ConfigBulletTargetCustomInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public BulletConfig.ESurroundCenterType surroundCenterType => (BulletConfig.ESurroundCenterType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public BulletConfig.ESurroundRotationDir surroundRotationDir => (BulletConfig.ESurroundRotationDir)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public BulletConfig.ESurroundRotationType surroundRotationType => (BulletConfig.ESurroundRotationType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public BulletConfig.ESurroundTargetType surroundTargetType => (BulletConfig.ESurroundTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public float surroundRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float surroundEnterTrackSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public bool bornToSurroundDir => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public static bool operator ==(ConfigSurroundInfo a, ConfigSurroundInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSurroundInfo a, ConfigSurroundInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSurroundInfo? a, ConfigSurroundInfo? b)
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

	public static bool operator !=(ConfigSurroundInfo? a, ConfigSurroundInfo? b)
	{
		return !(a == b);
	}
}
