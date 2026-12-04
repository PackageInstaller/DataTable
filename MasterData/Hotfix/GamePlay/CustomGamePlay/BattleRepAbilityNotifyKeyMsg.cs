using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(10)]
public class BattleRepAbilityNotifyKeyMsg : BattleKeyInfoBase
{
	public FAbilityForceRepInfo RepInfo;

	public override int SerializedId => 2061067216;

	public override void Reset()
	{
		RepInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(RepInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		RepInfo = stream.ReadValueType<FAbilityForceRepInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleRepAbilityNotifyKeyMsg battleRepAbilityNotifyKeyMsg = (BattleRepAbilityNotifyKeyMsg)obj;
		if (RepInfo.ValueEquals(battleRepAbilityNotifyKeyMsg.RepInfo))
		{
			return KeyID == battleRepAbilityNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(RepInfo, KeyID));
	}
}
