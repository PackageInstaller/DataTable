using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigElementCollection : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(13697781450839772427uL, 4778577881057108363uL);

	public ConfigArray<UObjectId> elements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 0);

	public static bool operator ==(ConfigElementCollection a, ConfigElementCollection b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigElementCollection a, ConfigElementCollection b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigElementCollection? a, ConfigElementCollection? b)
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

	public static bool operator !=(ConfigElementCollection? a, ConfigElementCollection? b)
	{
		return !(a == b);
	}
}
