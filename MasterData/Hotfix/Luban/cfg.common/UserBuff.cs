using Luban.Serialization;

namespace cfg.common;

public sealed class UserBuff : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly int Time;

	public readonly int Count;

	public readonly int Rate;

	public readonly int Group;

	public readonly int MergeType;

	public readonly int IconProtectcardOnce;

	public const int __ID__ = -1570375807;

	public UserBuff(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Time = _buf.ReadInt();
		Count = _buf.ReadInt();
		Rate = _buf.ReadInt();
		Group = _buf.ReadInt();
		MergeType = _buf.ReadInt();
		IconProtectcardOnce = _buf.ReadInt();
	}

	public static UserBuff DeserializeUserBuff(ByteBuf _buf)
	{
		return new UserBuff(_buf);
	}

	public override int GetTypeId()
	{
		return -1570375807;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",time:" + Time + ",count:" + Count + ",rate:" + Rate + ",group:" + Group + ",mergeType:" + MergeType + ",iconProtectcardOnce:" + IconProtectcardOnce + ",}";
	}
}
