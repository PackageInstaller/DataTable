using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigChangePeopertyConditionArrayData : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(7124227928339211776uL, 18339378992837325111uL);

	public ConfigArray<ConfigChangePropertyConditionData> conditions => AzurConfigReadHelper.ReadArray<ConfigChangePropertyConditionData>(_pointerOffset, 0);

	public ConfigChangePropertyInfo changeProperty => new ConfigChangePropertyInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 4)
	};

	public ConditionOperate conditionOperate => (ConditionOperate)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigChangePeopertyConditionArrayData a, ConfigChangePeopertyConditionArrayData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigChangePeopertyConditionArrayData a, ConfigChangePeopertyConditionArrayData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigChangePeopertyConditionArrayData? a, ConfigChangePeopertyConditionArrayData? b)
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

	public static bool operator !=(ConfigChangePeopertyConditionArrayData? a, ConfigChangePeopertyConditionArrayData? b)
	{
		return !(a == b);
	}
}
