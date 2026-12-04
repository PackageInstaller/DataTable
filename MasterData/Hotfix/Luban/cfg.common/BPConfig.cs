using Luban.Serialization;

namespace cfg.common;

public sealed class BPConfig : BeanBase
{
	public readonly int Id;

	public readonly int Belong;

	public readonly int Type;

	public readonly int Mail;

	public readonly int Itemid;

	public const int __ID__ = 1998210515;

	public BPConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Belong = _buf.ReadInt();
		Type = _buf.ReadInt();
		Mail = _buf.ReadInt();
		Itemid = _buf.ReadInt();
	}

	public static BPConfig DeserializeBPConfig(ByteBuf _buf)
	{
		return new BPConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1998210515;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",belong:" + Belong + ",type:" + Type + ",mail:" + Mail + ",Itemid:" + Itemid + ",}";
	}
}
