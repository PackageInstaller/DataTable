using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_CreateLaser : BaseActorRemoteEvent
{
	public VersionList<CreateLaserNotify> CreateLaserNotifies = new VersionList<CreateLaserNotify>();

	public override int SerializedId => 2002036943;

	public ActorRemoteEvent_CreateLaser()
	{
		CreateLaserNotifies.Clear();
		CmdType = 5;
	}

	public override void Reset()
	{
		CreateLaserNotifies.Clear();
		base.Reset();
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueVersionList(CreateLaserNotifies);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		stream.ReadValueVersionList(CreateLaserNotifies);
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_CreateLaser actorRemoteEvent_CreateLaser = (ActorRemoteEvent_CreateLaser)obj;
		if (CreateLaserNotifies.Version == actorRemoteEvent_CreateLaser.CreateLaserNotifies.Version)
		{
			return CmdType == actorRemoteEvent_CreateLaser.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(CreateLaserNotifies, CmdType));
	}
}
