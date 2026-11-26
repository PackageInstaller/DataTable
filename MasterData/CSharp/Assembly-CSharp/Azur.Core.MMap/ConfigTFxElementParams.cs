using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTFxElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 405;

	public Hash128Key fingerprint => new Hash128Key(8822142299432039964uL, 6122399045188024991uL);

	public MyVector3 rotAmpParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 rotFreParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 posAmpParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 posFreParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public MyVector3 myVector3Param1 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 96);

	public Vector4 vertor4Param1 => AzurConfigReadHelper.Read<Vector4>(_pointerOffset, 120);

	public Vector3 groundCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 136);

	public Vector3 airCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 148);

	public MyFloat amp => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 160);

	public MyFloat m_dampingTime => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 168);

	public MyFloat floatParam1 => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 176);

	public MyFloat floatParam2 => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 184);

	public MyFloat floatParam3 => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 192);

	public MyFloat floatParam4 => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 200);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 208);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 216);

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 224);

	public string describe => describeVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 228);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 232);

	public string groupGuid => groupGuidVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 236);

	public string elementName => elementNameVS.value;

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 240);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 244);

	public ConfigArray<MyVector3> rotationList => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 248);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 252);

	public ConfigArray<MyVector3> offsetList => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 256);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 260);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 264);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 268);

	public ConfigArray<MyVector3> frameDataInfoList => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 272);

	public ConfigAnimationCurve heightCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 276)
	};

	public ConfigAnimationCurve forwardCurve => new ConfigAnimationCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 280)
	};

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 284)
	};

	public ConfigMyCurve curveParam1 => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 288)
	};

	public CameraShakeType shakeType => (CameraShakeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 292);

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 296);

	public TDamageElementParams.EDamageRotateType rotateType => (TDamageElementParams.EDamageRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 300);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 304);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 308);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 312);

	public TDamageElementParams.EEntityRotateType entityRotateType => (TDamageElementParams.EEntityRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 316);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 320);

	public EFxElementType fxElementType => (EFxElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 324);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 328);

	public int knockBackId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 332);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 336);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 340);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 344);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 348);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 352);

	public int intParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 356);

	public int intParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 360);

	public int intParam3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 364);

	public int intParam4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 368);

	public int knockBackForce => AzurConfigReadHelper.ReadInt32(_pointerOffset, 372);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 376);

	public int currentFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 380);

	public float limitHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 384);

	public float displacementRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 388);

	public float limitFallSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 392);

	public bool isModifyKnockBackConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 396);

	public bool isLimitHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 397);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 398);

	public bool flag => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 399);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 400);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 401);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 402);

	public bool isRandom => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 403);

	public bool disableBoneShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 404);

	public static bool operator ==(ConfigTFxElementParams a, ConfigTFxElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTFxElementParams a, ConfigTFxElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTFxElementParams? a, ConfigTFxElementParams? b)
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

	public static bool operator !=(ConfigTFxElementParams? a, ConfigTFxElementParams? b)
	{
		return !(a == b);
	}
}
