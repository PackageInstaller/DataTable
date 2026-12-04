using Luban.Serialization;

namespace cfg.client;

public sealed class ImageLocalization : BeanBase
{
	public readonly int Id;

	public readonly string ZhCn;

	public readonly string En;

	public readonly string Ru;

	public readonly string Thai;

	public readonly string Indonesian;

	public const int __ID__ = -592434159;

	public ImageLocalization(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ZhCn = _buf.ReadString();
		En = _buf.ReadString();
		Ru = _buf.ReadString();
		Thai = _buf.ReadString();
		Indonesian = _buf.ReadString();
	}

	public static ImageLocalization DeserializeImageLocalization(ByteBuf _buf)
	{
		return new ImageLocalization(_buf);
	}

	public override int GetTypeId()
	{
		return -592434159;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",zhCn:" + ZhCn + ",en:" + En + ",ru:" + Ru + ",thai:" + Thai + ",indonesian:" + Indonesian + ",}";
	}
}
