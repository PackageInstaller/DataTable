using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigBulletBornConfig : IAzurConfig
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

	public int bodySize => 12;

	public Hash128Key fingerprint => new Hash128Key(573747448437842158uL, 15453735941028111478uL);

	public int shootSlotId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int delayTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int bulletId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigBulletBornConfig a, ConfigBulletBornConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletBornConfig a, ConfigBulletBornConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletBornConfig? a, ConfigBulletBornConfig? b)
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

	public static bool operator !=(ConfigBulletBornConfig? a, ConfigBulletBornConfig? b)
	{
		return !(a == b);
	}
}
