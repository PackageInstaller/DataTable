using Luban.Serialization;

namespace cfg.common;

public sealed class ResultScore : BeanBase
{
	public readonly int Id;

	public const int __ID__ = 1538396370;

	public ResultScore(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static ResultScore DeserializeResultScore(ByteBuf _buf)
	{
		return new ResultScore(_buf);
	}

	public override int GetTypeId()
	{
		return 1538396370;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
