using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigActionResetRotationParameter : IAzurConfig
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

	public int bodySize => 20;

	public Hash128Key fingerprint => new Hash128Key(2053402109844686168uL, 9092433117028328336uL);

	public BulletActionObject.ActionResetRotationParameter.EModifyType modifyType => (BulletActionObject.ActionResetRotationParameter.EModifyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public BulletActionObject.ActionResetRotationParameter.ERotationSpace rotationSpace => (BulletActionObject.ActionResetRotationParameter.ERotationSpace)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public float pitch => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public float yaw => AzurConfigReadHelper.ReadSingle(_pointerOffset, 12);

	public float roll => AzurConfigReadHelper.ReadSingle(_pointerOffset, 16);

	public static bool operator ==(ConfigActionResetRotationParameter a, ConfigActionResetRotationParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionResetRotationParameter a, ConfigActionResetRotationParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionResetRotationParameter? a, ConfigActionResetRotationParameter? b)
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

	public static bool operator !=(ConfigActionResetRotationParameter? a, ConfigActionResetRotationParameter? b)
	{
		return !(a == b);
	}
}
