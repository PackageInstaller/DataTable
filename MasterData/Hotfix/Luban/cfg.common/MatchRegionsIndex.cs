using Luban.Serialization;

namespace cfg.common;

public sealed class MatchRegionsIndex : BeanBase
{
	public readonly int Id;

	public const int __ID__ = -229450475;

	public MatchRegionsIndex(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static MatchRegionsIndex DeserializeMatchRegionsIndex(ByteBuf _buf)
	{
		return new MatchRegionsIndex(_buf);
	}

	public override int GetTypeId()
	{
		return -229450475;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
