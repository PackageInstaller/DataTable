using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigChangePropertyInfo : IAzurConfig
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

	public int bodySize => 45;

	public Hash128Key fingerprint => new Hash128Key(2045876907897336010uL, 10265545618174460220uL);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 0);

	public ConfigArray<int> propertyTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public EBattlePropertyType attributeID => (EBattlePropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public TChangePropertyElementParams.EChangeType changeType => (TChangePropertyElementParams.EChangeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public ChangePropertyConditionData.ECheckType checkType => (ChangePropertyConditionData.ECheckType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public EElementCountChangedEvent frequencyType => (EElementCountChangedEvent)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public TChangePropertyElementParams.EPlayerProperty playerProperty => (TChangePropertyElementParams.EPlayerProperty)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public EPropertyCalculateType calculateType => (EPropertyCalculateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public ESpecialPropertyType specialPropertyType => (ESpecialPropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frequency => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int functionId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public bool foldout => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public static bool operator ==(ConfigChangePropertyInfo a, ConfigChangePropertyInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigChangePropertyInfo a, ConfigChangePropertyInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigChangePropertyInfo? a, ConfigChangePropertyInfo? b)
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

	public static bool operator !=(ConfigChangePropertyInfo? a, ConfigChangePropertyInfo? b)
	{
		return !(a == b);
	}
}
