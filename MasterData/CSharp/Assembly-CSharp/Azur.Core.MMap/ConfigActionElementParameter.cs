using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionElementParameter : IAzurConfig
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

	public int bodySize => 5;

	public Hash128Key fingerprint => new Hash128Key(7755798309774599948uL, 13540214683061882148uL);

	public ConfigArray<ConfigElementInfo> elementInfos => AzurConfigReadHelper.ReadArray<ConfigElementInfo>(_pointerOffset, 0);

	public bool useSelfSource => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 4);

	public static bool operator ==(ConfigActionElementParameter a, ConfigActionElementParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionElementParameter a, ConfigActionElementParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionElementParameter? a, ConfigActionElementParameter? b)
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

	public static bool operator !=(ConfigActionElementParameter? a, ConfigActionElementParameter? b)
	{
		return !(a == b);
	}
}
