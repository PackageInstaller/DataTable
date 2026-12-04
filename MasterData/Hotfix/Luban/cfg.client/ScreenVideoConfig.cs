using Luban.Serialization;

namespace cfg.client;

public sealed class ScreenVideoConfig : BeanBase
{
	public readonly int Id;

	public readonly string ScreenId;

	public readonly int VideoId;

	public const int __ID__ = 1650737166;

	public ScreenVideoConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ScreenId = _buf.ReadString();
		VideoId = _buf.ReadInt();
	}

	public static ScreenVideoConfig DeserializeScreenVideoConfig(ByteBuf _buf)
	{
		return new ScreenVideoConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1650737166;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",screenId:" + ScreenId + ",videoId:" + VideoId + ",}";
	}
}
