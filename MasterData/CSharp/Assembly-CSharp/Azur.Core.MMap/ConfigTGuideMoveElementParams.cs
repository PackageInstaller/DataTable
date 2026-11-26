using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTGuideMoveElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 152;

	public Hash128Key fingerprint => new Hash128Key(11319157534607731635uL, 6453990277585582126uL);

	public Vector3 endPos => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 12);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 20);

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 28);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 32);

	public string groupGuid => groupGuidVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 36);

	public string describe => describeVS.value;

	public VString stateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string stateName => stateNameVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 44);

	public string elementName => elementNameVS.value;

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 48);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 56);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 64);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 68);

	public ConfigArray<UObjectId> injectElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 72);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 76)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public GuideMoveType guideMoveType => (GuideMoveType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public float gravity => AzurConfigReadHelper.ReadSingle(_pointerOffset, 136);

	public float landHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 140);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 144);

	public bool isPlayAnim => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 145);

	public bool allowMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 146);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 147);

	public bool isCanSelected => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 148);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 149);

	public bool allowUseSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 150);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 151);

	public static bool operator ==(ConfigTGuideMoveElementParams a, ConfigTGuideMoveElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTGuideMoveElementParams a, ConfigTGuideMoveElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTGuideMoveElementParams? a, ConfigTGuideMoveElementParams? b)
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

	public static bool operator !=(ConfigTGuideMoveElementParams? a, ConfigTGuideMoveElementParams? b)
	{
		return !(a == b);
	}
}
