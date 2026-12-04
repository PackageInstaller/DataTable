using Luban.Serialization;

namespace cfg.client;

public sealed class Language : BeanBase
{
	public readonly int Id;

	public readonly string ZhCn;

	public readonly string En;

	public readonly string Thai;

	public readonly string Indonesian;

	public const int __ID__ = -641463749;

	public Language(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ZhCn = _buf.ReadString();
		En = _buf.ReadString();
		Thai = _buf.ReadString();
		Indonesian = _buf.ReadString();
	}

	public static Language DeserializeLanguage(ByteBuf _buf)
	{
		return new Language(_buf);
	}

	public override int GetTypeId()
	{
		return -641463749;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",zhCn:" + ZhCn + ",en:" + En + ",thai:" + Thai + ",indonesian:" + Indonesian + ",}";
	}
}
