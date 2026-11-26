using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTDotDamageElementParams : IAzurConfig, IConfigTDamageElementParams, IConfigTElementParams, IDamageElementParams
{
	private int _pointerOffset;

	int IDamageElementParams.damageType => (int)damageType;

	int IDamageElementParams.damageElementalType => (int)damageElementalType;

	int IDamageElementParams.armerPenetration => armerPenetration;

	int IDamageElementParams.magicPenetration => magicPenetration;

	float IDamageElementParams.physicalRatio => physicalRatio;

	float IDamageElementParams.magicRatio => magicRatio;

	int IDamageElementParams.elementCalFactor => elementCalFactor;

	float IDamageElementParams.weakBreakDamageRate => weakBreakDamageRate;

	int IDamageElementParams.rebound => rebound;

	int IDamageElementParams.leech => leech;

	bool IDamageElementParams.mercy => mercy;

	int IDamageElementParams.minimunHpValue => (int)minimunHpValue;

	int IDamageElementParams.damageMinimunValueType => (int)damageMinimunValueType;

	bool IDamageElementParams.collectionDamage => collectionDamage;

	IReadOnlyList<ICollectionDamageConfig1> IDamageElementParams.collectionDamageConfigs1
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	IReadOnlyList<ICollectionDamageConfig2> IDamageElementParams.collectionDamageConfigs2
	{
		get
		{
			throw new NotImplementedException();
		}
	}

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

	public int bodySize => 330;

	public Hash128Key fingerprint => new Hash128Key(1516112155140970241uL, 18097980893705392298uL);

	public Vector3 groundCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 airCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public MyFloat amp => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 24);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 32);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 40);

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string groupGuid => groupGuidVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string elementName => elementNameVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string describe => describeVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string elementIndex => elementIndexVS.value;

	public ConfigArray<ConfigCollectionDamageValue1> collectionDamageConfigs1 => AzurConfigReadHelper.ReadArray<ConfigCollectionDamageValue1>(_pointerOffset, 64);

	public ConfigArray<ConfigCollectionDamageValue2> collectionDamageConfigs2 => AzurConfigReadHelper.ReadArray<ConfigCollectionDamageValue2>(_pointerOffset, 68);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 76);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 80);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 84);

	public ConfigArray<ConfigElementEffect> hitElementEffects => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 88);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 92);

	public ConfigArray<int> endDamageFunctionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 96);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 100);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 104)
	};

	public ConfigTKnockBackParams knockBackParams => new ConfigTKnockBackParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 108)
	};

	public TDamageElementParams.DamageMinimunValueType damageMinimunValueType => (TDamageElementParams.DamageMinimunValueType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public EDamageElementalType damageElementalType => (EDamageElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public TDamageElementParams.EDamageRotateType rotateType => (TDamageElementParams.EDamageRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public TDamageElementParams.EDamageSourceType damageSourceType => (TDamageElementParams.EDamageSourceType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public EDamageType damageType => (EDamageType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public TDotDamageElementParams.EDotTimeType dotTimeType => (TDotDamageElementParams.EDotTimeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public TDotDamageElementParams.EDotType dotType => (TDotDamageElementParams.EDotType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public TDamageElementParams.EEntityRotateType entityRotateType => (TDamageElementParams.EEntityRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public TDamageElementParams.HitType hitType => (TDamageElementParams.HitType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public HeroReboundBehaviorData.ReboundType reboundType => (HeroReboundBehaviorData.ReboundType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int knockBackId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int knockBackForce => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int elementCalFactor => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int rebound => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int leech => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int armerPenetration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int healUp => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int burstId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int weakBreakDamageRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public int endDamageFunctionId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 224);

	public int executeCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 228);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 232);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 236);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 240);

	public int magicPenetration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 244);

	public int physicalRatio => AzurConfigReadHelper.ReadInt32(_pointerOffset, 248);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 252);

	public int petRecoverSP => AzurConfigReadHelper.ReadInt32(_pointerOffset, 256);

	public int interruptPriority => AzurConfigReadHelper.ReadInt32(_pointerOffset, 260);

	public int fxRandomID => AzurConfigReadHelper.ReadInt32(_pointerOffset, 264);

	public int recoverSP => AzurConfigReadHelper.ReadInt32(_pointerOffset, 268);

	public int rotateOffset => AzurConfigReadHelper.ReadInt32(_pointerOffset, 272);

	public int recoverInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 276);

	public int function_3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 280);

	public int magicRatio => AzurConfigReadHelper.ReadInt32(_pointerOffset, 284);

	public float limitHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 288);

	public float damageEffectHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 292);

	public float limitFallSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 296);

	public float minimunHpValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 300);

	public float displacementRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 304);

	public uint timeInterval => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 308);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 312);

	public bool disableBoneShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 313);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 314);

	public bool useShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 315);

	public bool useOneBreak => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 316);

	public bool useCountermeasures => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 317);

	public bool hitIgnoreTimeScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 318);

	public bool startExecute => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 319);

	public bool useConfigHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 320);

	public bool ignoreDamageEvent => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 321);

	public bool isLimitHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 322);

	public bool mercy => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 323);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 324);

	public bool disableFlash => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 325);

	public bool isModifyKnockBackConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 326);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 327);

	public bool setAttackerToSelf => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 328);

	public bool collectionDamage => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 329);

	public int GetRealFunctionId()
	{
		return baseIntParams[1];
	}

	public static bool operator ==(ConfigTDotDamageElementParams a, ConfigTDotDamageElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTDotDamageElementParams a, ConfigTDotDamageElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTDotDamageElementParams? a, ConfigTDotDamageElementParams? b)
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

	public static bool operator !=(ConfigTDotDamageElementParams? a, ConfigTDotDamageElementParams? b)
	{
		return !(a == b);
	}
}
