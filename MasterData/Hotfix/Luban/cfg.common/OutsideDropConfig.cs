using Luban.Serialization;

namespace cfg.common;

public sealed class OutsideDropConfig : BeanBase
{
	public readonly int Id;

	public const int __ID__ = -1270743757;

	public OutsideDropConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static OutsideDropConfig DeserializeOutsideDropConfig(ByteBuf _buf)
	{
		return new OutsideDropConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1270743757;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
