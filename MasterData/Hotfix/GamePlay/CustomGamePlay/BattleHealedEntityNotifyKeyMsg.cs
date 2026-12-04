using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(10)]
public class BattleHealedEntityNotifyKeyMsg : BattleKeyInfoBase
{
	public uint HealedEntityId;

	public override int SerializedId => 1445289933;

	public override void Reset()
	{
		HealedEntityId = 0u;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddUInt(HealedEntityId);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		HealedEntityId = stream.ReadUInt();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleHealedEntityNotifyKeyMsg battleHealedEntityNotifyKeyMsg = (BattleHealedEntityNotifyKeyMsg)obj;
		if (HealedEntityId == battleHealedEntityNotifyKeyMsg.HealedEntityId)
		{
			return KeyID == battleHealedEntityNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(HealedEntityId, KeyID));
	}
}
