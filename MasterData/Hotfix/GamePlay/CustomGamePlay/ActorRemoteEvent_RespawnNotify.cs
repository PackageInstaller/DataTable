using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_RespawnNotify : BaseActorRemoteEvent
{
	public override int SerializedId => 838608945;

	public ActorRemoteEvent_RespawnNotify()
	{
		CmdType = 2;
	}

	public override void Reset()
	{
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_RespawnNotify actorRemoteEvent_RespawnNotify = (ActorRemoteEvent_RespawnNotify)obj;
		return CmdType == actorRemoteEvent_RespawnNotify.CmdType;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(CmdType));
	}
}
