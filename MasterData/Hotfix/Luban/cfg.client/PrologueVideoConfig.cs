using Luban.Serialization;

namespace cfg.client;

public sealed class PrologueVideoConfig : BeanBase
{
	public readonly int ContentId;

	public readonly int Content;

	public readonly float ShowTime;

	public readonly float HideTime;

	public const int __ID__ = -1741304813;

	public PrologueVideoConfig(ByteBuf _buf)
	{
		ContentId = _buf.ReadInt();
		Content = _buf.ReadInt();
		ShowTime = _buf.ReadFloat();
		HideTime = _buf.ReadFloat();
	}

	public static PrologueVideoConfig DeserializePrologueVideoConfig(ByteBuf _buf)
	{
		return new PrologueVideoConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1741304813;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ contentId:" + ContentId + ",content:" + Content + ",showTime:" + ShowTime + ",hideTime:" + HideTime + ",}";
	}
}
