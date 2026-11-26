using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTPartyStateElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 207;

	public Hash128Key fingerprint => new Hash128Key(10639015661055240806uL, 12879103350485976630uL);

	public Vector3 airCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 groundCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public MyFloat amp => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 24);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 32);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 40);

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string describe => describeVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string groupGuid => groupGuidVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string elementIndex => elementIndexVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string elementName => elementNameVS.value;

	public VString stateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 64);

	public string stateName => stateNameVS.value;

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 76);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 80);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 84);

	public ConfigArray<UObjectId> injectElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 88);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 92);

	public ConfigAnimationCurve horizontalCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 96)
	};

	public ConfigAnimationCurve forwardCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 100)
	};

	public ConfigAnimationCurve heightCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 104)
	};

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 108)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public TDamageElementParams.EDamageRotateType rotateType => (TDamageElementParams.EDamageRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public TDamageElementParams.EEntityRotateType entityRotateType => (TDamageElementParams.EEntityRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public PartyStateType partyStateType => (PartyStateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int knockBackId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int knockBackForce => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public float displacementRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 184);

	public float limitHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 188);

	public float limitFallSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 192);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 196);

	public bool allowUseSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 197);

	public bool isModifyKnockBackConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 198);

	public bool isPlayAnim => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 199);

	public bool isCanSelected => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 200);

	public bool isLimitHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 201);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 202);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 203);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 204);

	public bool allowMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 205);

	public bool disableBoneShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 206);

	public static bool operator ==(ConfigTPartyStateElementParams a, ConfigTPartyStateElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTPartyStateElementParams a, ConfigTPartyStateElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTPartyStateElementParams? a, ConfigTPartyStateElementParams? b)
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

	public static bool operator !=(ConfigTPartyStateElementParams? a, ConfigTPartyStateElementParams? b)
	{
		return !(a == b);
	}
}
