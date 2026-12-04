using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(5)]
public class BattleEnergyProgressNotifyKeyMsg : BattleKeyInfoBase
{
	public FEnergyProgressInfo FEnergyProgressNetRepInfo;

	public override int SerializedId => 1221231320;

	public override void Reset()
	{
		FEnergyProgressNetRepInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(FEnergyProgressNetRepInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		FEnergyProgressNetRepInfo = stream.ReadValueType<FEnergyProgressInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleEnergyProgressNotifyKeyMsg battleEnergyProgressNotifyKeyMsg = (BattleEnergyProgressNotifyKeyMsg)obj;
		if (FEnergyProgressNetRepInfo.ValueEquals(battleEnergyProgressNotifyKeyMsg.FEnergyProgressNetRepInfo))
		{
			return KeyID == battleEnergyProgressNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(FEnergyProgressNetRepInfo, KeyID));
	}
}
