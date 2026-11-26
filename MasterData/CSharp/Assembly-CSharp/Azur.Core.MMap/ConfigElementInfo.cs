using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigElementInfo : IAzurConfig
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

	public int bodySize => 4;

	public Hash128Key fingerprint => new Hash128Key(2823240670305832958uL, 11507149501543341758uL);

	public int elementId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public static bool operator ==(ConfigElementInfo a, ConfigElementInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigElementInfo a, ConfigElementInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigElementInfo? a, ConfigElementInfo? b)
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

	public static bool operator !=(ConfigElementInfo? a, ConfigElementInfo? b)
	{
		return !(a == b);
	}
}
