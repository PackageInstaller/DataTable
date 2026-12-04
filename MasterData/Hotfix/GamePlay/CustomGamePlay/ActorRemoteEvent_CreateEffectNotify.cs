using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_CreateEffectNotify : BaseActorRemoteEvent
{
	public VersionList<ServerNotifyClientCreateEffect> notifyList = new VersionList<ServerNotifyClientCreateEffect>();

	public override int SerializedId => 1595970998;

	public ActorRemoteEvent_CreateEffectNotify()
	{
		CmdType = 16;
	}

	public override void Reset()
	{
		notifyList.Clear();
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueVersionList(notifyList);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		stream.ReadValueVersionList(notifyList);
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_CreateEffectNotify actorRemoteEvent_CreateEffectNotify = (ActorRemoteEvent_CreateEffectNotify)obj;
		if (notifyList.Version == actorRemoteEvent_CreateEffectNotify.notifyList.Version)
		{
			return CmdType == actorRemoteEvent_CreateEffectNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(notifyList, CmdType));
	}
}
