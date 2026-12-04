using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class TakeDamageNotify : ManagedContainerElement
{
	public FTakeDamageNotify takeDamageNotifyStruct;

	public VersionList<int> DamageTags = new VersionList<int>();

	public override int SerializedId => 280644351;

	public static TakeDamageNotify Create(ApplyDamageInfo applyDamageInfo)
	{
		TakeDamageNotify oneObject = CommonObjectPool.Instance().GetOneObject<TakeDamageNotify>();
		oneObject.takeDamageNotifyStruct.DamageModeType = EDamageModeType.Normal;
		oneObject.takeDamageNotifyStruct.DamageHpNet = FDamageNumNet.GetDamageNumNetStruct(applyDamageInfo.DamageNum);
		oneObject.takeDamageNotifyStruct.DamagedToEntityId = applyDamageInfo.TargetEntityID;
		oneObject.takeDamageNotifyStruct.DamagedFromEntityId = applyDamageInfo.CasterEntityID;
		oneObject.takeDamageNotifyStruct.IsKillEntity = applyDamageInfo.IsDamageKillEntity;
		oneObject.takeDamageNotifyStruct.HitTypeMask = applyDamageInfo.HitTypeMask;
		oneObject.takeDamageNotifyStruct.HitBodyPartID = applyDamageInfo.HitBodyPartID;
		oneObject.takeDamageNotifyStruct.DamageWay = applyDamageInfo.DamageWay;
		oneObject.takeDamageNotifyStruct.DamageWayEntityId = applyDamageInfo.DamageWayEntityId;
		oneObject.takeDamageNotifyStruct.CasterCamp = applyDamageInfo.CasterCamp;
		oneObject.takeDamageNotifyStruct.DamageStartPosition = applyDamageInfo.DamageStartPosition;
		oneObject.takeDamageNotifyStruct.IsCanKillEntity = applyDamageInfo.IsCanKillEntity;
		oneObject.takeDamageNotifyStruct.DamageInfoMaskValue = applyDamageInfo.DamageInfoMaskValue;
		oneObject.takeDamageNotifyStruct.DistanceAttenuationCoeff = applyDamageInfo.DistanceAttenuationCoeff;
		oneObject.takeDamageNotifyStruct.BulletId = applyDamageInfo.BulletId;
		oneObject.takeDamageNotifyStruct.BDSource = applyDamageInfo.BDSource;
		oneObject.takeDamageNotifyStruct.FireIndex = applyDamageInfo.FireIndex;
		oneObject.takeDamageNotifyStruct.FireTokenIndex = applyDamageInfo.FireTokenIndex;
		CopyDamageTags(applyDamageInfo.DamageTags, oneObject.DamageTags);
		if (applyDamageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			oneObject.takeDamageNotifyStruct.DamageModeType = EDamageModeType.Point;
			oneObject.takeDamageNotifyStruct.HitGroup = applyPointDamageInfo.HitGroup;
			oneObject.takeDamageNotifyStruct.HitSourcePos = applyPointDamageInfo.HitSourcePos;
			oneObject.takeDamageNotifyStruct.HitNormal = applyPointDamageInfo.HitNormal;
			oneObject.takeDamageNotifyStruct.HitPos = applyPointDamageInfo.HitPos;
			oneObject.takeDamageNotifyStruct.SourcePos = applyPointDamageInfo.SourcePos;
			oneObject.takeDamageNotifyStruct.HitTypeMask = applyPointDamageInfo.HitTypeMask;
			oneObject.takeDamageNotifyStruct.HitBodyPartID = applyDamageInfo.HitBodyPartID;
		}
		else if (applyDamageInfo is ApplyRadialDamageInfo applyRadialDamageInfo)
		{
			oneObject.takeDamageNotifyStruct.DamageModeType = EDamageModeType.Radial;
			oneObject.takeDamageNotifyStruct.HitPos = applyRadialDamageInfo.HitPos;
			oneObject.takeDamageNotifyStruct.SourcePos = applyRadialDamageInfo.RadialCenterPoint;
		}
		return oneObject;
	}

	public override void Reset()
	{
		DamageTags.Clear();
		takeDamageNotifyStruct = default;
	}

	private static void CopyDamageTags(List<int>? source, List<int> to)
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

	public static void ClientMerge(TakeDamageNotify src, TakeDamageNotify dst)
	{
		FTakeDamageNotify.ClientMerge(ref src.takeDamageNotifyStruct, ref dst.takeDamageNotifyStruct);
		CopyDamageTags(src.DamageTags, dst.DamageTags);
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(takeDamageNotifyStruct);
		stream.AddValueVersionList(DamageTags);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		takeDamageNotifyStruct = stream.ReadValueType<FTakeDamageNotify>();
		stream.ReadValueVersionList(DamageTags);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		TakeDamageNotify takeDamageNotify = (TakeDamageNotify)obj;
		if (takeDamageNotifyStruct.ValueEquals(takeDamageNotify.takeDamageNotifyStruct))
		{
			return DamageTags.Version == takeDamageNotify.DamageTags.Version;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(takeDamageNotifyStruct, DamageTags));
	}
}
