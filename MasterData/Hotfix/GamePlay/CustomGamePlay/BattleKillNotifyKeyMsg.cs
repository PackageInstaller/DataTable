using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(10)]
public class BattleKillNotifyKeyMsg : BattleKeyInfoBase
{
	public FKillNotifyInfo KillNotifyInfo;

	public override int SerializedId => 1603315169;

	public override void Reset()
	{
		KillNotifyInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(KillNotifyInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		KillNotifyInfo = stream.ReadValueType<FKillNotifyInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleKillNotifyKeyMsg battleKillNotifyKeyMsg = (BattleKillNotifyKeyMsg)obj;
		if (KillNotifyInfo.ValueEquals(battleKillNotifyKeyMsg.KillNotifyInfo))
		{
			return KeyID == battleKillNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(KillNotifyInfo, KeyID));
	}
}
