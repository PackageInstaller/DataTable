using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(150)]
public class BattlePassiveSkillRemoveNetNotifyKeyMsg : BattleKeyInfoBase, ISkillNetInfoMsg<FRemoveSkillNetInfo>
{
	public FRemoveSkillNetInfo Info;

	public override int SerializedId => 1992220162;

	public void SetInfo(ref FRemoveSkillNetInfo info)
	{
		Info = info;
	}

	public override void Reset()
	{
		Info = default;
	}

	public override void WriteToSnapshot(BasicStream stream)
	{
		stream.AddValueType(Info);
		stream.AddByte(KeyID);
	}

	public override void ReadFromSnapshot(BasicStream stream)
	{
		Info = stream.ReadValueType<FRemoveSkillNetInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattlePassiveSkillRemoveNetNotifyKeyMsg battlePassiveSkillRemoveNetNotifyKeyMsg = (BattlePassiveSkillRemoveNetNotifyKeyMsg)obj;
		if (Info.ValueEquals(battlePassiveSkillRemoveNetNotifyKeyMsg.Info))
		{
			return KeyID == battlePassiveSkillRemoveNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(Info, KeyID));
	}
}
