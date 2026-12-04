using Luban.Serialization;

namespace cfg.common;

public sealed class CompositeOrganInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly string FlowPath;

	public const int __ID__ = -202682878;

	public CompositeOrganInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		FlowPath = _buf.ReadString();
	}

	public static CompositeOrganInstance DeserializeCompositeOrganInstance(ByteBuf _buf)
	{
		return new CompositeOrganInstance(_buf);
	}

	public override int GetTypeId()
	{
		return -202682878;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",flowPath:" + FlowPath + ",}";
	}
}
