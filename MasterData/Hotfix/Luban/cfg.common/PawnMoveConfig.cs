using Luban.Serialization;

namespace cfg.common;

public sealed class PawnMoveConfig : BeanBase
{
	public readonly int ID;

	public readonly string Description;

	public readonly string ClientConfigName;

	public readonly string ServerConfigPath;

	public const int __ID__ = 496125854;

	public PawnMoveConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Description = _buf.ReadString();
		ClientConfigName = _buf.ReadString();
		ServerConfigPath = _buf.ReadString();
	}

	public static PawnMoveConfig DeserializePawnMoveConfig(ByteBuf _buf)
	{
		return new PawnMoveConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 496125854;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Description:" + Description + ",ClientConfigName:" + ClientConfigName + ",ServerConfigPath:" + ServerConfigPath + ",}";
	}
}
