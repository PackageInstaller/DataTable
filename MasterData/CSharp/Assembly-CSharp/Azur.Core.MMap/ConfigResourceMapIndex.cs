using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigResourceMapIndex : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(10846413507854919920uL, 17047567998739117523uL);

	public ConfigArray<int> IndexList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 0);

	public RuntimeResourceType Type => (RuntimeResourceType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigResourceMapIndex a, ConfigResourceMapIndex b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigResourceMapIndex a, ConfigResourceMapIndex b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigResourceMapIndex? a, ConfigResourceMapIndex? b)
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

	public static bool operator !=(ConfigResourceMapIndex? a, ConfigResourceMapIndex? b)
	{
		return !(a == b);
	}
}
