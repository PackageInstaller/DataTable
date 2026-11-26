using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigElementConfigObject : IAzurConfig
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

	public int bodySize => 0;

	public Hash128Key fingerprint => new Hash128Key(2456011631030461469uL, 11481045944135888302uL);

	public static bool operator ==(ConfigElementConfigObject a, ConfigElementConfigObject b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigElementConfigObject a, ConfigElementConfigObject b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigElementConfigObject? a, ConfigElementConfigObject? b)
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

	public static bool operator !=(ConfigElementConfigObject? a, ConfigElementConfigObject? b)
	{
		return !(a == b);
	}
}
