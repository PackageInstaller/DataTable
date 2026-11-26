using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionCatchBack : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(7340238913044104219uL, 2436245868505040973uL);

	public int angle => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public static bool operator ==(ConfigActionCatchBack a, ConfigActionCatchBack b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionCatchBack a, ConfigActionCatchBack b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionCatchBack? a, ConfigActionCatchBack? b)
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

	public static bool operator !=(ConfigActionCatchBack? a, ConfigActionCatchBack? b)
	{
		return !(a == b);
	}
}
