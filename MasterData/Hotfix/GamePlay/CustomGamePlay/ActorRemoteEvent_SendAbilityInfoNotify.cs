using System;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ActorRemoteEvent_SendAbilityInfoNotify : BaseActorRemoteEvent
{
	public uint targetEntityID;

	public int AbilityID;

	public EAbilityOperation AbilityOperation;

	public uint CasterEntityID;

	public int AbilityLevel;

	public float CdTimeHandle;

	public float PublicCD;

	public float CDTime;

	public float BaseCDTime;

	public int UsageCount;

	public float LastActiveTime;

	public bool IsAutonomousIgnore;

	public FAbilityActiveReasonParam AbilityActiveReasonParam;

	public FAbilityPhaseChangeInfo AbilityPhaseChangeInfo;

	public override int SerializedId => 88865113;

	public ActorRemoteEvent_SendAbilityInfoNotify()
	{
		CmdType = 19;
	}

	public override void Reset()
	{
		targetEntityID = 0u;
		AbilityID = 0;
		CasterEntityID = 0u;
		PublicCD = 0f;
		CDTime = 0f;
		UsageCount = 0;
		CdTimeHandle = 0f;
		AbilityOperation = EAbilityOperation.Add;
		AbilityActiveReasonParam = default;
		AbilityPhaseChangeInfo = default;
		IsAutonomousIgnore = false;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(targetEntityID);
		stream.AddInt(AbilityID);
		stream.AddInt((int)AbilityOperation);
		stream.AddUInt(CasterEntityID);
		stream.AddInt(AbilityLevel);
		stream.AddInt((int)math.round(CdTimeHandle * 1000f));
		stream.AddInt((int)math.round(PublicCD * 1000f));
		stream.AddInt((int)math.round(CDTime * 1000f));
		stream.AddInt((int)math.round(BaseCDTime * 1000f));
		stream.AddInt(UsageCount);
		stream.AddInt((int)math.round(LastActiveTime * 1000f));
		stream.AddBool(IsAutonomousIgnore);
		stream.AddValueType(AbilityActiveReasonParam);
		stream.AddValueType(AbilityPhaseChangeInfo);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		targetEntityID = stream.ReadUInt();
		AbilityID = stream.ReadInt();
		AbilityOperation = (EAbilityOperation)stream.ReadInt();
		CasterEntityID = stream.ReadUInt();
		AbilityLevel = stream.ReadInt();
		CdTimeHandle = (float)stream.ReadInt() / 1000f;
		PublicCD = (float)stream.ReadInt() / 1000f;
		CDTime = (float)stream.ReadInt() / 1000f;
		BaseCDTime = (float)stream.ReadInt() / 1000f;
		UsageCount = stream.ReadInt();
		LastActiveTime = (float)stream.ReadInt() / 1000f;
		IsAutonomousIgnore = stream.ReadBool();
		AbilityActiveReasonParam = stream.ReadValueType<FAbilityActiveReasonParam>();
		AbilityPhaseChangeInfo = stream.ReadValueType<FAbilityPhaseChangeInfo>();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_SendAbilityInfoNotify actorRemoteEvent_SendAbilityInfoNotify = (ActorRemoteEvent_SendAbilityInfoNotify)obj;
		if (targetEntityID == actorRemoteEvent_SendAbilityInfoNotify.targetEntityID && AbilityID == actorRemoteEvent_SendAbilityInfoNotify.AbilityID && AbilityOperation == actorRemoteEvent_SendAbilityInfoNotify.AbilityOperation && CasterEntityID == actorRemoteEvent_SendAbilityInfoNotify.CasterEntityID && AbilityLevel == actorRemoteEvent_SendAbilityInfoNotify.AbilityLevel && CdTimeHandle == actorRemoteEvent_SendAbilityInfoNotify.CdTimeHandle && PublicCD == actorRemoteEvent_SendAbilityInfoNotify.PublicCD && CDTime == actorRemoteEvent_SendAbilityInfoNotify.CDTime && BaseCDTime == actorRemoteEvent_SendAbilityInfoNotify.BaseCDTime && UsageCount == actorRemoteEvent_SendAbilityInfoNotify.UsageCount && LastActiveTime == actorRemoteEvent_SendAbilityInfoNotify.LastActiveTime && IsAutonomousIgnore == actorRemoteEvent_SendAbilityInfoNotify.IsAutonomousIgnore && AbilityActiveReasonParam.ValueEquals(actorRemoteEvent_SendAbilityInfoNotify.AbilityActiveReasonParam) && AbilityPhaseChangeInfo.ValueEquals(actorRemoteEvent_SendAbilityInfoNotify.AbilityPhaseChangeInfo))
		{
			return CmdType == actorRemoteEvent_SendAbilityInfoNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(targetEntityID, AbilityID, AbilityOperation, CasterEntityID, AbilityLevel, CdTimeHandle, PublicCD, CDTime), HashCode.Combine(BaseCDTime, UsageCount, LastActiveTime, IsAutonomousIgnore, AbilityActiveReasonParam, AbilityPhaseChangeInfo, CmdType));
	}
}
