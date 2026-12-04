using Luban.Serialization;

namespace cfg.common;

public sealed class RegisterRegions : BeanBase
{
	public readonly int Id;

	public readonly string Country;

	public readonly int ZONE;

	public readonly int ZoneName;

	public readonly string Currency;

	public const int __ID__ = 378371513;

	public RegisterRegions(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Country = _buf.ReadString();
		ZONE = _buf.ReadInt();
		ZoneName = _buf.ReadInt();
		Currency = _buf.ReadString();
	}

	public static RegisterRegions DeserializeRegisterRegions(ByteBuf _buf)
	{
		return new RegisterRegions(_buf);
	}

	public override int GetTypeId()
	{
		return 378371513;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",country:" + Country + ",ZONE:" + ZONE + ",zoneName:" + ZoneName + ",Currency:" + Currency + ",}";
	}
}
