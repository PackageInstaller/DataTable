using Luban.Serialization;

namespace cfg.common;

public sealed class TestMatchGroup : BeanBase
{
	public readonly int Id;

	public const int __ID__ = -1521493905;

	public TestMatchGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static TestMatchGroup DeserializeTestMatchGroup(ByteBuf _buf)
	{
		return new TestMatchGroup(_buf);
	}

	public override int GetTypeId()
	{
		return -1521493905;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
