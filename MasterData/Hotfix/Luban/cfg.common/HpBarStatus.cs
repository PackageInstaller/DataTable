using Luban.Serialization;

namespace cfg.common;

public sealed class HpBarStatus : BeanBase
{
	public readonly int Id;

	public readonly int StatuName;

	public readonly int Icon;

	public readonly int Priority;

	public const int __ID__ = -1843406310;

	public HpBarStatus(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		StatuName = _buf.ReadInt();
		Icon = _buf.ReadInt();
		Priority = _buf.ReadInt();
	}

	public static HpBarStatus DeserializeHpBarStatus(ByteBuf _buf)
	{
		return new HpBarStatus(_buf);
	}

	public override int GetTypeId()
	{
		return -1843406310;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",StatuName:" + StatuName + ",Icon:" + Icon + ",Priority:" + Priority + ",}";
	}
}
