using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTEffectElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 144;

	public Hash128Key fingerprint => new Hash128Key(14200101586844661702uL, 9380769375168869329uL);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 8);

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string describe => describeVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string elementName => elementNameVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string groupGuid => groupGuidVS.value;

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 32);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 36);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 40);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 44);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 48);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 56)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public EEffectElementType effectElementType => (EEffectElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int outPut_1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int outPut_2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int outPut_3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int outPut_4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int outPut_6 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int outPut_7 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int outPut_5 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 140);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 141);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 142);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 143);

	public static bool operator ==(ConfigTEffectElementParams a, ConfigTEffectElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTEffectElementParams a, ConfigTEffectElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTEffectElementParams? a, ConfigTEffectElementParams? b)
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

	public static bool operator !=(ConfigTEffectElementParams? a, ConfigTEffectElementParams? b)
	{
		return !(a == b);
	}
}
