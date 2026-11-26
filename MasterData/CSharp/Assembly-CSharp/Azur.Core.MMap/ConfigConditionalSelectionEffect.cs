using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigConditionalSelectionEffect : IAzurConfig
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

	public int bodySize => 12;

	public Hash128Key fingerprint => new Hash128Key(15524876235040492072uL, 15937064063318569740uL);

	public UObjectId targetElementUID => AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 0);

	public ConfigObject targetElement => AzurConfigReadHelper.GetConfigObject(AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 0));

	public static bool operator ==(ConfigConditionalSelectionEffect a, ConfigConditionalSelectionEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigConditionalSelectionEffect a, ConfigConditionalSelectionEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigConditionalSelectionEffect? a, ConfigConditionalSelectionEffect? b)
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

	public static bool operator !=(ConfigConditionalSelectionEffect? a, ConfigConditionalSelectionEffect? b)
	{
		return !(a == b);
	}
}
