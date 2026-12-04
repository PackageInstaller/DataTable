using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(5)]
public class BattleGamePlayTagNotifyKeyMsg : BattleKeyInfoBase
{
	public FGamePlayTagNotifyInfo GamePlayTagNotifyInfo;

	public override int SerializedId => 1393340871;

	public override void Reset()
	{
		GamePlayTagNotifyInfo = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(GamePlayTagNotifyInfo);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		GamePlayTagNotifyInfo = stream.ReadValueType<FGamePlayTagNotifyInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleGamePlayTagNotifyKeyMsg battleGamePlayTagNotifyKeyMsg = (BattleGamePlayTagNotifyKeyMsg)obj;
		if (GamePlayTagNotifyInfo.ValueEquals(battleGamePlayTagNotifyKeyMsg.GamePlayTagNotifyInfo))
		{
			return KeyID == battleGamePlayTagNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(GamePlayTagNotifyInfo, KeyID));
	}
}
