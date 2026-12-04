using Luban.Serialization;

namespace cfg.common;

public sealed class Condition : BeanBase
{
	public readonly int Id;

	public readonly string Enum;

	public readonly string Parameters;

	public readonly int Jump;

	public readonly int Explain;

	public const int __ID__ = 1683873976;

	public Condition(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Enum = _buf.ReadString();
		Parameters = _buf.ReadString();
		Jump = _buf.ReadInt();
		Explain = _buf.ReadInt();
	}

	public static Condition DeserializeCondition(ByteBuf _buf)
	{
		return new Condition(_buf);
	}

	public override int GetTypeId()
	{
		return 1683873976;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",enum:" + Enum + ",parameters:" + Parameters + ",jump:" + Jump + ",explain:" + Explain + ",}";
	}
}
