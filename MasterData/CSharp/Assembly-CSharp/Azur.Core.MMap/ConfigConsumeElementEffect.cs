using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigConsumeElementEffect : IAzurConfig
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

	public int bodySize => 56;

	public Hash128Key fingerprint => new Hash128Key(4353185940141862368uL, 15041526249480984758uL);

	public UObjectId targetElementUID => AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 0);

	public ConfigObject targetElement => AzurConfigReadHelper.GetConfigObject(AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 0));

	public VString strParam1VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string strParam1 => strParam1VS.value;

	public ConfigArray<ESkillSlotType> canInterruptSkillSlotTypes => AzurConfigReadHelper.ReadArray<ESkillSlotType>(_pointerOffset, 16);

	public TAccumulatedConsumeElementParams.EConsumeEffectType effectType => (TAccumulatedConsumeElementParams.EConsumeEffectType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public ETriggerEffectTargetType targetType => (ETriggerEffectTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int param1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int param2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int param3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int param4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int param5 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public float fParam1 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public bool bParam1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool bParam2 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public bool bParam3 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 54);

	public bool considerInterrupt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 55);

	public static bool operator ==(ConfigConsumeElementEffect a, ConfigConsumeElementEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigConsumeElementEffect a, ConfigConsumeElementEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigConsumeElementEffect? a, ConfigConsumeElementEffect? b)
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

	public static bool operator !=(ConfigConsumeElementEffect? a, ConfigConsumeElementEffect? b)
	{
		return !(a == b);
	}
}
