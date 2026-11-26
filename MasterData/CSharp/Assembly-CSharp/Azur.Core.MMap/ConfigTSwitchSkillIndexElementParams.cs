using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTSwitchSkillIndexElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 140;

	public Hash128Key fingerprint => new Hash128Key(8299138722106505137uL, 2171417739672779688uL);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string groupGuid => groupGuidVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string elementName => elementNameVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string describe => describeVS.value;

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 36);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 40);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 44);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 48);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 56)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public ESkillSlotType skillSlot => (ESkillSlotType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int customSkillCDOnFree => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int customSkillCDOnExecute => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int subSkillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int skillID => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 132);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 133);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 134);

	public bool useCustomSkillCDOnFree => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 135);

	public bool setSkillCDOnFree => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 136);

	public bool overrideSkillCDOnExecute => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 137);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 138);

	public bool switchOriginalSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 139);

	public static bool operator ==(ConfigTSwitchSkillIndexElementParams a, ConfigTSwitchSkillIndexElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTSwitchSkillIndexElementParams a, ConfigTSwitchSkillIndexElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTSwitchSkillIndexElementParams? a, ConfigTSwitchSkillIndexElementParams? b)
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

	public static bool operator !=(ConfigTSwitchSkillIndexElementParams? a, ConfigTSwitchSkillIndexElementParams? b)
	{
		return !(a == b);
	}
}
