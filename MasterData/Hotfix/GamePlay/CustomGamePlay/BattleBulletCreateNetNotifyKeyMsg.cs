using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(10)]
public class BattleBulletCreateNetNotifyKeyMsg : BattleKeyInfoBase
{
	public BulletSpawnParameterStruct BulletSpawnParameterStruct;

	public override int SerializedId => 264231410;

	public override void Reset()
	{
		BulletSpawnParameterStruct = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(BulletSpawnParameterStruct);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		BulletSpawnParameterStruct = stream.ReadValueType<BulletSpawnParameterStruct>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattleBulletCreateNetNotifyKeyMsg battleBulletCreateNetNotifyKeyMsg = (BattleBulletCreateNetNotifyKeyMsg)obj;
		if (BulletSpawnParameterStruct.ValueEquals(battleBulletCreateNetNotifyKeyMsg.BulletSpawnParameterStruct))
		{
			return KeyID == battleBulletCreateNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(BulletSpawnParameterStruct, KeyID));
	}
}
