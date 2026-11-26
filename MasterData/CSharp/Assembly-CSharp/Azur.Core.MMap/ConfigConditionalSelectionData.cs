using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigConditionalSelectionData : IAzurConfig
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

	public int bodySize => 16;

	public Hash128Key fingerprint => new Hash128Key(14975451337889481034uL, 12562734250347446541uL);

	public ConfigArray<ConfigTriggerElementCondition> triggerConditionList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementCondition>(_pointerOffset, 0);

	public ConfigArray<ConfigConditionalSelectionEffect> triggerEffectList => AzurConfigReadHelper.ReadArray<ConfigConditionalSelectionEffect>(_pointerOffset, 4);

	public EElementTriggerConditionType conditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int selectionParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigConditionalSelectionData a, ConfigConditionalSelectionData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigConditionalSelectionData a, ConfigConditionalSelectionData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigConditionalSelectionData? a, ConfigConditionalSelectionData? b)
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

	public static bool operator !=(ConfigConditionalSelectionData? a, ConfigConditionalSelectionData? b)
	{
		return !(a == b);
	}
}
