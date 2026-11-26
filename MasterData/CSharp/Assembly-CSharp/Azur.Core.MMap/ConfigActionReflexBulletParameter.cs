using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigActionReflexBulletParameter : IAzurConfig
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

	public int bodySize => 8;

	public Hash128Key fingerprint => new Hash128Key(7226664609924408424uL, 3067027987859731985uL);

	public BulletActionObject.ActionReflexBulletParameter.ReflexDir reflex => (BulletActionObject.ActionReflexBulletParameter.ReflexDir)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int collisionLayer => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigActionReflexBulletParameter a, ConfigActionReflexBulletParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionReflexBulletParameter a, ConfigActionReflexBulletParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionReflexBulletParameter? a, ConfigActionReflexBulletParameter? b)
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

	public static bool operator !=(ConfigActionReflexBulletParameter? a, ConfigActionReflexBulletParameter? b)
	{
		return !(a == b);
	}
}
