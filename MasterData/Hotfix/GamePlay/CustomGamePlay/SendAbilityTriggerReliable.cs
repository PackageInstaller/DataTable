using System;
using CSnap.Core;

namespace CustomGamePlay;

public class SendAbilityTriggerReliable : ManagedContainerElement
{
	public EAbilitySlotType SlotType;

	public int AbilityPhaseID;

	public override int SerializedId => 138423936;

	public override void Reset()
	{
		SlotType = EAbilitySlotType.None;
		AbilityPhaseID = 0;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddInt((int)SlotType);
		stream.AddInt(AbilityPhaseID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		SlotType = (EAbilitySlotType)stream.ReadInt();
		AbilityPhaseID = stream.ReadInt();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		SendAbilityTriggerReliable sendAbilityTriggerReliable = (SendAbilityTriggerReliable)obj;
		if (SlotType == sendAbilityTriggerReliable.SlotType)
		{
			return AbilityPhaseID == sendAbilityTriggerReliable.AbilityPhaseID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(SlotType, AbilityPhaseID));
	}
}
