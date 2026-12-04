using Luban.Serialization;

namespace cfg.common;

public sealed class AiAutoPlayMode : BeanBase
{
	public readonly int Id;

	public readonly int Lowtime;

	public readonly int Hightime;

	public const int __ID__ = 976374929;

	public AiAutoPlayMode(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Lowtime = _buf.ReadInt();
		Hightime = _buf.ReadInt();
	}

	public static AiAutoPlayMode DeserializeAiAutoPlayMode(ByteBuf _buf)
	{
		return new AiAutoPlayMode(_buf);
	}

	public override int GetTypeId()
	{
		return 976374929;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",lowtime:" + Lowtime + ",hightime:" + Hightime + ",}";
	}
}
