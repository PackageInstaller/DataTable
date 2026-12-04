using Luban.Serialization;

namespace cfg.client;

public sealed class Icon : BeanBase
{
	public readonly int Id;

	public readonly string TexturePath;

	public readonly string SpritePath;

	public readonly string IconPath;

	public readonly string PrefabPath;

	public const int __ID__ = -220226340;

	public Icon(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		TexturePath = _buf.ReadString();
		SpritePath = _buf.ReadString();
		IconPath = _buf.ReadString();
		PrefabPath = _buf.ReadString();
	}

	public static Icon DeserializeIcon(ByteBuf _buf)
	{
		return new Icon(_buf);
	}

	public override int GetTypeId()
	{
		return -220226340;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",TexturePath:" + TexturePath + ",SpritePath:" + SpritePath + ",IconPath:" + IconPath + ",prefabPath:" + PrefabPath + ",}";
	}
}
