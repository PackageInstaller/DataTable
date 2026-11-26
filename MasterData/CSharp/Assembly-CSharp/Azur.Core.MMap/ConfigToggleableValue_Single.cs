using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigToggleableValue_Single : IAzurConfig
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

	public int bodySize => 13;

	public Hash128Key fingerprint => new Hash128Key(12448675202229277179uL, 15293628781710236966uL);

	public VString labelNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string labelName => labelNameVS.value;

	public VString paramNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string paramName => paramNameVS.value;

	public float value => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public bool toggled => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 12);

	public static bool operator ==(ConfigToggleableValue_Single a, ConfigToggleableValue_Single b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigToggleableValue_Single a, ConfigToggleableValue_Single b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigToggleableValue_Single? a, ConfigToggleableValue_Single? b)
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

	public static bool operator !=(ConfigToggleableValue_Single? a, ConfigToggleableValue_Single? b)
	{
		return !(a == b);
	}
}
