using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigPreloadHenShinInfo : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(11980413878589448381uL, 10050372767255933113uL);

	public ConfigArray<VString> stateNames => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 0);

	public int enemyId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigPreloadHenShinInfo a, ConfigPreloadHenShinInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPreloadHenShinInfo a, ConfigPreloadHenShinInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPreloadHenShinInfo? a, ConfigPreloadHenShinInfo? b)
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

	public static bool operator !=(ConfigPreloadHenShinInfo? a, ConfigPreloadHenShinInfo? b)
	{
		return !(a == b);
	}
}
