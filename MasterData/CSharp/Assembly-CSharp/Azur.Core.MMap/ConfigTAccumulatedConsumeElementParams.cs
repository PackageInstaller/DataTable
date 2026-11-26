using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTAccumulatedConsumeElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 162;

	public Hash128Key fingerprint => new Hash128Key(15310045426797355378uL, 484846733091131279uL);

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

	public ConfigArray<ConfigAccumulatedConsumeCondition> countConditionList => AzurConfigReadHelper.ReadArray<ConfigAccumulatedConsumeCondition>(_pointerOffset, 32);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 36);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 40);

	public ConfigArray<ConfigAccumulatedConsumeCondition> effectConditionList => AzurConfigReadHelper.ReadArray<ConfigAccumulatedConsumeCondition>(_pointerOffset, 44);

	public ConfigArray<ConfigConsumeElementEffect> effectList => AzurConfigReadHelper.ReadArray<ConfigConsumeElementEffect>(_pointerOffset, 48);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 52);

	public ConfigArray<TAccumulatedConsumeElementParams.EConsumeEClearType> clearTypes => AzurConfigReadHelper.ReadArray<TAccumulatedConsumeElementParams.EConsumeEClearType>(_pointerOffset, 56);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 64);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 72)
	};

	public TAccumulatedConsumeElementParams.EAccumulatedCountType countType => (TAccumulatedConsumeElementParams.EAccumulatedCountType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementTriggerConditionType countConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EElementTriggerConditionType effectConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public EElementTriggerConditionType conditionWithCount => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public EEntityElementalType recorderDamageElementalType => (EEntityElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public EEntityType allowEntityType => (EEntityType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int consumeCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 156);

	public bool isConsumeCount => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 157);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 158);

	public bool recordByElementType => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 159);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 160);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 161);

	public static bool operator ==(ConfigTAccumulatedConsumeElementParams a, ConfigTAccumulatedConsumeElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTAccumulatedConsumeElementParams a, ConfigTAccumulatedConsumeElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTAccumulatedConsumeElementParams? a, ConfigTAccumulatedConsumeElementParams? b)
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

	public static bool operator !=(ConfigTAccumulatedConsumeElementParams? a, ConfigTAccumulatedConsumeElementParams? b)
	{
		return !(a == b);
	}
}
