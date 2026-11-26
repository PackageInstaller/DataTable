using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionRemoveBulletParameter : IAzurConfig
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

	public int bodySize => 5;

	public Hash128Key fingerprint => new Hash128Key(16103093477674722370uL, 8907126868996691470uL);

	public int delay => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public bool disableDeadEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 4);

	public static bool operator ==(ConfigActionRemoveBulletParameter a, ConfigActionRemoveBulletParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionRemoveBulletParameter a, ConfigActionRemoveBulletParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionRemoveBulletParameter? a, ConfigActionRemoveBulletParameter? b)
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

	public static bool operator !=(ConfigActionRemoveBulletParameter? a, ConfigActionRemoveBulletParameter? b)
	{
		return !(a == b);
	}
}
