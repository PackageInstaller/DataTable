using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(5)]
public class BattleKeyInfoBase : ManagedContainerElement
{
	public byte KeyID;

	public override int SerializedId => 1251676934;

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleKeyInfoBase battleKeyInfoBase = (BattleKeyInfoBase)obj;
		return KeyID == battleKeyInfoBase.KeyID;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(KeyID));
	}
}
