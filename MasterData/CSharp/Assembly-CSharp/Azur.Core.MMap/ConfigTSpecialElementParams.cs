using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTSpecialElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 230;

	public Hash128Key fingerprint => new Hash128Key(18018884400693200197uL, 18016877822075219639uL);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string groupGuid => groupGuidVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string elementIndex => elementIndexVS.value;

	public VString strParam1VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string strParam1 => strParam1VS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string describe => describeVS.value;

	public VString strParam2VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 32);

	public string strParam2 => strParam2VS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 36);

	public string elementName => elementNameVS.value;

	public VString strParam3VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string strParam3 => strParam3VS.value;

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 44);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 48);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 56);

	public ConfigArray<UObjectId> triggerElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 60);

	public ConfigArray<UObjectId> elementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 64);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 76);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 80)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementCountChangedEvent frequencyType => (EElementCountChangedEvent)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public EResonanceCompareType resonanceCompareType => (EResonanceCompareType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EResonanceRecordType resonanceRecordType => (EResonanceRecordType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public ESkillTagType checkSkillTag => (ESkillTagType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public ESpecialElementType specialElementType => (ESpecialElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int selectResonance => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int frequencyCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int intParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int intParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int intParam3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int intParam4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int intParam5 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int intParam6 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int intParam7 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int intParam8 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int otherResonance => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int intParam9 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int lockHpPercent => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int lockHpFullPercent => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int lockBreakPercent => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int spPercent => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int compareNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 224);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 225);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 226);

	public bool canBreak => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 227);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 228);

	public bool boolParam1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 229);

	public static bool operator ==(ConfigTSpecialElementParams a, ConfigTSpecialElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTSpecialElementParams a, ConfigTSpecialElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTSpecialElementParams? a, ConfigTSpecialElementParams? b)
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

	public static bool operator !=(ConfigTSpecialElementParams? a, ConfigTSpecialElementParams? b)
	{
		return !(a == b);
	}
}
