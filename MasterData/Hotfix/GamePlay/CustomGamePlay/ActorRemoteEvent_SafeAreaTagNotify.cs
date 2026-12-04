using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_SafeAreaTagNotify : BaseActorRemoteEvent
{
	public uint roleEntityId;

	public bool isAdd;

	public override int SerializedId => 312191113;

	public ActorRemoteEvent_SafeAreaTagNotify()
	{
		CmdType = 12;
	}

	public override void Reset()
	{
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(roleEntityId);
		stream.AddBool(isAdd);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		roleEntityId = stream.ReadUInt();
		isAdd = stream.ReadBool();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_SafeAreaTagNotify actorRemoteEvent_SafeAreaTagNotify = (ActorRemoteEvent_SafeAreaTagNotify)obj;
		if (roleEntityId == actorRemoteEvent_SafeAreaTagNotify.roleEntityId && isAdd == actorRemoteEvent_SafeAreaTagNotify.isAdd)
		{
			return CmdType == actorRemoteEvent_SafeAreaTagNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(roleEntityId, isAdd, CmdType));
	}
}
