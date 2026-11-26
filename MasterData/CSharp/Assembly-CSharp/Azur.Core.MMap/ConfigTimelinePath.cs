using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigTimelinePath : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(7068497027210305085uL, 15088773084040525398uL);

	public VString stateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string stateName => stateNameVS.value;

	public VString timelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string timelinePath => timelinePathVS.value;

	public ConfigArray<ConfigResourceMapIndex> resourceMapIndex => AzurConfigReadHelper.ReadArray<ConfigResourceMapIndex>(_pointerOffset, 8);

	public static bool operator ==(ConfigTimelinePath a, ConfigTimelinePath b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTimelinePath a, ConfigTimelinePath b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTimelinePath? a, ConfigTimelinePath? b)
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

	public static bool operator !=(ConfigTimelinePath? a, ConfigTimelinePath? b)
	{
		return !(a == b);
	}
}
