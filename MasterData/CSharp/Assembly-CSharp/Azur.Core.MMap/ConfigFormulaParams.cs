using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigFormulaParams : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(373970596816869451uL, 5437047760133835705uL);

	public ConfigArray<int> formulaParamValues => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 0);

	public int function_2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int function_1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigFormulaParams a, ConfigFormulaParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFormulaParams a, ConfigFormulaParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFormulaParams? a, ConfigFormulaParams? b)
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

	public static bool operator !=(ConfigFormulaParams? a, ConfigFormulaParams? b)
	{
		return !(a == b);
	}
}
