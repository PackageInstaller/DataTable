using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigStoryAnimAsset : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(7550048398323795248uL, 12639772798324595953uL);

	public ConfigDictionary<VString4, VString> pathDict => AzurConfigReadHelper.ReadDictionary<VString4, VString>(_pointerOffset, 0);

	public static bool operator ==(ConfigStoryAnimAsset a, ConfigStoryAnimAsset b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigStoryAnimAsset a, ConfigStoryAnimAsset b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigStoryAnimAsset? a, ConfigStoryAnimAsset? b)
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

	public static bool operator !=(ConfigStoryAnimAsset? a, ConfigStoryAnimAsset? b)
	{
		return !(a == b);
	}
}
