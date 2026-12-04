using Luban.Serialization;

namespace cfg.common;

public sealed class ModePassiveSkillPickTimes : BeanBase
{
	public readonly int ID;

	public readonly int BDModeID;

	public readonly int TriggerSeq;

	public readonly int BDNumber;

	public readonly int TriggerLevel;

	public readonly int TriggerTime;

	public const int __ID__ = 232076053;

	public ModePassiveSkillPickTimes(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		BDModeID = _buf.ReadInt();
		TriggerSeq = _buf.ReadInt();
		BDNumber = _buf.ReadInt();
		TriggerLevel = _buf.ReadInt();
		TriggerTime = _buf.ReadInt();
	}

	public static ModePassiveSkillPickTimes DeserializeModePassiveSkillPickTimes(ByteBuf _buf)
	{
		return new ModePassiveSkillPickTimes(_buf);
	}

	public override int GetTypeId()
	{
		return 232076053;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",BDModeID:" + BDModeID + ",TriggerSeq:" + TriggerSeq + ",BDNumber:" + BDNumber + ",TriggerLevel:" + TriggerLevel + ",TriggerTime:" + TriggerTime + ",}";
	}
}
