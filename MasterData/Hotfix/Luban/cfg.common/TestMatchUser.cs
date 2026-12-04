using Luban.Serialization;

namespace cfg.common;

public sealed class TestMatchUser : BeanBase
{
	public readonly int Id;

	public const int __ID__ = 1198263259;

	public TestMatchUser(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static TestMatchUser DeserializeTestMatchUser(ByteBuf _buf)
	{
		return new TestMatchUser(_buf);
	}

	public override int GetTypeId()
	{
		return 1198263259;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
