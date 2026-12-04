using Luban.Serialization;

namespace cfg.common;

public sealed class SceneMoveCurveCfg : BeanBase
{
	public readonly int Id;

	public readonly int SmapleFPS;

	public readonly string ClientConfigName;

	public readonly string ServerConfigPath;

	public const int __ID__ = -2136969937;

	public SceneMoveCurveCfg(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SmapleFPS = _buf.ReadInt();
		ClientConfigName = _buf.ReadString();
		ServerConfigPath = _buf.ReadString();
	}

	public static SceneMoveCurveCfg DeserializeSceneMoveCurveCfg(ByteBuf _buf)
	{
		return new SceneMoveCurveCfg(_buf);
	}

	public override int GetTypeId()
	{
		return -2136969937;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",smapleFPS:" + SmapleFPS + ",ClientConfigName:" + ClientConfigName + ",ServerConfigPath:" + ServerConfigPath + ",}";
	}
}
