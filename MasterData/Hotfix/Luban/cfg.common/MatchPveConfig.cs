using Luban.Serialization;

namespace cfg.common;

public sealed class MatchPveConfig : BeanBase
{
	public readonly int Id;

	public const int __ID__ = -897201793;

	public MatchPveConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static MatchPveConfig DeserializeMatchPveConfig(ByteBuf _buf)
	{
		return new MatchPveConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -897201793;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
