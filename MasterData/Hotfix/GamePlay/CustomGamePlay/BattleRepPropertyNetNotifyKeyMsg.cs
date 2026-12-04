using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(150)]
public class BattleRepPropertyNetNotifyKeyMsg : BattleKeyInfoBase
{
	public FRepPropertyInfo RepPropertyInfo;

	public override int SerializedId => 334726062;

	public override void Reset()
	{
		RepPropertyInfo = new FRepPropertyInfo();
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(RepPropertyInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		RepPropertyInfo = stream.ReadValueType<FRepPropertyInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleRepPropertyNetNotifyKeyMsg battleRepPropertyNetNotifyKeyMsg = (BattleRepPropertyNetNotifyKeyMsg)obj;
		if (RepPropertyInfo.ValueEquals(battleRepPropertyNetNotifyKeyMsg.RepPropertyInfo))
		{
			return KeyID == battleRepPropertyNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(RepPropertyInfo, KeyID));
	}
}
