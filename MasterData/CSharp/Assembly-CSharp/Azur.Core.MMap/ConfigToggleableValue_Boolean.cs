using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigToggleableValue_Boolean : IAzurConfig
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

	public int bodySize => 10;

	public Hash128Key fingerprint => new Hash128Key(6867949364774389395uL, 13365384512899846185uL);

	public VString labelNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string labelName => labelNameVS.value;

	public VString paramNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string paramName => paramNameVS.value;

	public bool toggled => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 8);

	public bool value => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 9);

	public static bool operator ==(ConfigToggleableValue_Boolean a, ConfigToggleableValue_Boolean b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigToggleableValue_Boolean a, ConfigToggleableValue_Boolean b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigToggleableValue_Boolean? a, ConfigToggleableValue_Boolean? b)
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

	public static bool operator !=(ConfigToggleableValue_Boolean? a, ConfigToggleableValue_Boolean? b)
	{
		return !(a == b);
	}
}
