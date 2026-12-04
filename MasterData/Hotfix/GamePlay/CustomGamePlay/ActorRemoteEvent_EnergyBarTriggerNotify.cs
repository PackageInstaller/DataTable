using System;
using CSnap.Core;

namespace CustomGamePlay;

public class ActorRemoteEvent_EnergyBarTriggerNotify : BaseActorRemoteEvent
{
	public FEnergyProgressTriggerInfo TriggerInfo;

	public override int SerializedId => 513031894;

	public ActorRemoteEvent_EnergyBarTriggerNotify()
	{
		CmdType = 11;
		TriggerInfo = default;
	}

	public override void Reset()
	{
		base.Reset();
		TriggerInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(TriggerInfo);
		stream.AddUShort(CmdType);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		TriggerInfo = stream.ReadValueType<FEnergyProgressTriggerInfo>();
		CmdType = stream.ReadUShort();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		ActorRemoteEvent_EnergyBarTriggerNotify actorRemoteEvent_EnergyBarTriggerNotify = (ActorRemoteEvent_EnergyBarTriggerNotify)obj;
		if (TriggerInfo.ValueEquals(actorRemoteEvent_EnergyBarTriggerNotify.TriggerInfo))
		{
			return CmdType == actorRemoteEvent_EnergyBarTriggerNotify.CmdType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(TriggerInfo, CmdType));
	}
}
