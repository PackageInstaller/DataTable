using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigPreloadSummonInfo : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(3986269391892124822uL, 12412655407534278766uL);

	public int unitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int summonType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigPreloadSummonInfo a, ConfigPreloadSummonInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPreloadSummonInfo a, ConfigPreloadSummonInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPreloadSummonInfo? a, ConfigPreloadSummonInfo? b)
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

	public static bool operator !=(ConfigPreloadSummonInfo? a, ConfigPreloadSummonInfo? b)
	{
		return !(a == b);
	}
}
