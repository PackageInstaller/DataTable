using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class TakeDamageReq : ManagedContainerElement
{
	public FTakeDamageReq TakeDamageReqStruct;

	public VersionList<int> DamageTags = new VersionList<int>();

	public override int SerializedId => 340037800;

	public static TakeDamageReq CreatePointReq(ApplyPointDamageInfo pointDamageInfo, float optionalDamageAmount = 0f)
	{
		TakeDamageReq takeDamageReq = new TakeDamageReq();
		takeDamageReq.TakeDamageReqStruct.DamageModeType = EDamageModeType.Point;
		takeDamageReq.TakeDamageReqStruct.DamageToEntityId = pointDamageInfo.TargetEntityID;
		takeDamageReq.TakeDamageReqStruct.DamageFromEntityId = pointDamageInfo.CasterEntityID;
		takeDamageReq.TakeDamageReqStruct.HitPos = pointDamageInfo.HitPos;
		takeDamageReq.TakeDamageReqStruct.SourcePos = pointDamageInfo.SourcePos;
		takeDamageReq.TakeDamageReqStruct.HitNormal = pointDamageInfo.HitNormal;
		takeDamageReq.TakeDamageReqStruct.HitSourcePos = pointDamageInfo.HitSourcePos;
		takeDamageReq.TakeDamageReqStruct.DamageHp = ((optionalDamageAmount <= 0f) ? ((float)pointDamageInfo.DamageNum) : optionalDamageAmount);
		takeDamageReq.TakeDamageReqStruct.WeaponID = pointDamageInfo.WeaponEntityId;
		takeDamageReq.TakeDamageReqStruct.HitTypeMask = pointDamageInfo.HitTypeMask;
		takeDamageReq.TakeDamageReqStruct.HitBodyPartID = pointDamageInfo.HitBodyPartID;
		takeDamageReq.TakeDamageReqStruct.DamageWay = pointDamageInfo.DamageWay;
		takeDamageReq.TakeDamageReqStruct.DamageWayEntityId = pointDamageInfo.DamageWayEntityId;
		takeDamageReq.TakeDamageReqStruct.DamageWayConfigId = pointDamageInfo.DamageWayConfigId;
		takeDamageReq.TakeDamageReqStruct.CasterCamp = pointDamageInfo.CasterCamp;
		takeDamageReq.TakeDamageReqStruct.FireTokenIndex = pointDamageInfo.FireTokenIndex;
		takeDamageReq.TakeDamageReqStruct.DamageStartPosition = pointDamageInfo.DamageStartPosition;
		takeDamageReq.TakeDamageReqStruct.HitGroup = pointDamageInfo.HitGroup;
		takeDamageReq.TakeDamageReqStruct.DamageInfoMaskValue = pointDamageInfo.DamageInfoMaskValue;
		takeDamageReq.TakeDamageReqStruct.DistanceAttenuationCoeff = pointDamageInfo.DistanceAttenuationCoeff;
		takeDamageReq.TakeDamageReqStruct.BulletId = pointDamageInfo.BulletId;
		takeDamageReq.TakeDamageReqStruct.BDSource = pointDamageInfo.BDSource;
		takeDamageReq.TakeDamageReqStruct.MultiOverheat = pointDamageInfo.WeaponOverheatMulti;
		takeDamageReq.TakeDamageReqStruct.MultiCharge = pointDamageInfo.WeaponChargeMulti;
		takeDamageReq.TakeDamageReqStruct.MultiEnergy = pointDamageInfo.WeaponEnergyMulti;
		takeDamageReq.TakeDamageReqStruct.WeaponInitDamage = pointDamageInfo.WeaponInitDamage;
		CopyDamageTags(pointDamageInfo.DamageTags, takeDamageReq.DamageTags);
		return takeDamageReq;
	}

	public static TakeDamageReq CreateRadialReq(ApplyRadialDamageInfo radialDamageInfo)
	{
		TakeDamageReq takeDamageReq = new TakeDamageReq();
		takeDamageReq.TakeDamageReqStruct.DamageModeType = EDamageModeType.Radial;
		takeDamageReq.TakeDamageReqStruct.DamageToEntityId = radialDamageInfo.TargetEntityID;
		takeDamageReq.TakeDamageReqStruct.DamageFromEntityId = radialDamageInfo.CasterEntityID;
		takeDamageReq.TakeDamageReqStruct.DamageHp = radialDamageInfo.DamageNum;
		takeDamageReq.TakeDamageReqStruct.HitPos = radialDamageInfo.HitPos;
		takeDamageReq.TakeDamageReqStruct.SourcePos = radialDamageInfo.RadialCenterPoint;
		takeDamageReq.TakeDamageReqStruct.DamageWay = radialDamageInfo.DamageWay;
		takeDamageReq.TakeDamageReqStruct.DamageWayEntityId = radialDamageInfo.DamageWayEntityId;
		takeDamageReq.TakeDamageReqStruct.DamageWayConfigId = radialDamageInfo.DamageWayConfigId;
		takeDamageReq.TakeDamageReqStruct.CasterCamp = radialDamageInfo.CasterCamp;
		takeDamageReq.TakeDamageReqStruct.FireTokenIndex = radialDamageInfo.FireTokenIndex;
		takeDamageReq.TakeDamageReqStruct.DamageStartPosition = radialDamageInfo.DamageStartPosition;
		takeDamageReq.TakeDamageReqStruct.DamageInfoMaskValue = radialDamageInfo.DamageInfoMaskValue;
		takeDamageReq.TakeDamageReqStruct.DistanceAttenuationCoeff = radialDamageInfo.DistanceAttenuationCoeff;
		takeDamageReq.TakeDamageReqStruct.BulletId = radialDamageInfo.BulletId;
		takeDamageReq.TakeDamageReqStruct.BDSource = radialDamageInfo.BDSource;
		takeDamageReq.TakeDamageReqStruct.MultiOverheat = radialDamageInfo.WeaponOverheatMulti;
		takeDamageReq.TakeDamageReqStruct.MultiCharge = radialDamageInfo.WeaponChargeMulti;
		takeDamageReq.TakeDamageReqStruct.MultiEnergy = radialDamageInfo.WeaponEnergyMulti;
		takeDamageReq.TakeDamageReqStruct.WeaponInitDamage = radialDamageInfo.WeaponInitDamage;
		CopyDamageTags(radialDamageInfo.DamageTags, takeDamageReq.DamageTags);
		return takeDamageReq;
	}

	public override void Reset()
	{
		DamageTags.Clear();
		TakeDamageReqStruct = default;
	}

	private static void CopyDamageTags(List<int>? source, VersionList<int> to)
	{
		if (source != null)
		{
			to.Clear();
			for (int i = 0; i < source.Count; i++)
			{
				to.Add(source[i]);
			}
		}
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(TakeDamageReqStruct);
		stream.AddValueVersionList(DamageTags);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		TakeDamageReqStruct = stream.ReadValueType<FTakeDamageReq>();
		stream.ReadValueVersionList(DamageTags);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		TakeDamageReq takeDamageReq = (TakeDamageReq)obj;
		if (TakeDamageReqStruct.ValueEquals(takeDamageReq.TakeDamageReqStruct))
		{
			return DamageTags.Version == takeDamageReq.DamageTags.Version;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(TakeDamageReqStruct, DamageTags));
	}
}
