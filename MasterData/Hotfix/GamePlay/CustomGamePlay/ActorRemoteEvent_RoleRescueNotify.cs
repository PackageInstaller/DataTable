using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_RoleRescueNotify : BaseActorRemoteEvent
{
	public uint RoleId;

	public uint RescuedNeedIconNum;

	public override int SerializedId => 275605682;

	public ActorRemoteEvent_RoleRescueNotify()
	{
		CmdType = 17;
	}

	public override void Reset()
	{
		RoleId = 0u;
		RescuedNeedIconNum = 0u;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(RoleId);
		stream.AddUInt(RescuedNeedIconNum);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		RoleId = stream.ReadUInt();
		RescuedNeedIconNum = stream.ReadUInt();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_RoleRescueNotify actorRemoteEvent_RoleRescueNotify = (ActorRemoteEvent_RoleRescueNotify)obj;
		if (RoleId == actorRemoteEvent_RoleRescueNotify.RoleId && RescuedNeedIconNum == actorRemoteEvent_RoleRescueNotify.RescuedNeedIconNum)
		{
			return CmdType == actorRemoteEvent_RoleRescueNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(RoleId, RescuedNeedIconNum, CmdType));
	}
}
