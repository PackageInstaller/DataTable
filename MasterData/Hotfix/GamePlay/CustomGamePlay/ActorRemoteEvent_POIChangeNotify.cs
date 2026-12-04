using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_POIChangeNotify : BaseActorRemoteEvent
{
	public uint EndFrame;

	public override int SerializedId => 1921410083;

	public ActorRemoteEvent_POIChangeNotify()
	{
		CmdType = 20;
	}

	public override void Reset()
	{
		EndFrame = 0u;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(EndFrame);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		EndFrame = stream.ReadUInt();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_POIChangeNotify actorRemoteEvent_POIChangeNotify = (ActorRemoteEvent_POIChangeNotify)obj;
		if (EndFrame == actorRemoteEvent_POIChangeNotify.EndFrame)
		{
			return CmdType == actorRemoteEvent_POIChangeNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(EndFrame, CmdType));
	}
}
