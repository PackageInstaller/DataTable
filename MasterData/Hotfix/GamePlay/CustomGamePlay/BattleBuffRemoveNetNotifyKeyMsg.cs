using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(10)]
public class BattleBuffRemoveNetNotifyKeyMsg : BattleKeyInfoBase
{
	public BuffRemoveNetInfo BuffRemoveNetInfo;

	public override int SerializedId => 994122937;

	public override void Reset()
	{
		BuffRemoveNetInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(BuffRemoveNetInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		BuffRemoveNetInfo = stream.ReadValueType<BuffRemoveNetInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleBuffRemoveNetNotifyKeyMsg battleBuffRemoveNetNotifyKeyMsg = (BattleBuffRemoveNetNotifyKeyMsg)obj;
		if (BuffRemoveNetInfo.ValueEquals(battleBuffRemoveNetNotifyKeyMsg.BuffRemoveNetInfo))
		{
			return KeyID == battleBuffRemoveNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(BuffRemoveNetInfo, KeyID));
	}
}
