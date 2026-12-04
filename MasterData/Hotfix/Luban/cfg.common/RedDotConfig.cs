using Luban.Serialization;

namespace cfg.common;

public sealed class RedDotConfig : BeanBase
{
	public readonly int Id;

	public readonly int ParentId;

	public readonly short ShowType;

	public const int __ID__ = -2044223587;

	public RedDotConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ParentId = _buf.ReadInt();
		ShowType = _buf.ReadShort();
	}

	public static RedDotConfig DeserializeRedDotConfig(ByteBuf _buf)
	{
		return new RedDotConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -2044223587;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",parentId:" + ParentId + ",showType:" + ShowType + ",}";
	}
}
