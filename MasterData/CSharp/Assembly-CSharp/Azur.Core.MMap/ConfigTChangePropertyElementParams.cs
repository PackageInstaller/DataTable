using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTChangePropertyElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 161;

	public Hash128Key fingerprint => new Hash128Key(12641360176538853597uL, 16577756812327666220uL);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string groupGuid => groupGuidVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string describe => describeVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string elementName => elementNameVS.value;

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 36);

	public ConfigArray<ConfigChangePeopertyConditionArrayData> changePeopertyConditionArrayDatas => AzurConfigReadHelper.ReadArray<ConfigChangePeopertyConditionArrayData>(_pointerOffset, 40);

	public ConfigArray<int> defaultPropertyTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 44);

	public ConfigArray<ConfigChangePropertyConditionData> defaultConditions => AzurConfigReadHelper.ReadArray<ConfigChangePropertyConditionData>(_pointerOffset, 48);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 52);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 56);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 64);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 68)
	};

	public EBattlePropertyType attributeID => (EBattlePropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public TChangePropertyElementParams.EChangeType changeType => (TChangePropertyElementParams.EChangeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public ChangePropertyConditionData.ECheckType checkType => (ChangePropertyConditionData.ECheckType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementCountChangedEvent frequencyType => (EElementCountChangedEvent)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public TChangePropertyElementParams.EPlayerProperty playerProperty => (TChangePropertyElementParams.EPlayerProperty)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EPropertyCalculateType calculateType => (EPropertyCalculateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public ESpecialPropertyType specialPropertyType => (ESpecialPropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int frequency => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 156);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 157);

	public bool activeInBigWorld => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 158);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 159);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 160);

	public static bool operator ==(ConfigTChangePropertyElementParams a, ConfigTChangePropertyElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTChangePropertyElementParams a, ConfigTChangePropertyElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTChangePropertyElementParams? a, ConfigTChangePropertyElementParams? b)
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

	public static bool operator !=(ConfigTChangePropertyElementParams? a, ConfigTChangePropertyElementParams? b)
	{
		return !(a == b);
	}
}
