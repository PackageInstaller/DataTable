using Luban.Serialization;

namespace cfg.common;

public sealed class NewUserInit : BeanBase
{
	public readonly int Id;

	public const int __ID__ = -1217964648;

	public NewUserInit(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
	}

	public static NewUserInit DeserializeNewUserInit(ByteBuf _buf)
	{
		return new NewUserInit(_buf);
	}

	public override int GetTypeId()
	{
		return -1217964648;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",}";
	}
}
