using Luban.Serialization;

namespace cfg.client;

public sealed class SkinQualityLabel : BeanBase
{
	public readonly int Id;

	public readonly int? Name;

	public readonly string PrefabPath;

	public const int __ID__ = -1086496971;

	public SkinQualityLabel(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		PrefabPath = _buf.ReadString();
	}

	public static SkinQualityLabel DeserializeSkinQualityLabel(ByteBuf _buf)
	{
		return new SkinQualityLabel(_buf);
	}

	public override int GetTypeId()
	{
		return -1086496971;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",prefabPath:" + PrefabPath + ",}";
	}
}
