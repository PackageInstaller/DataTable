using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAccumulatedConsumeCondition : IAzurConfig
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

	public int bodySize => 16;

	public Hash128Key fingerprint => new Hash128Key(8711701813968287971uL, 242950220177778609uL);

	public int conditionParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int conditionParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int conditionParam3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int conditionParam4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigAccumulatedConsumeCondition a, ConfigAccumulatedConsumeCondition b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAccumulatedConsumeCondition a, ConfigAccumulatedConsumeCondition b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAccumulatedConsumeCondition? a, ConfigAccumulatedConsumeCondition? b)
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

	public static bool operator !=(ConfigAccumulatedConsumeCondition? a, ConfigAccumulatedConsumeCondition? b)
	{
		return !(a == b);
	}
}
