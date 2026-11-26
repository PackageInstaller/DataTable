using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBulletTargetCustomInfo : IAzurConfig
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

	public int bodySize => 24;

	public Hash128Key fingerprint => new Hash128Key(12695575697190925719uL, 5830387562788768043uL);

	public Vector3 bulletTargetPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public VString bulletTargetLocationIDVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string bulletTargetLocationID => bulletTargetLocationIDVS.value;

	public EBulletTargetLocateType bulletTargetLocateType => (EBulletTargetLocateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public EBulletTargetRotateType bulletTargetRotateType => (EBulletTargetRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public static bool operator ==(ConfigBulletTargetCustomInfo a, ConfigBulletTargetCustomInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletTargetCustomInfo a, ConfigBulletTargetCustomInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletTargetCustomInfo? a, ConfigBulletTargetCustomInfo? b)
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

	public static bool operator !=(ConfigBulletTargetCustomInfo? a, ConfigBulletTargetCustomInfo? b)
	{
		return !(a == b);
	}
}
