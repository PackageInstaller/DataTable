using Luban.Serialization;

namespace cfg.common;

public sealed class PropertyConfig : BeanBase
{
	public readonly int Id;

	public readonly int IsForceBroadcast;

	public const int __ID__ = -697556998;

	public PropertyConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		IsForceBroadcast = _buf.ReadInt();
	}

	public static PropertyConfig DeserializePropertyConfig(ByteBuf _buf)
	{
		return new PropertyConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -697556998;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",IsForceBroadcast:" + IsForceBroadcast + ",}";
	}
}
