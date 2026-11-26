using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTConsumePackElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 178;

	public Hash128Key fingerprint => new Hash128Key(4999360808483592589uL, 284832908494448568uL);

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

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 36);

	public ConfigArray<int> injectElementList_2 => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 40);

	public ConfigArray<int> injectElementList_1 => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 44);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 48);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 52);

	public ConfigArray<UObjectId> injectElementDataList_1 => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 56);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public ConfigArray<ConfigelementConsumeEffects> injectElementDataEffects => AzurConfigReadHelper.ReadArray<ConfigelementConsumeEffects>(_pointerOffset, 64);

	public ConfigArray<int> elementArr => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 72);

	public ConfigArray<UObjectId> injectElementDataList_2 => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 76);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 80)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int skillId_1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int consumeMode => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int checkTarget => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int executeTarget => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int consumeLayerNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int consumeLayerMaxNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int skillIndex_1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int judgmentType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int skillIndex_2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int skillId_2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 172);

	public bool canConsume => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 173);

	public bool consume => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 174);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 175);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 176);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 177);

	public static bool operator ==(ConfigTConsumePackElementParams a, ConfigTConsumePackElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTConsumePackElementParams a, ConfigTConsumePackElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTConsumePackElementParams? a, ConfigTConsumePackElementParams? b)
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

	public static bool operator !=(ConfigTConsumePackElementParams? a, ConfigTConsumePackElementParams? b)
	{
		return !(a == b);
	}
}
