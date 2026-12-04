using Luban.Serialization;

namespace cfg.common;

public sealed class IntToSocketNameConfig : BeanBase
{
	public readonly int Id;

	public readonly string SocketName;

	public const int __ID__ = -95297401;

	public IntToSocketNameConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SocketName = _buf.ReadString();
	}

	public static IntToSocketNameConfig DeserializeIntToSocketNameConfig(ByteBuf _buf)
	{
		return new IntToSocketNameConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -95297401;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",socketName:" + SocketName + ",}";
	}
}
