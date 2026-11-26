using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigChangePropertyConditionData : IAzurConfig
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

	public int bodySize => 49;

	public Hash128Key fingerprint => new Hash128Key(11118333843758669718uL, 13850440687029258465uL);

	public long targetEntityTypeFilter => AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public ChangePropertyConditionData.ConditionType conditionType => (ChangePropertyConditionData.ConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public EElementTag elementTag => (EElementTag)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public EEntityElementalType entityElementalType => (EEntityElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public ESkillTagType skillTag => (ESkillTagType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public ChangePropertyConditionData.ETargetType targetType => (ChangePropertyConditionData.ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public ChangePropertyConditionData.SubConditionType_Element subConditionType_Element => (ChangePropertyConditionData.SubConditionType_Element)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int maxChangeCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int elementId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int targetMonsterTypeMask => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public bool targetEntityTypeFilterFolder => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public static bool operator ==(ConfigChangePropertyConditionData a, ConfigChangePropertyConditionData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigChangePropertyConditionData a, ConfigChangePropertyConditionData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigChangePropertyConditionData? a, ConfigChangePropertyConditionData? b)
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

	public static bool operator !=(ConfigChangePropertyConditionData? a, ConfigChangePropertyConditionData? b)
	{
		return !(a == b);
	}
}
