using Luban.Serialization;

namespace cfg.common;

public sealed class VariantTextureLibrary : BeanBase
{
	public readonly int Id;

	public readonly string MaterialPath;

	public const int __ID__ = 660210466;

	public VariantTextureLibrary(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		MaterialPath = _buf.ReadString();
	}

	public static VariantTextureLibrary DeserializeVariantTextureLibrary(ByteBuf _buf)
	{
		return new VariantTextureLibrary(_buf);
	}

	public override int GetTypeId()
	{
		return 660210466;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",MaterialPath:" + MaterialPath + ",}";
	}
}
