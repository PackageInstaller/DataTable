using Luban.Serialization;

namespace cfg.common;

public sealed class registerDs : BeanBase
{
	public readonly int Id;

	public readonly string Country;

	public const int __ID__ = 2022915701;

	public registerDs(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Country = _buf.ReadString();
	}

	public static registerDs DeserializeregisterDs(ByteBuf _buf)
	{
		return new registerDs(_buf);
	}

	public override int GetTypeId()
	{
		return 2022915701;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",country:" + Country + ",}";
	}
}
