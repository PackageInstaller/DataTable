using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(150)]
public class BattlePassiveSkillAddNetNotifyKeyMsg : BattleKeyInfoBase, ISkillNetInfoMsg<FAddSkillNetInfo>
{
	public FAddSkillNetInfo Info;

	public override int SerializedId => 1784163785;

	public void SetInfo(ref FAddSkillNetInfo info)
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
		Info = stream.ReadValueType<FAddSkillNetInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattlePassiveSkillAddNetNotifyKeyMsg battlePassiveSkillAddNetNotifyKeyMsg = (BattlePassiveSkillAddNetNotifyKeyMsg)obj;
		if (Info.ValueEquals(battlePassiveSkillAddNetNotifyKeyMsg.Info))
		{
			return KeyID == battlePassiveSkillAddNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(Info, KeyID));
	}
}
