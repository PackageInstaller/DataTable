using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigFloatValueInfo : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(11520707710747564042uL, 17810858940352008587uL);

	public float minDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 0);

	public float maxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 4);

	public static bool operator ==(ConfigFloatValueInfo a, ConfigFloatValueInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFloatValueInfo a, ConfigFloatValueInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFloatValueInfo? a, ConfigFloatValueInfo? b)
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

	public static bool operator !=(ConfigFloatValueInfo? a, ConfigFloatValueInfo? b)
	{
		return !(a == b);
	}
}
