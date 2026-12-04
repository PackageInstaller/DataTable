using Luban.Serialization;

namespace cfg.common;

public sealed class MatchRegionsConfig : BeanBase
{
	public readonly int Id;

	public const int __ID__ = 1306416991;

	public MatchRegionsConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static MatchRegionsConfig DeserializeMatchRegionsConfig(ByteBuf _buf)
	{
		return new MatchRegionsConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1306416991;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
