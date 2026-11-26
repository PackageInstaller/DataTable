using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigCollectionDamageValue2 : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(14416879831984945516uL, 18309451160543606410uL);

	public int id => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int damageRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int dropRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigCollectionDamageValue2 a, ConfigCollectionDamageValue2 b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCollectionDamageValue2 a, ConfigCollectionDamageValue2 b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCollectionDamageValue2? a, ConfigCollectionDamageValue2? b)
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

	public static bool operator !=(ConfigCollectionDamageValue2? a, ConfigCollectionDamageValue2? b)
	{
		return !(a == b);
	}
}
