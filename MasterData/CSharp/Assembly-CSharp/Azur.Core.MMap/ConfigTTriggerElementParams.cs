using Azur.Core.Collection;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTTriggerElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 226;

	public Hash128Key fingerprint => new Hash128Key(5186921865050305887uL, 10923920399063156021uL);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string groupGuid => groupGuidVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string describe => describeVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string elementIndex => elementIndexVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string elementName => elementNameVS.value;

	public ConfigArray<ConfigTriggerElementEffect> triggerEffectList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementEffect>(_pointerOffset, 32);

	public ConfigArray<ConfigTriggerElementCondition> finishTriggerConditionList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementCondition>(_pointerOffset, 36);

	public ConfigArray<ConfigTriggerElementCondition> zeroTriggerConditionList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementCondition>(_pointerOffset, 40);

	public ConfigArray<ConfigTriggerElementCondition> triggerConditionList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementCondition>(_pointerOffset, 44);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 48);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ConfigArray<ConfigTriggerElementEffect> zeroEffectList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementEffect>(_pointerOffset, 56);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 60);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 64);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 72);

	public ConfigArray<ConfigTriggerElementEffect> finishEffectList => AzurConfigReadHelper.ReadArray<ConfigTriggerElementEffect>(_pointerOffset, 76);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 80)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EElementTriggerConditionType triggerConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public EElementTriggerConditionType zeroTriggerConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public EElementTriggerConditionType finishTriggerConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public EElementTriggerTargetType triggerTargetType => (EElementTriggerTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public EElementTriggerTargetType zeroTriggerTargetType => (EElementTriggerTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EElementTriggerTargetType finishTriggerTargetType => (EElementTriggerTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public EElementTriggerType triggerType => (EElementTriggerType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public EStackElementTriggerType stackTriggerType => (EStackElementTriggerType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int triggerFrequency => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int triggerParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int triggerParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int triggerTargetParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int triggerTargetParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int zeroTriggerTargetParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int triggerIntervalTimes => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int zeroTriggerTargetParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int finishTriggerTargetParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int triggerInv => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int triggerCounter => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int sustainElement => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int finishTriggerTargetParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 220);

	public bool timeExeFirstFrame => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 221);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 222);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 223);

	public bool deleteChildElement => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 224);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 225);

	public static bool operator ==(ConfigTTriggerElementParams a, ConfigTTriggerElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTTriggerElementParams a, ConfigTTriggerElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTTriggerElementParams? a, ConfigTTriggerElementParams? b)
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

	public static bool operator !=(ConfigTTriggerElementParams? a, ConfigTTriggerElementParams? b)
	{
		return !(a == b);
	}
}
