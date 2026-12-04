using System;
using CSnap.Core;

namespace CustomGamePlay;

[PreallocateBaseReliableMsg(150)]
public class BattlePassiveSkillTriggerNetNotifyKeyMsg : BattleKeyInfoBase, ISkillNetInfoMsg<FTriggerSkillNetInfo>
{
	public FTriggerSkillNetInfo Info;

	public override int SerializedId => 1185038034;

	public void SetInfo(ref FTriggerSkillNetInfo info)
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
		Info = stream.ReadValueType<FTriggerSkillNetInfo>();
		KeyID = stream.ReadByte();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		BattlePassiveSkillTriggerNetNotifyKeyMsg battlePassiveSkillTriggerNetNotifyKeyMsg = (BattlePassiveSkillTriggerNetNotifyKeyMsg)obj;
		if (Info.ValueEquals(battlePassiveSkillTriggerNetNotifyKeyMsg.Info))
		{
			return KeyID == battlePassiveSkillTriggerNetNotifyKeyMsg.KeyID;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(Info, KeyID));
	}
}
