using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_PlayerRespawnByHelpNotify : BaseActorRemoteEvent
{
	public uint RoleId;

	public uint RescuedNeedIconNum;

	public bool RespawnByHelpSuccess;

	public override int SerializedId => 771270632;

	public ActorRemoteEvent_PlayerRespawnByHelpNotify()
	{
		CmdType = 18;
	}

	public override void Reset()
	{
		RoleId = 0u;
		RescuedNeedIconNum = 0u;
		RespawnByHelpSuccess = false;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(RoleId);
		stream.AddUInt(RescuedNeedIconNum);
		stream.AddBool(RespawnByHelpSuccess);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		RoleId = stream.ReadUInt();
		RescuedNeedIconNum = stream.ReadUInt();
		RespawnByHelpSuccess = stream.ReadBool();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_PlayerRespawnByHelpNotify actorRemoteEvent_PlayerRespawnByHelpNotify = (ActorRemoteEvent_PlayerRespawnByHelpNotify)obj;
		if (RoleId == actorRemoteEvent_PlayerRespawnByHelpNotify.RoleId && RescuedNeedIconNum == actorRemoteEvent_PlayerRespawnByHelpNotify.RescuedNeedIconNum && RespawnByHelpSuccess == actorRemoteEvent_PlayerRespawnByHelpNotify.RespawnByHelpSuccess)
		{
			return CmdType == actorRemoteEvent_PlayerRespawnByHelpNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(RoleId, RescuedNeedIconNum, RespawnByHelpSuccess, CmdType));
	}
}
