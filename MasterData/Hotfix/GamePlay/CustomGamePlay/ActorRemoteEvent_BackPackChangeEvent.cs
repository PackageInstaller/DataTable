using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_BackPackChangeEvent : BaseActorRemoteEvent
{
	public EBackPackItemType BackPackItemType;

	public uint PlayerId;

	public uint useCommunityPlayerId;

	public int itemId;

	public int ChangeNum;

	public int CurNum;

	public bool IsCommunity;

	public EEnterBackPackWay EnterBackPackWay;

	public override int SerializedId => 1209691818;

	public ActorRemoteEvent_BackPackChangeEvent()
	{
		CmdType = 10;
	}

	public override void Reset()
	{
		PlayerId = 0u;
		useCommunityPlayerId = 0u;
		itemId = 0;
		ChangeNum = 0;
		CurNum = 0;
		IsCommunity = false;
		base.Reset();
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddInt((int)BackPackItemType);
		stream.AddUInt(PlayerId);
		stream.AddUInt(useCommunityPlayerId);
		stream.AddInt(itemId);
		stream.AddInt(ChangeNum);
		stream.AddInt(CurNum);
		stream.AddBool(IsCommunity);
		stream.AddInt((int)EnterBackPackWay);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		BackPackItemType = (EBackPackItemType)stream.ReadInt();
		PlayerId = stream.ReadUInt();
		useCommunityPlayerId = stream.ReadUInt();
		itemId = stream.ReadInt();
		ChangeNum = stream.ReadInt();
		CurNum = stream.ReadInt();
		IsCommunity = stream.ReadBool();
		EnterBackPackWay = (EEnterBackPackWay)stream.ReadInt();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_BackPackChangeEvent actorRemoteEvent_BackPackChangeEvent = (ActorRemoteEvent_BackPackChangeEvent)obj;
		if (BackPackItemType == actorRemoteEvent_BackPackChangeEvent.BackPackItemType && PlayerId == actorRemoteEvent_BackPackChangeEvent.PlayerId && useCommunityPlayerId == actorRemoteEvent_BackPackChangeEvent.useCommunityPlayerId && itemId == actorRemoteEvent_BackPackChangeEvent.itemId && ChangeNum == actorRemoteEvent_BackPackChangeEvent.ChangeNum && CurNum == actorRemoteEvent_BackPackChangeEvent.CurNum && IsCommunity == actorRemoteEvent_BackPackChangeEvent.IsCommunity && EnterBackPackWay == actorRemoteEvent_BackPackChangeEvent.EnterBackPackWay)
		{
			return CmdType == actorRemoteEvent_BackPackChangeEvent.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(BackPackItemType, PlayerId, useCommunityPlayerId, itemId, ChangeNum, CurNum, IsCommunity, EnterBackPackWay), HashCode.Combine(CmdType));
	}
}
