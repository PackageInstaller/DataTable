using Luban.Serialization;

namespace cfg.common;

public sealed class ModePassiveSkillSlotUnlock : BeanBase
{
	public readonly int ID;

	public readonly int BDModeID;

	public readonly int UnlockSlotID;

	public readonly int UnlockLevel;

	public readonly int UnlockTime;

	public const int __ID__ = 52166002;

	public ModePassiveSkillSlotUnlock(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		BDModeID = _buf.ReadInt();
		UnlockSlotID = _buf.ReadInt();
		UnlockLevel = _buf.ReadInt();
		UnlockTime = _buf.ReadInt();
	}

	public static ModePassiveSkillSlotUnlock DeserializeModePassiveSkillSlotUnlock(ByteBuf _buf)
	{
		return new ModePassiveSkillSlotUnlock(_buf);
	}

	public override int GetTypeId()
	{
		return 52166002;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",BDModeID:" + BDModeID + ",UnlockSlotID:" + UnlockSlotID + ",UnlockLevel:" + UnlockLevel + ",UnlockTime:" + UnlockTime + ",}";
	}
}
