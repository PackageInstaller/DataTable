using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTDamageElementParams : IAzurConfig, IConfigTDamageElementParams, IConfigTElementParams, IDamageElementParams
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

	public int bodySize => 297;

	public Hash128Key fingerprint => new Hash128Key(17565041155607936067uL, 16791063193982355581uL);

	public Vector3 groundCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 airCurveRatio => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public MyFloat amp => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 24);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 32);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 40);

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string groupGuid => groupGuidVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string elementName => elementNameVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string elementIndex => elementIndexVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string describe => describeVS.value;

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 64);

	public ConfigArray<ConfigCollectionDamageValue2> collectionDamageConfigs2 => AzurConfigReadHelper.ReadArray<ConfigCollectionDamageValue2>(_pointerOffset, 68);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 76);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 80);

	public ConfigArray<ConfigCollectionDamageValue1> collectionDamageConfigs1 => AzurConfigReadHelper.ReadArray<ConfigCollectionDamageValue1>(_pointerOffset, 84);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 88);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 92);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 96)
	};

	public ConfigTKnockBackParams knockBackParams => new ConfigTKnockBackParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 100)
	};

	public TDamageElementParams.DamageMinimunValueType damageMinimunValueType => (TDamageElementParams.DamageMinimunValueType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public EDamageElementalType damageElementalType => (EDamageElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public TDamageElementParams.EDamageRotateType rotateType => (TDamageElementParams.EDamageRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public TDamageElementParams.EDamageSourceType damageSourceType => (TDamageElementParams.EDamageSourceType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public EDamageType damageType => (EDamageType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public TDamageElementParams.EEntityRotateType entityRotateType => (TDamageElementParams.EEntityRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public TDamageElementParams.HitType hitType => (TDamageElementParams.HitType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public HeroReboundBehaviorData.ReboundType reboundType => (HeroReboundBehaviorData.ReboundType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int magicPenetration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int burstId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int magicRatio => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int armerPenetration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int rotateOffset => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int healUp => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int elementCalFactor => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int knockBackId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int leech => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int physicalRatio => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int weakBreakDamageRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int function_3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public int fxRandomID => AzurConfigReadHelper.ReadInt32(_pointerOffset, 224);

	public int recoverSP => AzurConfigReadHelper.ReadInt32(_pointerOffset, 228);

	public int petRecoverSP => AzurConfigReadHelper.ReadInt32(_pointerOffset, 232);

	public int recoverInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 236);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 240);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 244);

	public int interruptPriority => AzurConfigReadHelper.ReadInt32(_pointerOffset, 248);

	public int knockBackForce => AzurConfigReadHelper.ReadInt32(_pointerOffset, 252);

	public int rebound => AzurConfigReadHelper.ReadInt32(_pointerOffset, 256);

	public float minimunHpValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 260);

	public float limitHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 264);

	public float limitFallSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 268);

	public float displacementRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 272);

	public float damageEffectHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 276);

	public bool ignoreDamageEvent => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 280);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 281);

	public bool setAttackerToSelf => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 282);

	public bool mercy => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 283);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 284);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 285);

	public bool useCountermeasures => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 286);

	public bool collectionDamage => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 287);

	public bool disableFlash => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 288);

	public bool disableBoneShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 289);

	public bool useShake => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 290);

	public bool useOneBreak => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 291);

	public bool isModifyKnockBackConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 292);

	public bool useConfigHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 293);

	public bool hitIgnoreTimeScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 294);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 295);

	public bool isLimitHeight => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 296);

	public int GetRealFunctionId()
	{
		return baseIntParams[1];
	}

	public static bool operator ==(ConfigTDamageElementParams a, ConfigTDamageElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTDamageElementParams a, ConfigTDamageElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTDamageElementParams? a, ConfigTDamageElementParams? b)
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

	public static bool operator !=(ConfigTDamageElementParams? a, ConfigTDamageElementParams? b)
	{
		return !(a == b);
	}
}
