using Luban.Serialization;

namespace cfg.common;

public sealed class MoveConfigs : BeanBase
{
	public readonly int ID;

	public readonly string Description;

	public readonly string ClientConfigName;

	public readonly string ServerConfigPath;

	public const int __ID__ = -1125546819;

	public MoveConfigs(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Description = _buf.ReadString();
		ClientConfigName = _buf.ReadString();
		ServerConfigPath = _buf.ReadString();
	}

	public static MoveConfigs DeserializeMoveConfigs(ByteBuf _buf)
	{
		return new MoveConfigs(_buf);
	}

	public override int GetTypeId()
	{
		return -1125546819;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Description:" + Description + ",ClientConfigName:" + ClientConfigName + ",ServerConfigPath:" + ServerConfigPath + ",}";
	}
}
